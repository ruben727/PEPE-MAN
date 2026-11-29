using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PepeMan
{
    /// <summary>
    /// Minijuego de recolección: la basura cae del cielo, Pepe camina (←/→ o A/D) para atraparla
    /// y saca el bote correcto con una tecla (E orgánico, R reciclable, F no reciclable, G peligroso).
    /// Si se equivoca o se le cae, aprende por qué y el residuo vuelve a salir.
    /// </summary>
    public class Minijuego : MonoBehaviour
    {
        [Header("Textos")]
        public Text titulo;
        public Text progreso;
        public Text retroalimentacion;
        public Text mensajeFinal;
        public Text leyenda;
        public Text ayuda;

        [Header("Escenario")]
        public RectTransform escenario;
        public RectTransform pepe;
        public RectTransform imagenPepe;
        public RectTransform boteEnMano;
        public Image imagenBote;
        public Text letraBote;
        public Text textoSinBote;
        [Tooltip("Objeto que se copia para cada residuo que cae")]
        public RectTransform plantillaResiduo;

        [Header("Tecla para sacar cada bote")]
        public Key teclaOrganico = Key.E;
        public Key teclaReciclable = Key.R;
        public Key teclaNoReciclable = Key.F;
        public Key teclaPeligroso = Key.G;

        [Header("Ajustes")]
        [Tooltip("Píxeles por segundo")]
        public float velocidadPepe = 520f;
        [Tooltip("Lo ajusta la dificultad elegida en el menú (Bajo, Intermedio, Avanzado)")]
        public float multiplicadorCaida = 1f;
        [Tooltip("Convierte la velocidad de caída del GDD (unidades/s) a píxeles por segundo")]
        public float pixelesPorUnidad = 22f;
        [Tooltip("Qué tan lejos (px) puede estar la basura del centro de Pepe y aun así atraparla")]
        public float anchoAtrapar = 62f;
        public float intervaloEntreResiduos = 2.2f;
        public int maximoEnPantalla = 2;
        public int puntosPorAcierto = 100;
        public int bonoSinErrores = 150;

        public bool Terminado { get; private set; }
        public bool Perfecto => Terminado && errores == 0;
        public int Puntos { get; private set; }

        class Cayendo
        {
            public Residuo residuo;
            public RectTransform rt;
            public float x, y;
            public bool pasoLinea;
        }

        readonly List<Cayendo> activos = new List<Cayendo>();
        readonly List<RectTransform> libres = new List<RectTransform>();
        readonly List<Residuo> cola = new List<Residuo>();

        NivelConfig cfg;
        AudioManager sonido;
        float pepeX, espera, tiempoRetro;
        int correctos, necesarios, errores;
        bool tieneBote;
        Categoria boteActual;

        float Ancho => escenario.rect.width;
        float Alto => escenario.rect.height;
        float LineaAtrapar => Alto - (10f + pepe.rect.height + 14f + boteEnMano.rect.height) - 20f;

        public Key TeclaDe(Categoria c)
        {
            switch (c)
            {
                case Categoria.Organico: return teclaOrganico;
                case Categoria.Reciclable: return teclaReciclable;
                case Categoria.NoReciclable: return teclaNoReciclable;
                default: return teclaPeligroso;
            }
        }

        string Teclas()
        {
            string t = "";
            for (int i = 0; i < cfg.categorias.Length; i++)
                t += (i > 0 ? "/" : "") + TeclaDe(cfg.categorias[i]);
            return t;
        }

        public void Comenzar(NivelConfig config, int casa, BaseResiduos baseResiduos, AudioManager audio)
        {
            cfg = config;
            sonido = audio;
            Terminado = false;
            Puntos = 0;
            errores = correctos = 0;
            espera = 0.8f;
            tiempoRetro = 0f;
            tieneBote = false;
            plantillaResiduo.gameObject.SetActive(false);

            foreach (var a in activos) { a.rt.gameObject.SetActive(false); libres.Add(a.rt); }
            activos.Clear();

            var opciones = new List<Residuo>();
            foreach (var r in baseResiduos.residuos)
                if (System.Array.IndexOf(cfg.categorias, r.categoria) >= 0) opciones.Add(r);
            Revolver(opciones);

            // Al menos un residuo de cada categoría cuando sea posible
            var elegidos = new List<Residuo>();
            foreach (var cat in cfg.categorias)
            {
                var r = opciones.Find(x => x.categoria == cat && !elegidos.Contains(x));
                if (r != null && elegidos.Count < cfg.residuosPorCasa) elegidos.Add(r);
            }
            foreach (var r in opciones)
            {
                if (elegidos.Count >= cfg.residuosPorCasa) break;
                if (!elegidos.Contains(r)) elegidos.Add(r);
            }
            Revolver(elegidos);
            cola.Clear();
            cola.AddRange(elegidos);
            necesarios = elegidos.Count;

            gameObject.SetActive(true);
            pepeX = Ancho / 2f;

            titulo.text = "Casa #" + casa + " — ¡Atrapa la basura con el bote correcto!";
            string ley = "";
            foreach (var cat in cfg.categorias)
                ley += "<color=#" + ColorUtility.ToHtmlStringRGB(Categorias.Color(cat)) + ">[" + TeclaDe(cat) + "] " + Categorias.Nombre(cat) + "</color>      ";
            leyenda.text = ley.TrimEnd();
            ayuda.text = "←/→ o A/D: mover a Pepe   ·   " + Teclas() + ": sacar el bote";
            retroalimentacion.text = "";
            Dibujar();
        }

        static void Revolver<T>(List<T> l)
        {
            for (int i = l.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (l[i], l[j]) = (l[j], l[i]);
            }
        }

        public void Actualizar(float dt)
        {
            if (tiempoRetro > 0f) tiempoRetro -= dt;

            if (!Terminado)
            {
                var k = Keyboard.current;
                if (k != null)
                {
                    float dir = 0f;
                    if (k.leftArrowKey.isPressed || k.aKey.isPressed) dir -= 1f;
                    if (k.rightArrowKey.isPressed || k.dKey.isPressed) dir += 1f;
                    pepeX = Mathf.Clamp(pepeX + dir * velocidadPepe * dt, 50f, Ancho - 50f);
                    if (dir != 0f) imagenPepe.localScale = new Vector3(dir < 0f ? -1f : 1f, 1f, 1f);

                    foreach (var cat in cfg.categorias)
                    {
                        if (k[TeclaDe(cat)].wasPressedThisFrame && (!tieneBote || boteActual != cat))
                        {
                            tieneBote = true;
                            boteActual = cat;
                            sonido.Reproducir(sonido.abrirBote);
                        }
                    }
                }

                espera -= dt;
                if (espera <= 0f && cola.Count > 0 && activos.Count < maximoEnPantalla)
                {
                    Soltar();
                    espera = intervaloEntreResiduos;
                }

                float vel = cfg.velocidadCaida * multiplicadorCaida * pixelesPorUnidad;
                for (int i = activos.Count - 1; i >= 0; i--)
                {
                    var c = activos[i];
                    c.y += vel * dt;
                    if (!c.pasoLinea && c.y >= LineaAtrapar)
                    {
                        if (Mathf.Abs(c.x - pepeX) < anchoAtrapar) { Atrapar(c); continue; }
                        c.pasoLinea = true;
                    }
                    if (c.y >= Alto - 24f) Cayo(c);
                }

                if (correctos >= necesarios && activos.Count == 0)
                {
                    Terminado = true;
                    if (errores == 0) Puntos += bonoSinErrores;
                }
            }
            Dibujar();
        }

        void Soltar()
        {
            var r = cola[0];
            cola.RemoveAt(0);
            RectTransform rt;
            if (libres.Count > 0) { rt = libres[libres.Count - 1]; libres.RemoveAt(libres.Count - 1); }
            else { rt = Instantiate(plantillaResiduo, escenario); rt.name = "Residuo"; }
            rt.gameObject.SetActive(true);
            rt.GetComponent<Image>().sprite = r.icono;
            rt.GetComponentInChildren<Text>().text = r.nombre;
            activos.Add(new Cayendo { residuo = r, rt = rt, x = Random.Range(60f, Ancho - 60f), y = -10f });
        }

        void Quitar(Cayendo c)
        {
            c.rt.gameObject.SetActive(false);
            libres.Add(c.rt);
            activos.Remove(c);
        }

        void Regresar(Residuo r) => cola.Insert(cola.Count > 0 ? Random.Range(1, cola.Count + 1) : 0, r);

        void Mensaje(string texto, Color color)
        {
            retroalimentacion.text = texto;
            retroalimentacion.color = color;
            tiempoRetro = 4f;
        }

        void Atrapar(Cayendo c)
        {
            var r = c.residuo;
            if (!tieneBote)
            {
                Mensaje("¡Pepe no tenía un bote listo! Presiona " + Teclas() + " para sacar uno. " + r.nombre + " vuelve a salir.", new Color32(255, 214, 110, 255));
                sonido.Reproducir(sonido.sinRecurso);
                Regresar(r);
            }
            else if (boteActual == r.categoria)
            {
                correctos++;
                Puntos += puntosPorAcierto;
                Mensaje("¡Correcto! " + r.consejo, new Color32(124, 255, 138, 255));
                sonido.Reproducir(sonido.correcto);
            }
            else
            {
                errores++;
                Mensaje("¡Ups! " + r.nombre + " no va en " + Categorias.Nombre(boteActual) + ", va en " +
                        Categorias.Nombre(r.categoria) + ". " + r.consejo, new Color32(255, 154, 138, 255));
                sonido.Reproducir(sonido.incorrecto);
                Regresar(r);
            }
            Quitar(c);
        }

        void Cayo(Cayendo c)
        {
            Mensaje("¡" + c.residuo.nombre + " se cayó al suelo! Vuelve a salir: corre para atraparlo.", new Color32(255, 214, 110, 255));
            sonido.Reproducir(sonido.sinRecurso);
            Regresar(c.residuo);
            Quitar(c);
        }

        void Dibujar()
        {
            progreso.text = correctos + "/" + necesarios + "    +" + Puntos + " pts";
            pepe.anchoredPosition = new Vector2(pepeX, 10f);

            imagenBote.enabled = tieneBote;
            letraBote.enabled = tieneBote;
            if (tieneBote)
            {
                imagenBote.color = Categorias.Color(boteActual);
                letraBote.text = TeclaDe(boteActual).ToString();
            }
            textoSinBote.enabled = !tieneBote && !Terminado;

            foreach (var c in activos) c.rt.anchoredPosition = new Vector2(c.x, -c.y);

            mensajeFinal.gameObject.SetActive(Terminado);
            if (Terminado)
                mensajeFinal.text = Perfecto
                    ? "¡Casa limpia y sin errores! +" + bonoSinErrores + "\nEl vecino sale a darte una mandarina"
                    : "¡Casa limpia!\nEl vecino sale a darte una mandarina";

            retroalimentacion.gameObject.SetActive(tiempoRetro > 0f);
        }
    }
}
