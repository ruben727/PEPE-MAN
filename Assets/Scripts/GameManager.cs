using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PepeMan
{
    public enum EstadoJuego { MenuPrincipal, SeleccionNiveles, Intro, Llegada, Jugando, Minijuego, Pausa, NivelCompletado, GameOver, Victoria, Cinematica }

    /// <summary>
    /// Coordina el juego: menús, niveles, vidas, puntos, mandarinas, herramientas y pantallas.
    /// Los botones del Canvas llaman a los métodos públicos (Jugar, Salir, SeleccionarNivel, Repetir...).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instancia { get; private set; }

        [Header("Referencias de la escena")]
        public Camera camara;
        public Colonia colonia;
        public PepeController pepe;
        public Transform camion;
        [Tooltip("Botes de basura ordenados por número")]
        public BoteCasa[] botes;
        [Tooltip("Un grupo de enemigos por nivel (Enemigos/Nivel 1, Nivel 2...)")]
        public GameObject[] enemigosPorNivel;
        public UIManager ui;
        public Minijuego minijuego;
        public AudioManager sonido;

        [Header("Datos")]
        public NivelConfig[] niveles;
        public BaseResiduos baseResiduos;

        [Header("Prefabs")]
        public Proyectil prefabHueso;
        public Proyectil prefabPescado;
        public EfectoTemporal prefabMandarina;
        public EfectoTemporal prefabOlor;
        public EfectoTemporal prefabVecino;

        [Header("Zonas especiales")]
        [Tooltip("Monumentos históricos (se activan en los niveles con zonasFragiles)")]
        public GameObject grupoMonumentos;
        [Tooltip("Charcos tóxicos (se activan en los niveles con zonasPeligro)")]
        public GameObject grupoCharcos;

        [Header("Bote de Pepe")]
        [Tooltip("Cuántos residuos caben en el bote de Pepe antes de tener que vaciarlo en el camión")]
        public int capacidadBote = 15;
        public int puntosPorVaciar = 100;

        [Header("Reglas del GDD")]
        public int vidasIniciales = 3;
        public int huesosIniciales = 3;
        public int pescadosIniciales = 3;
        [Tooltip("Segundos que un hueso o pescado distrae a un animal")]
        public float duracionDistraccion = 3f;
        [Tooltip("Casillas de alcance para lanzar huesos y pescados")]
        public float alcanceLanzamiento = 7.5f;
        [Tooltip("Al completar este nivel se gana el Calcetín Sucio (y está disponible en los niveles siguientes)")]
        public int nivelQueDesbloqueaCalcetin = 3;
        public float duracionCalcetin = 10f;
        public float recargaCalcetin = 15f;
        public float radioCalcetin = 6.5f;
        public int puntosPorCasa = 250;

        [Header("Animación de llegada")]
        [Tooltip("Segundos que tarda el camión en llegar")]
        public float duracionCamion = 2.2f;
        [Tooltip("Desde cuántas casillas a la izquierda llega el camión")]
        public float distanciaCamion = 12f;
        public float duracionBajada = 0.5f;

        [Header("Intro")]
        [Tooltip("Muestra la cinemática (Pepe sube al camión y el convoy recorre la carretera) al abrir el juego")]
        public bool mostrarIntro = true;

        [Header("Menú de niveles")]
        [Tooltip("Casillas del menú de niveles; las que no tienen NivelConfig salen con candado")]
        public int casillasDeNiveles = 20;

        public EstadoJuego Estado { get; private set; } = EstadoJuego.MenuPrincipal;

        const string ClaveCalcetin = "pepeman_sock", ClaveRecord = "pepeman_highscore", ClaveEstrella = "pepeman_estrella_";

        readonly List<Enemigo> enemigos = new List<Enemigo>();
        readonly List<GameObject> enemigosExtra = new List<GameObject>();
        readonly Dictionary<Enemigo, Vector2> statsBase = new Dictionary<Enemigo, Vector2>();   // x = velocidad, y = radio
        List<Enemigo>[] originalesPorNivel;
        ConstructorColonia constructor;
        string lugarActual = "";
        readonly List<GameObject> temporales = new List<GameObject>();
        readonly List<ZonaEspecial> zonas = new List<ZonaEspecial>();

        int nivelActual, record;
        bool calcetinGanado, calcetinRecienGanado;
        int vidas, puntos, puntosInicioNivel, mandarinas, huesos, pescados, carga;
        float recarga, tiempoMinijuegoTerminado, tiempoLlegada;
        BoteCasa boteActual, boteAvisado;
        Vector3 posicionCamion;

        NivelConfig Cfg => niveles[nivelActual];
        bool CalcetinDisponible => calcetinGanado || nivelActual + 1 > nivelQueDesbloqueaCalcetin;

        // ------------------------------------------------------------------ Inicio

        void Awake()
        {
            Instancia = this;
        }

        void Start()
        {
            calcetinGanado = PlayerPrefs.GetInt(ClaveCalcetin, 0) == 1;
            record = PlayerPrefs.GetInt(ClaveRecord, 0);
            posicionCamion = camion.position;

            // Cada nivel arma su propia colonia; guardamos los animales originales de cada nivel
            constructor = GetComponent<ConstructorColonia>();
            if (constructor == null) constructor = gameObject.AddComponent<ConstructorColonia>();
            constructor.Preparar(this);
            originalesPorNivel = new List<Enemigo>[enemigosPorNivel.Length];
            for (int i = 0; i < enemigosPorNivel.Length; i++)
            {
                originalesPorNivel[i] = new List<Enemigo>(enemigosPorNivel[i].GetComponentsInChildren<Enemigo>(true));
                foreach (var e in originalesPorNivel[i]) statsBase[e] = new Vector2(e.velocidad, e.radioPersecucion);
            }
            if (ui.panelMenuPrincipal != null && ui.textoRecord != null)
                SelectorDificultad.Crear(ui.panelMenuPrincipal.transform, ui.textoRecord.font);

            IrAlMenu();

            if (mostrarIntro)
            {
                Estado = EstadoJuego.Cinematica;
                var intro = GetComponent<IntroCinematica>();
                if (intro == null) intro = gameObject.AddComponent<IntroCinematica>();
                intro.Reproducir(this, IrAlMenu);
            }
        }

        void AjustarCamara()
        {
            if (camara == null) return;
            float ancho = colonia.Limites.size.x;
            camara.orthographicSize = Mathf.Max(8.6f, (ancho / 2f + 0.5f) / Mathf.Max(0.5f, camara.aspect));
        }

        bool[] Estrellas()
        {
            var e = new bool[niveles.Length];
            for (int i = 0; i < e.Length; i++) e[i] = PlayerPrefs.GetInt(ClaveEstrella + i, 0) == 1;
            return e;
        }

        // ------------------------------------------------------------------ Botones del menú

        public void IrAlMenu()
        {
            LimpiarNivel();
            QuitarAnimalesExtra();
            foreach (var g in enemigosPorNivel) g.SetActive(false);
            foreach (var b in botes) b.gameObject.SetActive(false);
            ActivarZonas(false, false);
            if (constructor != null) posicionCamion = constructor.Restaurar();
            colonia.Tenir(Color.white);
            camion.position = posicionCamion;
            pepe.gameObject.SetActive(true);
            pepe.ColocarEn(posicionCamion);
            Estado = EstadoJuego.MenuPrincipal;
            ui.MostrarMenuPrincipal(record);
        }

        public void Jugar()
        {
            Estado = EstadoJuego.SeleccionNiveles;
            ui.MostrarNiveles(niveles, Estrellas());
        }

        public void SeleccionarNivel(int indice)
        {
            if (indice >= niveles.Length)
            {
                ui.InfoNiveles("El nivel " + (indice + 1) + " todavía no está disponible.");
                sonido.Reproducir(sonido.sinRecurso);
                return;
            }
            puntos = 0;
            IniciarNivel(indice);
        }

        public void Salir()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void Comenzar()
        {
            if (Estado != EstadoJuego.Intro) return;
            EmpezarLlegada();
        }

        public void Continuar()
        {
            if (Estado != EstadoJuego.Pausa) return;
            Estado = EstadoJuego.Jugando;
            ui.panelPausa.raiz.SetActive(false);
            UIManager.Seleccionar(null);
        }

        public void Repetir()
        {
            puntos = puntosInicioNivel;
            IniciarNivel(nivelActual);
        }

        public void SiguienteNivel()
        {
            if (nivelActual + 1 < niveles.Length) IniciarNivel(nivelActual + 1);
            else MostrarVictoria();
        }

        // ------------------------------------------------------------------ Niveles

        void IniciarNivel(int indice)
        {
            nivelActual = indice;
            LimpiarNivel();
            var cfg = Cfg;

            // Cada nivel es una colonia distinta (calles, casas, decoración y puntos de aparición)
            var lugar = constructor.Construir(indice);
            posicionCamion = lugar.camion;
            lugarActual = lugar.nombre;
            colonia.Tenir(cfg.tinte);

            foreach (var b in botes)
            {
                b.gameObject.SetActive(b.numero <= cfg.casas);
                b.Reiniciar();
            }

            for (int i = 0; i < enemigosPorNivel.Length; i++)
                enemigosPorNivel[i].SetActive(i == indice);
            PrepararAnimales(indice, lugar);

            minijuego.multiplicadorCaida = Dificultades.FactorCaida(Dificultades.Actual);

            ActivarZonas(cfg.zonasFragiles, cfg.zonasPeligro);

            camion.position = posicionCamion;
            pepe.gameObject.SetActive(true);
            pepe.ColocarEn(posicionCamion);
            pepe.invulnerable = 0f;

            vidas = vidasIniciales;
            huesos = huesosIniciales;
            pescados = pescadosIniciales;
            mandarinas = 0;
            carga = 0;
            recarga = 0f;
            boteAvisado = null;
            calcetinRecienGanado = false;
            puntosInicioNivel = puntos;

            Estado = EstadoJuego.Intro;
            MostrarIntro();
        }

        /// <summary>
        /// Elige cuántos animales tiene el nivel según la dificultad del menú (quita o clona animales),
        /// los coloca en los puntos de aparición de la colonia y ajusta su velocidad y radio de persecución.
        /// </summary>
        void PrepararAnimales(int indice, ResultadoColonia lugar)
        {
            QuitarAnimalesExtra();
            enemigos.Clear();
            if (originalesPorNivel == null || indice >= originalesPorNivel.Length) return;

            var dif = Dificultades.Actual;
            var originales = originalesPorNivel[indice];
            if (originales.Count == 0) return;
            var basePorNivel = new int[originalesPorNivel.Length];
            for (int i = 0; i < basePorNivel.Length; i++) basePorNivel[i] = originalesPorNivel[i].Count;
            int cantidad = Dificultades.Cantidad(basePorNivel, indice, dif);

            var fuentes = new List<Enemigo>();
            if (cantidad <= originales.Count)
            {
                // Quitar animales repartiendo entre los tipos (perros y gatos)
                var usados = new HashSet<Enemigo>();
                for (int i = 0; i < cantidad; i++) usados.Add(originales[i * originales.Count / cantidad]);
                foreach (var e in originales)
                {
                    e.gameObject.SetActive(usados.Contains(e));
                    if (usados.Contains(e)) { enemigos.Add(e); fuentes.Add(e); }
                }
            }
            else
            {
                foreach (var e in originales) { e.gameObject.SetActive(true); enemigos.Add(e); fuentes.Add(e); }
                // Los extras se clonan empezando por los más peligrosos (los últimos de la lista)
                for (int i = 0; enemigos.Count < cantidad; i++)
                {
                    var fuente = originales[originales.Count - 1 - (i % originales.Count)];
                    var copia = Instantiate(fuente.gameObject, fuente.transform.parent);
                    copia.name = fuente.name + " (extra)";
                    enemigosExtra.Add(copia);
                    enemigos.Add(copia.GetComponent<Enemigo>());
                    fuentes.Add(fuente);
                }
            }

            float fv = Dificultades.FactorVelocidad(dif), fr = Dificultades.FactorRadio(dif);
            for (int i = 0; i < enemigos.Count; i++)
            {
                var e = enemigos[i];
                var b = statsBase[fuentes[i]];
                e.velocidad = Mathf.Min(b.x * fv, Mathf.Max(b.x, Dificultades.VelocidadTope));
                e.radioPersecucion = b.y * fr;
                if (lugar.apariciones.Count > 0) e.FijarInicio(lugar.apariciones[i % lugar.apariciones.Count]);
                else e.Reiniciar();
            }
        }

        void QuitarAnimalesExtra()
        {
            foreach (var g in enemigosExtra) if (g != null) Destroy(g);
            enemigosExtra.Clear();
        }

        void ActivarZonas(bool fragiles, bool peligro)
        {
            if (grupoMonumentos != null) grupoMonumentos.SetActive(fragiles);
            if (grupoCharcos != null) grupoCharcos.SetActive(peligro);
            zonas.Clear();
            if (fragiles && grupoMonumentos != null) zonas.AddRange(grupoMonumentos.GetComponentsInChildren<ZonaEspecial>());
            if (peligro && grupoCharcos != null) zonas.AddRange(grupoCharcos.GetComponentsInChildren<ZonaEspecial>());
        }

        /// <summary>Multiplicador de velocidad para Pepe en esta posición (charcos tóxicos).</summary>
        public float FactorVelocidad(Vector3 p)
        {
            foreach (var z in zonas)
                if (z.tipo == TipoZona.Peligro && z.Contiene(p)) return z.factorVelocidad;
            return 1f;
        }

        void LimpiarNivel()
        {
            foreach (var t in temporales) if (t != null) Destroy(t);
            temporales.Clear();
        }

        // ------------------------------------------------------------------ Animación de llegada

        void EmpezarLlegada()
        {
            Estado = EstadoJuego.Llegada;
            ui.OcultarTodo();
            ui.MostrarHud(false);
            tiempoLlegada = 0f;
            pepe.gameObject.SetActive(false);
            camion.position = posicionCamion + Vector3.left * distanciaCamion;
            sonido.Reproducir(sonido.inicio);
        }

        void ActualizarLlegada(float dt)
        {
            tiempoLlegada += dt;
            Vector3 inicio = posicionCamion + Vector3.left * distanciaCamion;

            if (tiempoLlegada < duracionCamion)
            {
                float k = tiempoLlegada / duracionCamion;
                float suave = 1f - Mathf.Pow(1f - k, 3f);
                camion.position = Vector3.Lerp(inicio, posicionCamion, suave) +
                                  new Vector3(0f, Mathf.Abs(Mathf.Sin(tiempoLlegada * 22f)) * 0.04f, 0f);
                return;
            }

            camion.position = posicionCamion;
            if (!pepe.gameObject.activeSelf) pepe.gameObject.SetActive(true);

            float b = Mathf.Clamp01((tiempoLlegada - duracionCamion) / duracionBajada);
            Vector3 desde = posicionCamion + new Vector3(0.35f, 0.35f, 0f);
            Vector3 hasta = colonia.Centro(colonia.Celda(posicionCamion));
            pepe.transform.position = Vector3.Lerp(desde, hasta, b) + new Vector3(0f, Mathf.Sin(b * Mathf.PI) * 0.6f, 0f);

            if (b >= 1f)
            {
                pepe.ColocarEn(posicionCamion);
                Estado = EstadoJuego.Jugando;
                ui.MostrarHud(true);
                ui.Aviso("¡A trabajar! Ve a los botes de basura de las casas");
            }
        }

        // ------------------------------------------------------------------ Bucle principal

        void Update()
        {
            AjustarCamara();
            var k = Keyboard.current;
            float dt = Time.deltaTime;
            bool esc = k != null && k.escapeKey.wasPressedThisFrame;

            switch (Estado)
            {
                case EstadoJuego.SeleccionNiveles:
                    if (esc) IrAlMenu();
                    break;

                case EstadoJuego.Intro:
                    if (esc) Jugar();
                    break;

                case EstadoJuego.Llegada:
                    ActualizarLlegada(dt);
                    break;

                case EstadoJuego.Jugando:
                    if (esc)
                    {
                        Estado = EstadoJuego.Pausa;
                        ui.panelPausa.Mostrar("Pausa", "El juego está en pausa.");
                        break;
                    }
                    ActualizarJuego(k);
                    break;

                case EstadoJuego.Minijuego:
                    minijuego.Actualizar(dt);
                    if (minijuego.Terminado)
                    {
                        tiempoMinijuegoTerminado += dt;
                        if (tiempoMinijuegoTerminado > 1.4f) CasaCompletada();
                    }
                    break;

                case EstadoJuego.Pausa:
                    if (esc) Continuar();
                    break;
            }

            bool conHud = Estado != EstadoJuego.MenuPrincipal && Estado != EstadoJuego.SeleccionNiveles && Estado != EstadoJuego.Victoria
                          && Estado != EstadoJuego.Cinematica;
            if (conHud)
            {
                ui.ActualizarCarga(carga, capacidadBote);
                ui.ActualizarHud(nivelActual + 1, Cfg.titulo, vidas, mandarinas, Cfg.casas, puntos, huesos, pescados,
                                 CalcetinDisponible, recarga, nivelQueDesbloqueaCalcetin + 1);
            }
        }

        void ActualizarJuego(Keyboard k)
        {
            if (recarga > 0f) recarga -= Time.deltaTime;

            if (k != null)
            {
                if (k.lKey.wasPressedThisFrame) Lanzar(true);
                if (k.kKey.wasPressedThisFrame) Lanzar(false);
                if (k.spaceKey.wasPressedThisFrame) UsarCalcetin();
            }

            if (pepe.invulnerable <= 0f)
            {
                foreach (var e in enemigos)
                {
                    if (e.Inofensivo) continue;
                    if (Vector2.Distance(e.transform.position, pepe.transform.position) < 0.7f)
                    {
                        PerderVida(e.EsPerro ? "¡Un perro alcanzó a Pepe! -1 vida" : "¡Un gato alcanzó a Pepe! -1 vida");
                        break;
                    }
                }
            }
            if (Estado != EstadoJuego.Jugando) return;

            // Monumentos históricos: no se pueden pisar
            if (pepe.invulnerable <= 0f)
            {
                foreach (var z in zonas)
                {
                    if (z.tipo == TipoZona.Fragil && z.Contiene(pepe.transform.position))
                    {
                        PerderVida("¡Pepe pisó un monumento histórico! Hay que rodearlo. -1 vida");
                        break;
                    }
                }
            }
            if (Estado != EstadoJuego.Jugando) return;

            // Vaciar el bote en el camión
            Vector3 puntoCamion = colonia.Centro(colonia.Celda(posicionCamion));
            if (carga > 0 && Vector2.Distance(pepe.transform.position, puntoCamion) < 0.3f)
            {
                puntos += puntosPorVaciar;
                carga = 0;
                ui.Aviso("¡Pepe vació su bote en el camión de reciclaje! +" + puntosPorVaciar);
                EventosJuego.BoteVaciado(puntoCamion);
                sonido.Reproducir(sonido.inicio);
            }

            BoteCasa cerca = null;
            foreach (var b in botes)
            {
                if (!b.gameObject.activeSelf || b.Limpio) continue;
                if (Vector2.Distance(pepe.transform.position, b.transform.position) < 0.3f) { cerca = b; break; }
            }
            if (cerca == null) boteAvisado = null;
            else if (carga + Cfg.residuosPorCasa > capacidadBote)
            {
                if (boteAvisado != cerca)
                {
                    ui.Aviso("¡Tu bote está lleno! Llévalo al camión verde para vaciarlo");
                    sonido.Reproducir(sonido.sinRecurso);
                    boteAvisado = cerca;
                }
            }
            else EmpezarMinijuego(cerca);
        }

        // ------------------------------------------------------------------ Acciones

        void Lanzar(bool hueso)
        {
            int tengo = hueso ? huesos : pescados;
            if (tengo <= 0)
            {
                ui.Aviso(hueso ? "¡Ya no te quedan huesos!" : "¡Ya no te quedan pescados!");
                sonido.Reproducir(sonido.sinRecurso);
                return;
            }

            Enemigo mejor = null;
            float mejorD = alcanceLanzamiento;
            foreach (var e in enemigos)
            {
                if (e.EsPerro != hueso || e.Inofensivo) continue;
                float d = Vector2.Distance(e.transform.position, pepe.transform.position);
                if (d < mejorD) { mejorD = d; mejor = e; }
            }
            if (mejor == null)
            {
                ui.Aviso(hueso ? "No hay perros cerca" : "No hay gatos cerca");
                sonido.Reproducir(sonido.sinRecurso);
                return;
            }

            if (hueso) huesos--; else pescados--;
            var p = Instantiate(hueso ? prefabHueso : prefabPescado, pepe.transform.position, Quaternion.identity);
            p.Lanzar(mejor, duracionDistraccion);
            temporales.Add(p.gameObject);
            sonido.Reproducir(sonido.lanzar);
        }

        void UsarCalcetin()
        {
            if (!CalcetinDisponible)
            {
                ui.Aviso("El Calcetín Sucio se gana al completar el Nivel " + nivelQueDesbloqueaCalcetin);
                sonido.Reproducir(sonido.sinRecurso);
                return;
            }
            if (recarga > 0f)
            {
                ui.Aviso("El calcetín se está recargando: " + Mathf.CeilToInt(recarga) + " s");
                sonido.Reproducir(sonido.sinRecurso);
                return;
            }

            int n = 0;
            foreach (var e in enemigos)
            {
                if (Vector2.Distance(e.transform.position, pepe.transform.position) <= radioCalcetin)
                {
                    e.Dormir(duracionCalcetin);
                    n++;
                }
            }
            recarga = recargaCalcetin;
            EventosJuego.Calcetin(pepe.transform.position);
            sonido.Reproducir(sonido.calcetin);
            ui.Aviso(n > 0 ? "¡Fuchi! " + n + (n == 1 ? " animal dormido" : " animales dormidos")
                           : "¡Fuchi! ...pero no había animales cerca");
            var olor = Instantiate(prefabOlor, pepe.transform.position, Quaternion.identity);
            olor.crecerHasta = radioCalcetin * 2f;
            temporales.Add(olor.gameObject);
        }

        void PerderVida(string mensaje)
        {
            vidas--;
            EventosJuego.Golpe(pepe.transform.position);
            sonido.Reproducir(sonido.golpe);
            if (vidas <= 0)
            {
                GuardarRecord();
                sonido.Reproducir(sonido.gameOver);
                Estado = EstadoJuego.GameOver;
                ui.OcultarTodo();
                ui.MostrarHud(false);
                ui.panelGameOver.Mostrar("Pepe necesita descansar",
                    "Los animales no dejaron trabajar a Pepe esta vez.\n\n¿Quieres intentarlo de nuevo?");
                return;
            }
            pepe.ColocarEn(posicionCamion);
            pepe.invulnerable = 2.5f;
            ui.Aviso(mensaje);
        }

        void EmpezarMinijuego(BoteCasa b)
        {
            boteActual = b;
            tiempoMinijuegoTerminado = 0f;
            Estado = EstadoJuego.Minijuego;
            ui.OcultarTodo();
            ui.MostrarHud(false);
            minijuego.Comenzar(Cfg, b.numero, baseResiduos, sonido);
            sonido.Reproducir(sonido.abrirBote);
        }

        void CasaCompletada()
        {
            boteActual.MarcarLimpio();
            EventosJuego.CasaLimpia(boteActual.transform.position);
            mandarinas++;
            puntos += minijuego.Puntos + puntosPorCasa;
            carga += Cfg.residuosPorCasa;

            string premio;
            if (mandarinas % 2 == 1) { huesos++; premio = "+1 hueso"; }
            else { pescados++; premio = "+1 pescado"; }
            if (carga + Cfg.residuosPorCasa > capacidadBote && mandarinas < Cfg.casas)
                ui.Aviso("¡Casa " + boteActual.numero + " limpia! " + premio + "  ·  Tu bote está lleno: vacíalo en el camión");
            else
                ui.Aviso("¡Casa " + boteActual.numero + " limpia! El vecino te regala una mandarina  ·  " + premio);

            if (prefabVecino != null)
            {
                var v = Instantiate(prefabVecino, boteActual.transform.position + new Vector3(0.55f, 0.3f, 0f), Quaternion.identity);
                temporales.Add(v.gameObject);
            }
            var m = Instantiate(prefabMandarina, boteActual.transform.position + new Vector3(0f, 0.4f, 0f), Quaternion.identity);
            temporales.Add(m.gameObject);
            sonido.Reproducir(sonido.mandarina);

            minijuego.gameObject.SetActive(false);
            pepe.invulnerable = 1.5f;
            Estado = EstadoJuego.Jugando;
            ui.MostrarHud(true);

            if (mandarinas >= Cfg.casas) NivelTerminado();
        }

        void NivelTerminado()
        {
            Estado = EstadoJuego.NivelCompletado;
            PlayerPrefs.SetInt(ClaveEstrella + nivelActual, 1);
            if (nivelActual + 1 >= nivelQueDesbloqueaCalcetin && !calcetinGanado)
            {
                calcetinGanado = true;
                calcetinRecienGanado = true;
                PlayerPrefs.SetInt(ClaveCalcetin, 1);
            }
            GuardarRecord();
            PlayerPrefs.Save();
            sonido.Reproducir(sonido.nivelCompletado);

            string cuerpo = "Pepe limpió " + Cfg.casas + " casas y recibió " + mandarinas + " mandarinas.\n¡Ganaste la estrella de este nivel!\n\nPuntos: " + puntos;
            if (calcetinRecienGanado)
                cuerpo += "\n\n¡Ganaste el CALCETÍN SUCIO! Presiona Espacio para dormir a los animales cercanos durante " + duracionCalcetin + " segundos.";
            bool ultimo = nivelActual + 1 >= niveles.Length;
            ui.OcultarTodo();
            ui.MostrarHud(false);
            ui.textoBotonSiguiente.text = ultimo ? "Ver el final" : "Siguiente nivel";
            ui.panelNivelCompletado.Mostrar("¡Nivel " + (nivelActual + 1) + " completado!", cuerpo);
        }

        void MostrarVictoria()
        {
            Estado = EstadoJuego.Victoria;
            sonido.Reproducir(sonido.nivelCompletado);
            ui.OcultarTodo();
            ui.panelVictoria.Mostrar("¡Guardián ambiental!",
                "La Colonia Los Pinos está limpia y sus vecinos ya saben separar su basura. Como agradecimiento, le regalan a Pepe una mandarina: un regalo sencillo que significa el respeto de toda la comunidad.\n\nPepe ya no es un trabajador invisible: es el guardián ambiental del barrio." +
                "\n\nPuntuación final: " + puntos + "   ·   Récord: " + record);
        }

        void MostrarIntro()
        {
            var cfg = Cfg;
            string cats = "";
            for (int i = 0; i < cfg.categorias.Length; i++)
                cats += (i > 0 ? ", " : "") + Categorias.Nombre(cfg.categorias[i]) + " (" + minijuego.TeclaDe(cfg.categorias[i]) + ")";
            ui.OcultarTodo();
            ui.MostrarHud(false);
            var dif = Dificultades.Actual;
            ui.panelIntro.Mostrar("Nivel " + (nivelActual + 1) + ": " + cfg.titulo,
                "Lugar: " + lugarActual + "   ·   Dificultad: " + Dificultades.Nombre(dif) + " (" + enemigos.Count + " animales)\n\n" +
                cfg.introduccion +
                "\n\nObjetivo: limpia " + cfg.casas + " casas y gana " + cfg.casas + " mandarinas." +
                "\nBotes: " + cats + "." +
                "\nTu bote aguanta " + capacidadBote + " residuos: vacíalo en el camión verde." +
                (cfg.zonasFragiles ? "\nNUEVO: no pises los monumentos históricos (pierdes una vida)." : "") +
                (cfg.zonasPeligro ? "\nNUEVO: los charcos tóxicos te hacen más lento." : ""));
        }

        void GuardarRecord()
        {
            if (puntos > record)
            {
                record = puntos;
                PlayerPrefs.SetInt(ClaveRecord, record);
                PlayerPrefs.Save();
            }
        }
    }
}
