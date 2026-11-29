using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PepeMan
{
    /// <summary>
    /// Intro animada al abrir el juego:
    ///  1) De noche, Pepe camina hasta su camión de basura y se sube.
    ///  2) Llegan más camiones y todos recorren una carretera bordeada de árboles rumbo al trabajo.
    /// Todo se arma por código lejos del mapa y se destruye al terminar.
    /// Se salta con cualquier tecla, clic o botón del control.
    /// </summary>
    public class IntroCinematica : MonoBehaviour
    {
        [Tooltip("Velocidad (unidades/s) a la que corre la carretera con el convoy en marcha")]
        public float velocidadCarretera = 9f;

        static readonly Vector3 Origen = new Vector3(2000f, 2000f, 0f);
        const float Escala = 3f;                 // tamaño de los camiones del carril de enfrente
        const float TamCamara = 6f;
        const float BaseCarrilAtras = -1.3f, BaseCarrilFrente = -3.2f;
        const float BordeArriba = -0.45f, BordeAbajo = -3.8f;

        class Movil { public Transform t; public float paralaje, periodo; public bool reciclar = true; }

        class Camion
        {
            public Transform t;
            public SpriteRenderer sr, faro, brilloFaro, torreta, brilloTorreta;
            public float x, centroY, escala, fase, humo, luces, aplastar;
            public bool motor, enMarcha;
        }

        class Humo { public Transform t; public SpriteRenderer sr; public float vida; }

        GameManager gm;
        System.Action alTerminar;
        Camera cam, camPrincipal;
        EventSystem sistemaEventos;
        readonly List<Canvas> canvasOcultos = new List<Canvas>();
        GameObject canvasIntro;
        Transform raiz;
        Image negro;
        Text subtitulo, titulo, lema, saltar;

        Sprite spPixel, spBrillo, spCono, spCamion, spPepe;
        Material material;
        Sprite[] spArboles, spCasas;
        Font fuente;
        float velocidad, limite, tiempo;
        bool activa, saliendo;

        readonly List<Movil> moviles = new List<Movil>();
        List<Movil> arbolesFondo;
        readonly List<Camion> camiones = new List<Camion>();
        readonly List<Humo> humos = new List<Humo>();
        readonly List<(SpriteRenderer sr, float fase, float vel, float alfa)> estrellas = new List<(SpriteRenderer, float, float, float)>();
        readonly List<Object> creados = new List<Object>();

        // ================================================================== API

        public void Reproducir(GameManager manager, System.Action fin)
        {
            gm = manager;
            alTerminar = fin;
            var srCamion = gm.camion != null ? gm.camion.GetComponentInChildren<SpriteRenderer>(true) : null;
            var srPepe = gm.pepe != null ? gm.pepe.GetComponentInChildren<SpriteRenderer>(true) : null;
            if (srCamion == null || srPepe == null) { fin?.Invoke(); return; }
            spCamion = srCamion.sprite;
            spPepe = srPepe.sprite;
            material = srCamion.sharedMaterial;

            // Ocultar el juego mientras dura la intro
            camPrincipal = gm.camara;
            if (camPrincipal != null) camPrincipal.enabled = false;
            foreach (var c in FindObjectsByType<Canvas>())
                if (c.isRootCanvas && c.enabled) { c.enabled = false; canvasOcultos.Add(c); }
            sistemaEventos = EventSystem.current;
            if (sistemaEventos != null) sistemaEventos.enabled = false;

            CrearCamara();
            CrearSprites();
            CrearMundo();
            CrearInterfaz();

            activa = true;
            StartCoroutine(Guion());
        }

        // ================================================================== Guion

        IEnumerator Guion()
        {
            var mio = camiones[0];
            var pepe = Obj("Pepe", spPepe, Vector2.zero, Vector2.one * Escala * 0.68f, 14, Color.white);
            float altoPepe = spPepe.bounds.size.y * Escala * 0.68f;
            float sueloPepe = BaseCarrilFrente + altoPepe / 2f;
            float xPuerta = mio.x + 1.3f;
            pepe.transform.localPosition = new Vector3(-TamCamara * cam.aspect - 1f, sueloPepe, 0f);

            // --- 1. Pepe llega caminando a su camión
            yield return Durante(1f, k => negro.color = new Color(0f, 0f, 0f, 1f - k));
            StartCoroutine(Aparecer(subtitulo, "4:50 a.m.  ·  Pepe empieza su turno", 0.5f));

            float xIni = pepe.transform.localPosition.x;
            float duracionCaminata = (xPuerta - xIni) / 5f;
            yield return Durante(duracionCaminata, k =>
            {
                float x = Mathf.Lerp(xIni, xPuerta, k);
                float salto = Mathf.Abs(Mathf.Sin(tiempo * 11f)) * 0.14f;
                pepe.transform.localPosition = new Vector3(x, sueloPepe + salto, 0f);
            });
            yield return Esperar(0.25f);

            // --- 2. Se sube a la cabina
            Vector3 desde = pepe.transform.localPosition;
            Vector3 hasta = new Vector3(mio.x + 0.95f, mio.centroY + 0.35f, 0f);
            yield return Durante(0.6f, k =>
            {
                Vector3 p = Vector3.Lerp(desde, hasta, k);
                p.y += Mathf.Sin(k * Mathf.PI) * 1.6f;
                pepe.transform.localPosition = p;
                if (k > 0.5f) pepe.sortingOrder = mio.sr.sortingOrder - 1;   // entra detrás de la puerta
                pepe.transform.localScale = Vector3.one * Escala * 0.68f * Mathf.Lerp(1f, 0.55f, k);
            });
            pepe.gameObject.SetActive(false);
            mio.aplastar = 0.12f;
            Sonar(gm.sonido != null ? gm.sonido.golpe : null);
            yield return Esperar(0.35f);

            // Arranca: motor, luces y torreta
            mio.motor = true;
            Sonar(gm.sonido != null ? gm.sonido.inicio : null);
            yield return Durante(0.5f, k => mio.luces = k);
            StartCoroutine(Desaparecer(subtitulo, 0.4f));
            yield return Esperar(0.5f);

            // --- 3. Llegan los demás camiones y salen todos a la carretera
            StartCoroutine(Aparecer(subtitulo, "Los camiones de basura salen a la carretera...", 0.5f));
            mio.enMarcha = true;
            var metas = new float[camiones.Count];
            var salidas = new float[camiones.Count];
            for (int i = 1; i < camiones.Count; i++)
            {
                var c = camiones[i];
                metas[i] = c.x;
                salidas[i] = c.x - (2f * limite + 8f);
                c.x = salidas[i];
                c.motor = c.enMarcha = true;
                c.luces = 1f;
                c.t.gameObject.SetActive(true);
            }
            yield return Durante(3.4f, k =>
            {
                velocidad = velocidadCarretera * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k * 1.6f));
                for (int i = 1; i < camiones.Count; i++)
                {
                    float ki = Mathf.Clamp01((k - (i - 1) * 0.07f) / 0.65f);
                    camiones[i].x = Mathf.Lerp(salidas[i], metas[i], 1f - Mathf.Pow(1f - ki, 3f));
                }
            });

            // --- 4. Título
            StartCoroutine(Desaparecer(subtitulo, 0.4f));
            yield return Esperar(0.3f);
            StartCoroutine(Aparecer(titulo, "PEPE-MAN", 0.8f));
            yield return Esperar(0.4f);
            StartCoroutine(Aparecer(lema, "Rumbo a la colonia... ¡a separar la basura!", 0.8f));
            yield return Esperar(2.6f);
            StartCoroutine(Desaparecer(titulo, 0.6f));
            StartCoroutine(Desaparecer(lema, 0.6f));

            // --- 5. Llegan a la colonia: letrero de bienvenida, casas y el convoy se detiene
            yield return LlegadaColonia();

            // --- 6. Los camiones entran a la colonia
            var xs = new float[camiones.Count];
            for (int i = 0; i < camiones.Count; i++) xs[i] = camiones[i].x;
            yield return Durante(2.4f, k =>
            {
                float t = k * 2.4f;
                for (int i = 0; i < camiones.Count; i++)
                {
                    float ti = Mathf.Max(0f, t - i * 0.12f);
                    camiones[i].x = xs[i] + ti * ti * 5f;
                }
                if (k > 0.6f) negro.color = new Color(0f, 0f, 0f, (k - 0.6f) / 0.4f);
            });
            Terminar();
        }

        IEnumerator LlegadaColonia()
        {
            float medio = TamCamara * cam.aspect;

            // Los árboles de la orilla se acaban y empiezan las casas
            foreach (var m in arbolesFondo)
            {
                m.reciclar = false;
                if (m.t.localPosition.x > medio - 1f) m.t.gameObject.SetActive(false);
            }
            var letrero = CrearLetrero("Bienvenidos a la\nCOLONIA LOS PINOS");
            letrero.localPosition = new Vector3(medio + 6f, BordeArriba, 0f);
            moviles.Add(new Movil { t = letrero, paralaje = 1f, reciclar = false });

            var casas = new List<Transform>();
            for (int i = 0; i < 9; i++)
            {
                var c = Obj("Casa", spCasas[i % spCasas.Length], new Vector2(medio + 6f + i * 4.4f, -0.3f), Vector2.one, -48,
                            new Color(0.8f, 0.85f, 1f)).transform;
                moviles.Add(new Movil { t = c, paralaje = 0.8f, reciclar = false });
                casas.Add(c);
            }

            StartCoroutine(Aparecer(subtitulo, "Llegando a la Colonia Los Pinos...", 0.6f));

            // Seguir a velocidad normal y frenar para que las casas queden llenando la pantalla
            const float frenado = 3f;
            float v0 = Mathf.Max(velocidad, 0.1f);
            float distanciaFreno = 0.8f * v0 * frenado / 2f;
            float meta = -medio + 2.2f;
            float limiteEspera = 6f;
            while (casas[0].localPosition.x > meta + distanciaFreno && limiteEspera > 0f)
            {
                limiteEspera -= Time.deltaTime;
                yield return null;
            }
            yield return Durante(frenado, k => velocidad = v0 * (1f - k));
            velocidad = 0f;
            yield return Esperar(0.8f);
            StartCoroutine(Desaparecer(subtitulo, 0.5f));
        }

        Transform CrearLetrero(string texto)
        {
            var t = new GameObject("Letrero colonia").transform;
            t.SetParent(raiz, false);
            Obj("Poste izq", spPixel, new Vector2(-1.6f, 1.1f), new Vector2(0.14f, 2.2f), -42, H("#8A8F99"), t);
            Obj("Poste der", spPixel, new Vector2(1.6f, 1.1f), new Vector2(0.14f, 2.2f), -42, H("#8A8F99"), t);
            Obj("Borde", spPixel, new Vector2(0f, 2.65f), new Vector2(4.6f, 1.4f), -41, H("#F2F2F2"), t);
            Obj("Tablero", spPixel, new Vector2(0f, 2.65f), new Vector2(4.4f, 1.2f), -40, H("#1E7A3E"), t);
            Obj("Brillo", spBrillo, new Vector2(0f, 2.65f), new Vector2(6f, 3f), -43, new Color(1f, 0.9f, 0.6f, 0.18f), t);

            var go = new GameObject("Texto");
            go.transform.SetParent(t, false);
            go.transform.localPosition = new Vector3(0f, 2.65f, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.text = texto;
            tm.font = fuente;
            tm.fontSize = 64;
            tm.characterSize = 0.04f;
            tm.lineSpacing = 0.9f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontStyle = FontStyle.Bold;
            tm.color = Color.white;
            var mr = go.GetComponent<MeshRenderer>();
            if (fuente != null) mr.sharedMaterial = fuente.material;
            mr.sortingOrder = -39;
            return t;
        }

        Sprite CasaLateral(Color muro, Color techo, int semilla)
        {
            var rnd = new System.Random(semilla);
            Color borde = H("#14100C"), puerta = H("#5A3A22"), luz = H("#FFD86B"), apagada = H("#34415E");
            bool ventanaIzq = rnd.NextDouble() < 0.8, ventanaDer = rnd.NextDouble() < 0.6;
            var tex = Tex(32, 28, (x, y) =>
            {
                if (y >= 16)
                {
                    float mitad = 16f - (y - 16) * 1.3f;
                    float d = Mathf.Abs(x + 0.5f - 16f);
                    if (x >= 22 && x <= 24 && y <= 26 && d > mitad - 3f) return H("#6B4A3A");
                    if (d > mitad) return Color.clear;
                    if (d > mitad - 1f || y == 16) return borde;
                    return y % 2 == 0 ? techo : new Color(techo.r * 0.85f, techo.g * 0.85f, techo.b * 0.85f, 1f);
                }
                if (x < 2 || x > 29) return Color.clear;
                if (x == 2 || x == 29 || y == 0) return borde;
                if (x >= 13 && x <= 18 && y <= 9) return (x == 13 || x == 18 || y == 9) ? borde : (x == 17 && y == 5 ? luz : puerta);
                bool izq = x >= 5 && x <= 10 && y >= 6 && y <= 11;
                bool der = x >= 21 && x <= 26 && y >= 6 && y <= 11;
                if (izq || der)
                {
                    int x0 = izq ? 5 : 21;
                    if (x == x0 || x == x0 + 5 || y == 6 || y == 11 || x == x0 + 3 || y == 9) return borde;
                    return (izq ? ventanaIzq : ventanaDer) ? luz : apagada;
                }
                return muro;
            });
            return Spr(tex, 8f, new Vector2(0.5f, 0f));
        }

        IEnumerator Salida()
        {
            float a0 = negro.color.a;
            yield return Durante(0.35f, k => negro.color = new Color(0f, 0f, 0f, Mathf.Lerp(a0, 1f, k)));
            Terminar();
        }

        void Terminar()
        {
            if (!activa) return;
            activa = false;
            StopAllCoroutines();
            if (raiz != null) Destroy(raiz.gameObject);
            if (canvasIntro != null) Destroy(canvasIntro);
            if (cam != null) Destroy(cam.gameObject);
            foreach (var o in creados) if (o != null) Destroy(o);
            creados.Clear();
            moviles.Clear(); camiones.Clear(); humos.Clear(); estrellas.Clear();

            if (camPrincipal != null) camPrincipal.enabled = true;
            foreach (var c in canvasOcultos) if (c != null) c.enabled = true;
            canvasOcultos.Clear();
            if (sistemaEventos != null) sistemaEventos.enabled = true;
            alTerminar?.Invoke();
        }

        // ================================================================== Bucle

        void Update()
        {
            if (!activa) return;
            float dt = Time.deltaTime;
            tiempo += dt;

            if (!saliendo && tiempo > 0.3f && QuiereSaltar())
            {
                saliendo = true;
                StopAllCoroutines();
                StartCoroutine(Salida());
            }

            // Capas que se desplazan (árboles, farolas, rayas de la carretera, cerros)
            foreach (var m in moviles)
            {
                var p = m.t.localPosition;
                p.x -= velocidad * m.paralaje * dt;
                if (m.reciclar && p.x < -limite - 4f) p.x += m.periodo;
                m.t.localPosition = p;
            }

            foreach (var e in estrellas)
            {
                var c = e.sr.color;
                c.a = e.alfa * (0.55f + 0.45f * Mathf.Sin(tiempo * e.vel + e.fase));
                e.sr.color = c;
            }

            foreach (var c in camiones)
            {
                float y = c.centroY;
                if (c.enMarcha && velocidad > 0.5f) y += Mathf.Abs(Mathf.Sin(tiempo * 10f + c.fase)) * 0.06f * c.escala / Escala;
                else if (c.motor) y += Mathf.Sin(tiempo * 45f + c.fase) * 0.012f;
                c.aplastar = Mathf.MoveTowards(c.aplastar, 0f, dt * 0.5f);
                c.t.localPosition = new Vector3(c.x, y - c.aplastar * c.escala * 0.45f, 0f);
                c.t.localScale = new Vector3(c.escala * (1f + c.aplastar * 0.5f), c.escala * (1f - c.aplastar), 1f);

                c.faro.color = new Color(1f, 0.95f, 0.72f, 0.3f * c.luces);
                c.brilloFaro.color = new Color(1f, 0.95f, 0.75f, 0.85f * c.luces);
                bool encendida = c.motor && Mathf.Sin(tiempo * 9f + c.fase) > 0f;
                c.torreta.color = encendida ? new Color(1f, 0.62f, 0.12f) : new Color(0.45f, 0.25f, 0.08f);
                c.brilloTorreta.color = new Color(1f, 0.55f, 0.1f, encendida ? 0.55f : 0f);

                if (c.motor)
                {
                    c.humo -= dt;
                    if (c.humo <= 0f)
                    {
                        c.humo = c.enMarcha ? 0.09f : 0.35f;
                        CrearHumo(c);
                    }
                }
            }

            for (int i = humos.Count - 1; i >= 0; i--)
            {
                var h = humos[i];
                h.vida += dt;
                float k = h.vida / 1.1f;
                if (k >= 1f) { Destroy(h.t.gameObject); humos.RemoveAt(i); continue; }
                var p = h.t.localPosition;
                p.x -= (velocidad * 0.85f + 0.4f) * dt;
                p.y += 0.45f * dt;
                h.t.localPosition = p;
                h.t.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.6f, k);
                h.sr.color = new Color(0.62f, 0.64f, 0.7f, 0.45f * (1f - k));
            }
        }

        static bool QuiereSaltar()
        {
            var k = Keyboard.current;
            if (k != null && k.anyKey.wasPressedThisFrame) return true;
            var m = Mouse.current;
            if (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame)) return true;
            var g = Gamepad.current;
            return g != null && (g.buttonSouth.wasPressedThisFrame || g.startButton.wasPressedThisFrame);
        }

        void CrearHumo(Camion c)
        {
            Vector3 mundo = c.t.TransformPoint(new Vector3(-0.82f, -0.28f, 0f));
            var sr = Obj("Humo", spBrillo, raiz.InverseTransformPoint(mundo), Vector2.one * 0.5f, c.sr.sortingOrder - 1, Color.clear);
            humos.Add(new Humo { t = sr.transform, sr = sr });
        }

        void Sonar(AudioClip clip)
        {
            if (gm.sonido != null && clip != null) gm.sonido.Reproducir(clip);
        }

        // ================================================================== Construcción

        void CrearCamara()
        {
            var go = new GameObject("Camara Intro");
            go.transform.position = Origen + new Vector3(0f, 0f, -10f);
            cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = TamCamara;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = H("#070B1F");
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            if (camPrincipal != null) cam.depth = camPrincipal.depth + 1f;
            limite = TamCamara * Mathf.Max(cam.aspect, 2.4f) + 2f;

            raiz = new GameObject("Intro (cinemática)").transform;
            raiz.position = Origen;
        }

        void CrearSprites()
        {
            spPixel = Spr(Tex(4, 4, (x, y) => Color.white), 4f, new Vector2(0.5f, 0.5f));

            spBrillo = Spr(Tex(64, 64, (x, y) =>
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32f, 32f)) / 32f;
                float a = Mathf.Clamp01(1f - d);
                return new Color(1f, 1f, 1f, a * a);
            }, FilterMode.Bilinear), 64f, new Vector2(0.5f, 0.5f));

            // Cono de luz de los faros (sale hacia la derecha)
            spCono = Spr(Tex(96, 40, (x, y) =>
            {
                float u = x / 95f;
                float ancho = 2.5f + u * 17.5f;
                float v = Mathf.Abs(y + 0.5f - 20f) / ancho;
                float a = Mathf.Clamp01(1f - v) * Mathf.Pow(1f - u, 1.4f);
                return new Color(1f, 1f, 1f, a);
            }, FilterMode.Bilinear), 96f / 2.7f, new Vector2(0f, 0.5f));

            spArboles = new[] { ArbolRedondo(), ArbolPino(), ArbolAlto() };
            spCasas = new[]
            {
                CasaLateral(H("#E9E2CF"), H("#A63F2C"), 1),
                CasaLateral(H("#5FA36A"), H("#7A2E22"), 2),
                CasaLateral(H("#C8553D"), H("#5A2A22"), 3),
                CasaLateral(H("#D9C27A"), H("#3F5A7A"), 4),
            };
        }

        void CrearMundo()
        {
            float ancho = 2f * limite + 10f;

            // Cielo
            var cielo = Tex(1, 64, (x, y) =>
            {
                float k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(26f, 63f, y));
                return Color.Lerp(H("#22305E"), H("#060A1C"), k);
            }, FilterMode.Bilinear);
            Obj("Cielo", Spr(cielo, 1f, new Vector2(0.5f, 0.5f)), new Vector2(0f, 0f), new Vector2(ancho, 2f * TamCamara / 64f + 0.01f), -100, Color.white);

            // Estrellas
            for (int i = 0; i < 90; i++)
            {
                float tam = Random.Range(0.05f, 0.12f);
                float alfa = Random.Range(0.45f, 1f);
                var e = Obj("Estrella", spPixel, new Vector2(Random.Range(-limite, limite), Random.Range(1.2f, TamCamara)),
                            Vector2.one * tam, -95, new Color(1f, 1f, 0.92f, alfa));
                estrellas.Add((e, Random.value * 10f, Random.Range(1.5f, 4f), alfa));
            }

            // Luna
            var luna = Tex(32, 32, (x, y) =>
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                if (Vector2.Distance(p, new Vector2(16f, 16f)) > 14f) return Color.clear;
                if (Vector2.Distance(p, new Vector2(11f, 19f)) < 3f || Vector2.Distance(p, new Vector2(19f, 10f)) < 2.2f ||
                    Vector2.Distance(p, new Vector2(21f, 21f)) < 1.6f) return H("#D8D2AE");
                return H("#F5F1D6");
            });
            Obj("Brillo luna", spBrillo, new Vector2(-7.5f, 4.1f), Vector2.one * 5.5f, -93, new Color(0.85f, 0.88f, 1f, 0.28f));
            Obj("Luna", Spr(luna, 16f, new Vector2(0.5f, 0.5f)), new Vector2(-7.5f, 4.1f), Vector2.one, -92, Color.white);

            // Cerros lejanos
            var cerro = Tex(160, 30, (x, y) =>
            {
                float t = x / 160f * Mathf.PI * 2f;
                float h = 15f + 6f * Mathf.Sin(t) + 3f * Mathf.Sin(t * 3f + 1f) + 1.5f * Mathf.Sin(t * 7f + 2f);
                if (y > h) return Color.clear;
                return y > h - 1.2f ? H("#26335A") : H("#151E38");
            });
            var spCerro = Spr(cerro, 8f, new Vector2(0f, 0f));
            Fila(i => Obj("Cerro", spCerro, Vector2.zero, Vector2.one, -85, Color.white).transform, 20f, 0.12f, -0.7f);

            // Filas de árboles al fondo (dos filas ordenadas, la más lejana más pequeña y oscura)
            Fila(i => Obj("Arbol lejano", spArboles[i % 3], Vector2.zero, Vector2.one * 0.7f, -70, new Color(0.38f, 0.45f, 0.62f)).transform, 1.7f, 0.45f, 0.25f);
            arbolesFondo = Fila(i => Obj("Arbol", spArboles[i % 3], Vector2.zero, Vector2.one * (i % 3 == 2 ? 1.05f : 1f), -50, new Color(0.72f, 0.82f, 0.95f)).transform, 2.3f, 0.8f, -0.25f);

            // Pasto, carretera y banqueta
            Rect("Pasto fondo", -ancho / 2f, BordeArriba, ancho / 2f, 0.1f, -45, H("#13281C"));
            Rect("Carretera", -ancho / 2f, BordeAbajo, ancho / 2f, BordeArriba, -32, H("#2A2D35"));
            Rect("Orilla arriba", -ancho / 2f, BordeArriba - 0.1f, ancho / 2f, BordeArriba, -31, H("#C9CCD4"));
            Rect("Orilla abajo", -ancho / 2f, BordeAbajo, ancho / 2f, BordeAbajo + 0.1f, -31, H("#C9CCD4"));
            Rect("Pasto frente", -ancho / 2f, -TamCamara - 1f, ancho / 2f, BordeAbajo, -32, H("#0E1F15"));
            float medio = (BaseCarrilAtras + BaseCarrilFrente) / 2f + 0.1f;
            Fila(i => Obj("Raya", spPixel, new Vector2(0f, medio), new Vector2(1.3f, 0.12f), -30, H("#E8C547")).transform, 2.6f, 1f, medio);

            // Farolas a la orilla de la carretera
            Fila(i => CrearFarola(), 8f, 1f, BordeArriba);

            // Fila de árboles de enfrente (más grandes y oscuros, pasan más rápido)
            Fila(i => Obj("Arbol frente", spArboles[i % 2 == 0 ? 0 : 2], Vector2.zero, Vector2.one * 1.45f, 50, new Color(0.3f, 0.38f, 0.48f)).transform, 3.3f, 1.35f, -8.9f);

            // Camiones: el primero es el de Pepe (carril de enfrente)
            camiones.Add(CrearCamion(4.5f, true));
            camiones.Add(CrearCamion(-2.6f, true));
            camiones.Add(CrearCamion(-9.7f, true));
            camiones.Add(CrearCamion(8.6f, false));
            camiones.Add(CrearCamion(1.0f, false));
            camiones.Add(CrearCamion(-6.2f, false));
            for (int i = 1; i < camiones.Count; i++) camiones[i].t.gameObject.SetActive(false);
        }

        Transform CrearFarola()
        {
            var f = new GameObject("Farola").transform;
            f.SetParent(raiz, false);
            Obj("Poste", spPixel, new Vector2(0f, 2.05f), new Vector2(0.13f, 4.1f), -40, H("#3B414E"), f);
            Obj("Brazo", spPixel, new Vector2(0.42f, 4.05f), new Vector2(0.9f, 0.1f), -40, H("#3B414E"), f);
            Obj("Foco", spPixel, new Vector2(0.82f, 3.95f), new Vector2(0.42f, 0.13f), -39, H("#FFEBB0"), f);
            Obj("Brillo", spBrillo, new Vector2(0.82f, 3.8f), Vector2.one * 2.6f, -38, new Color(1f, 0.88f, 0.55f, 0.45f), f);
            Obj("Luz en el piso", spBrillo, new Vector2(0.82f, -0.9f), new Vector2(5f, 1.3f), -29, new Color(1f, 0.85f, 0.5f, 0.16f), f);
            return f;
        }

        Camion CrearCamion(float x, bool frente)
        {
            float esc = frente ? Escala : Escala * 0.8f;
            float alto = spCamion.bounds.size.y * esc;
            float centro = (frente ? BaseCarrilFrente : BaseCarrilAtras) + alto / 2f;
            int orden = frente ? 10 : 0;
            var sr = Obj("Camion de basura", spCamion, new Vector2(x, centro), Vector2.one * esc, orden,
                         frente ? Color.white : new Color(0.78f, 0.82f, 0.95f));
            var t = sr.transform;
            Vector2 tam = spCamion.bounds.size;
            var c = new Camion { t = t, sr = sr, x = x, centroY = centro, escala = esc, fase = Random.value * 10f };
            Vector2 faro = new Vector2(tam.x * 0.47f, -tam.y * 0.11f);
            c.faro = Obj("Faro", spCono, faro, Vector2.one, orden + 2, Color.clear, t);
            c.brilloFaro = Obj("Brillo faro", spBrillo, faro, Vector2.one * 0.35f, orden + 3, Color.clear, t);
            Vector2 torreta = new Vector2(tam.x * 0.28f, tam.y * 0.53f);
            c.torreta = Obj("Torreta", spPixel, torreta, new Vector2(0.14f, 0.09f), orden + 1, Color.clear, t);
            c.brilloTorreta = Obj("Brillo torreta", spBrillo, torreta, Vector2.one * 0.7f, orden + 3, Color.clear, t);
            return c;
        }

        void CrearInterfaz()
        {
            canvasIntro = new GameObject("Canvas Intro", typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasIntro.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            var esc = canvasIntro.GetComponent<CanvasScaler>();
            esc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            esc.referenceResolution = new Vector2(1280f, 720f);
            esc.matchWidthOrHeight = 0.5f;

            fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titulo = Texto("Titulo", fuente, 104, new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), TextAnchor.MiddleCenter, FontStyle.Bold, H("#FF8A2A"));
            lema = Texto("Lema", fuente, 30, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), TextAnchor.MiddleCenter, FontStyle.Normal, Color.white);
            subtitulo = Texto("Subtitulo", fuente, 30, new Vector2(0.5f, 0f), new Vector2(0f, 40f), TextAnchor.MiddleCenter, FontStyle.Bold, H("#FFF3C4"));
            saltar = Texto("Saltar", fuente, 18, new Vector2(1f, 0f), new Vector2(-24f, 14f), TextAnchor.LowerRight, FontStyle.Normal, new Color(1f, 1f, 1f, 0.55f));
            saltar.text = "Presiona cualquier tecla para saltar la intro";

            var go = new GameObject("Fundido", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvasIntro.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            negro = go.GetComponent<Image>();
            negro.color = Color.black;
            negro.raycastTarget = false;
        }

        Text Texto(string nombre, Font fuente, int tam, Vector2 ancla, Vector2 pos, TextAnchor alineacion, FontStyle estilo, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform));
            go.transform.SetParent(canvasIntro.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = ancla;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(1200f, tam * 1.6f);
            var t = go.AddComponent<Text>();
            t.font = fuente;
            t.fontSize = tam;
            t.fontStyle = estilo;
            t.alignment = alineacion;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.color = new Color(color.r, color.g, color.b, nombre == "Saltar" ? color.a : 0f);
            var sombra = go.AddComponent<Outline>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.85f);
            sombra.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        // ================================================================== Árboles (vista de lado)

        Sprite ArbolRedondo()
        {
            var bolas = new[] { new Vector3(10f, 18f, 7.5f), new Vector3(5.5f, 14.5f, 4.5f), new Vector3(14.5f, 14.5f, 4.5f), new Vector3(10f, 22.5f, 5f) };
            return ArbolDeBolas(20, 28, bolas, new Vector2(7f, 23f));
        }

        Sprite ArbolAlto()
        {
            var bolas = new[] { new Vector3(10f, 14f, 4.5f), new Vector3(10f, 19f, 5f), new Vector3(10f, 24f, 4f) };
            return ArbolDeBolas(20, 30, bolas, new Vector2(7.5f, 25f));
        }

        Sprite ArbolDeBolas(int w, int h, Vector3[] bolas, Vector2 luz)
        {
            bool Dentro(int x, int y)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                foreach (var b in bolas) if (Vector2.Distance(p, b) <= b.z) return true;
                return false;
            }
            var tex = Tex(w, h, (x, y) =>
            {
                if (Dentro(x, y))
                {
                    if (!Dentro(x - 1, y) || !Dentro(x + 1, y) || !Dentro(x, y + 1) || !Dentro(x, y - 1)) return H("#0F2E1E");
                    if (Vector2.Distance(new Vector2(x, y), luz) < 4.5f) return H("#3E8A5C");
                    if (y < 13 || x > w * 0.65f) return H("#1B4A31");
                    return H("#286B45");
                }
                int cx = w / 2;
                if (y < 12 && (x == cx - 1 || x == cx)) return x == cx - 1 ? H("#6B4A2E") : H("#4A321F");
                return Color.clear;
            });
            return Spr(tex, 8f, new Vector2(0.5f, 0f));
        }

        Sprite ArbolPino()
        {
            const int w = 20, h = 30;
            float Mitad(int y)
            {
                if (y < 4) return -1f;
                float k = (y - 4) / 26f;
                float tramo = ((y - 4) % 8) / 8f;
                return (1f - k) * 9.5f * (0.55f + 0.45f * (1f - tramo));
            }
            bool Dentro(int x, int y) => Mathf.Abs(x + 0.5f - w / 2f) <= Mitad(y);
            var tex = Tex(w, h, (x, y) =>
            {
                if (Dentro(x, y))
                {
                    if (!Dentro(x - 1, y) || !Dentro(x + 1, y) || !Dentro(x, y + 1)) return H("#0E2A22");
                    return x + 0.5f < w / 2f - 1f ? H("#2F7556") : H("#1C4E3A");
                }
                if (y < 5 && (x == w / 2 - 1 || x == w / 2)) return H("#4A321F");
                return Color.clear;
            });
            return Spr(tex, 8f, new Vector2(0.5f, 0f));
        }

        // ================================================================== Utilidades

        List<Movil> Fila(System.Func<int, Transform> crear, float espacio, float paralaje, float y)
        {
            int n = Mathf.CeilToInt((2f * limite + 8f) / espacio) + 1;
            float periodo = n * espacio;
            var fila = new List<Movil>();
            for (int i = 0; i < n; i++)
            {
                var t = crear(i);
                t.localPosition = new Vector3(-limite - 4f + i * espacio, y, 0f);
                var m = new Movil { t = t, paralaje = paralaje, periodo = periodo };
                moviles.Add(m);
                fila.Add(m);
            }
            return fila;
        }

        IEnumerator Durante(float duracion, System.Action<float> paso)
        {
            float t = 0f;
            while (t < duracion)
            {
                paso(t / duracion);
                yield return null;
                t += Time.deltaTime;
            }
            paso(1f);
        }

        IEnumerator Esperar(float s)
        {
            float t = 0f;
            while (t < s) { yield return null; t += Time.deltaTime; }
        }

        IEnumerator Aparecer(Text t, string texto, float dur)
        {
            t.text = texto;
            Color c = t.color;
            yield return Durante(dur, k => t.color = new Color(c.r, c.g, c.b, k));
        }

        IEnumerator Desaparecer(Text t, float dur)
        {
            Color c = t.color;
            float a0 = c.a;
            yield return Durante(dur, k => t.color = new Color(c.r, c.g, c.b, Mathf.Lerp(a0, 0f, k)));
        }

        SpriteRenderer Obj(string nombre, Sprite s, Vector2 pos, Vector2 escala, int orden, Color color, Transform padre = null)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre != null ? padre : raiz, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(escala.x, escala.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            if (material != null) sr.sharedMaterial = material;
            sr.sprite = s;
            sr.sortingOrder = orden;
            sr.color = color;
            return sr;
        }

        SpriteRenderer Rect(string nombre, float x0, float y0, float x1, float y1, int orden, Color c) =>
            Obj(nombre, spPixel, new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f), new Vector2(x1 - x0, y1 - y0), orden, c);

        Texture2D Tex(int w, int h, System.Func<int, int, Color> f, FilterMode filtro = FilterMode.Point)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = filtro, wrapMode = TextureWrapMode.Clamp };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = f(x, y);
            t.SetPixels(px);
            t.Apply();
            creados.Add(t);
            return t;
        }

        Sprite Spr(Texture2D t, float ppu, Vector2 pivote)
        {
            var s = Sprite.Create(t, new UnityEngine.Rect(0f, 0f, t.width, t.height), pivote, ppu, 0, SpriteMeshType.FullRect);
            creados.Add(s);
            return s;
        }

        static Color H(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

        void OnDestroy()
        {
            foreach (var o in creados) if (o != null) Destroy(o);
        }
    }
}
