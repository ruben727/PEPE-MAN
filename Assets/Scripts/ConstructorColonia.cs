using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace PepeMan
{
    /// <summary>Lo que el GameManager necesita saber de la colonia recién armada.</summary>
    public class ResultadoColonia
    {
        public string nombre;
        public Vector3 camion;
        public readonly List<Vector3> apariciones = new List<Vector3>();
    }

    /// <summary>
    /// Arma una colonia distinta para cada nivel: trazo de calles, tiles, casas, farolas,
    /// zonas especiales y puntos de aparición de los animales.
    /// El nivel 1 conserva la colonia original de la escena.
    /// </summary>
    public class ConstructorColonia : MonoBehaviour
    {
        // Leyenda:  #  barda/muro      H  casa (3x2)        P  decoración (árboles, sembradíos...)
        //           A  agua/fuente/kiosco                   X  obstáculo (contenedor, basura, jardinera)
        //           .  calle            ,  sendero/plaza    T  camión       a..m  bote (bajo la puerta)
        static readonly string[][] Mapas =
        {
            new[] { // 1. Colonia Los Pinos (original)
                "#######################",
                "#.....................#",
                "#.HHH.HHH.PPP.HHH.HHH.#",
                "#.HHH.HHH.PPP.HHH.HHH.#",
                "#..a...i.......l...b..#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#......c...j...d......#",
                "#.HHH.PPPPPPP.HHH.HHH.#",
                "#.HHH.PPPPPPP.HHH.HHH.#",
                "#..e.....T.........f..#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#..k...g.......h...m..#",
                "#######################",
            },
            new[] { // 2. Barrio Tecnológico (ciudad)
                "#######################",
                "#.....................#",
                "#.HHH.HHH.#.#.HHH.HHH.#",
                "#.HHH.HHH.....HHH.HHH.#",
                "#..a...b.......c...d..#",
                "#X###.###.,,,.###.###X#",
                "#.........,A,.........#",
                "#.HHH.HHH.,,,.HHH.HHH.#",
                "#.HHH.HHH.###.HHH.HHH.#",
                "#..e...f...T...g...h..#",
                "#.###.###.###.###.###.#",
                "#.HHH.HHH.....HHH.HHH.#",
                "#.HHH.HHH.#.#.HHH.HHH.#",
                "#..i...j.......k...l..#",
                "#######################",
            },
            new[] { // 3. Rancho La Composta (campo)
                "#######################",
                "#,,,,,,,,,,#,,,,,,,,,,#",
                "#,HHH,PPPP,,,PPPP,HHH,#",
                "#,HHH,PPPP,#,PPPP,HHH,#",
                "#,,a,,,,,,,#,,,,,,,b,,#",
                "#,PPPP,HHH,,,HHH,PPPP,#",
                "#,PPPP,HHH,A,HHH,PPPP,#",
                "#,,,,,,,c,,A,,d,,,,,,,#",
                "#,HHH,PPPP,,,PPPP,HHH,#",
                "#,HHH,PPPP,T,PPPP,HHH,#",
                "#,,e,,,,,,,,,,,,,,,f,,#",
                "#,HHH,HHH,PPP,HHH,HHH,#",
                "#,HHH,HHH,PPP,HHH,HHH,#",
                "#,,g,,,h,,,,,,,i,,,j,,#",
                "#######################",
            },
            new[] { // 4. Centro Histórico (plaza con kiosco)
                "#######################",
                "#.....................#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#..a...b...c...d...e..#",
                "#.XX.,,,,,,,,,,,,,.XX.#",
                "#.HHH,,,,,AAA,,,,,HHH.#",
                "#.HHH,,,,,AAA,,,,,HHH.#",
                "#..f.,,,,,,,,,,,,,.g..#",
                "#.XX.,,,,,,,,,,,,,.XX.#",
                "#.........T...........#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#.HHH.HHH.HHH.HHH.HHH.#",
                "#..h...i...j...k...l..#",
                "#######################",
            },
            new[] { // 5. Zona Industrial (contenedores)
                "#######################",
                "#.....X.........X.....#",
                "#.HHH.X.HHH.HHH.X.HHH.#",
                "#.HHH...HHH.HHH...HHH.#",
                "#..a.....b...c.....d..#",
                "#XXX.XXXX.XXXXX.XXXX.X#",
                "#.....................#",
                "#.HHH.HHH.XXX.HHH.HHH.#",
                "#.HHH.HHH.XXX.HHH.HHH.#",
                "#..e...f...T...g...h..#",
                "#.XXX.XXXX.X.XXXX.XXX.#",
                "#.HHH.HHH.....HHH.HHH.#",
                "#.HHH.HHH.XXX.HHH.HHH.#",
                "#..i...j.......k...l..#",
                "#######################",
            },
            new[] { // 6. Colonia en Crisis (basura bloqueando calles)
                "#######################",
                "#...X.........X.......#",
                "#.HHH.HHH.X.HHH.HHH.X.#",
                "#.HHH.HHH...HHH.HHH...#",
                "#..a...b..X..c...d..X.#",
                "#.X.HHH.XXX.HHH.XX.HHH#",
                "#...HHH.....HHH....HHH#",
                "#.X..e..X.T..f..X...g.#",
                "#.HHH.XX.HHH.XX.HHH.X.#",
                "#.HHH....HHH....HHH...#",
                "#..h..X...i..X...j..X.#",
                "#.X.HHH.X.X.HHH..HHH..#",
                "#...HHH.....HHH..HHH..#",
                "#....k...X...l....m...#",
                "#######################",
            },
            new[] { // 7. Parque Ecológico (lago)
                "#######################",
                "#,HHH,HHH,HHH,HHH,HHH,#",
                "#,HHH,HHH,HHH,HHH,HHH,#",
                "#,,a,,,b,,,l,,,c,,,d,,#",
                "#,,,,P,,,,,,,,,,,,P,,,#",
                "#,HHH,,,AAAAAAA,,,HHH,#",
                "#,HHH,P,AAAAAAA,P,HHH,#",
                "#,,e,,,,AAAAAAA,,,,f,,#",
                "#,HHH,PP,AAAAA,PP,HHH,#",
                "#,HHH,,,,,,,,,,,,,HHH,#",
                "#,,g,,,,,,,T,,,,,,,h,,#",
                "#,HHH,HHH,PPP,HHH,HHH,#",
                "#,HHH,HHH,PPP,HHH,HHH,#",
                "#,,i,,,j,,,,,,,k,,,m,,#",
                "#######################",
            },
        };

        static readonly string[] Nombres =
        {
            "Colonia Los Pinos", "Barrio Tecnológico", "Rancho La Composta", "Centro Histórico",
            "Zona Industrial", "Colonia en Crisis", "Parque Ecológico",
        };

        public static string NombreLugar(int nivel) => Nombres[nivel % Nombres.Length];

        class Tema
        {
            public TileBase[] calle, deco, obst;
            public TileBase sendero, muro, baseCasa;
            public System.Func<int, int, int, int, bool[,], Color> pintarA;   // (x, y, ancho, alto, máscara) en píxeles de la región
            public Sprite[] casas;            // null = casas originales de la escena
            public Color fondo;
            public int farolas = 10;
            public bool monumentosEnPlaza;
        }

        const int T = 16;
        static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        GameManager gm;
        Colonia colonia;
        Transform casasRaiz;
        readonly List<SpriteRenderer> casas = new List<SpriteRenderer>();
        readonly List<Sprite> spritesOriginales = new List<Sprite>();
        readonly Dictionary<int, BoteCasa> botesPorNumero = new Dictionary<int, BoteCasa>();
        readonly List<Transform> farolas = new List<Transform>();
        readonly List<Vector3> farolasOriginales = new List<Vector3>();
        readonly List<Transform> monumentos = new List<Transform>();
        readonly List<Transform> charcos = new List<Transform>();
        readonly Dictionary<int, Tema> temas = new Dictionary<int, Tema>();
        readonly List<Object> creados = new List<Object>();
        TileBase oCalle, oBarda, oArbol, oPasto, oBaseCasa;
        Color fondoOriginal;
        bool listo;

        // ================================================================== Preparación

        public void Preparar(GameManager manager)
        {
            if (listo) return;
            gm = manager;
            colonia = gm.colonia;
            fondoOriginal = gm.camara != null ? gm.camara.backgroundColor : Color.black;

            foreach (var b in gm.botes) botesPorNumero[b.numero] = b;
            casasRaiz = gm.botes.Length > 0 ? gm.botes[0].transform.parent.parent : GameObject.Find("Casas").transform;
            foreach (Transform h in casasRaiz)
            {
                if (h.GetComponent<BoteCasa>() != null) continue;
                var sr = h.GetComponent<SpriteRenderer>();
                if (sr == null) continue;
                casas.Add(sr);
                spritesOriginales.Add(sr.sprite);
            }

            var raizFarolas = GameObject.Find("Farolas");
            if (raizFarolas != null) foreach (Transform f in raizFarolas.transform) { farolas.Add(f); farolasOriginales.Add(f.position); }
            if (gm.grupoMonumentos != null) foreach (Transform m in gm.grupoMonumentos.transform) monumentos.Add(m);
            if (gm.grupoCharcos != null) foreach (Transform c in gm.grupoCharcos.transform) charcos.Add(c);

            // Tiles originales (se leen de la colonia tal como la dejó el generador)
            var m0 = Mapas[0];
            int F = m0.Length;
            for (int f = 0; f < F; f++)
                for (int c = 0; c < m0[f].Length; c++)
                {
                    var cel = new Vector3Int(c, F - 1 - f, 0);
                    char ch = m0[f][c];
                    if (ch == 'T' && oCalle == null) oCalle = colonia.suelo.GetTile(cel);
                    if (ch == '#' && oBarda == null) oBarda = colonia.obstaculos.GetTile(cel);
                    if (ch == 'H' && oBaseCasa == null) oBaseCasa = colonia.obstaculos.GetTile(cel);
                    if (ch == 'P' && (f + c) % 2 == 0 && oArbol == null) oArbol = colonia.obstaculos.GetTile(cel);
                    if (ch == 'P' && (f + c) % 2 == 1 && oPasto == null) oPasto = colonia.obstaculos.GetTile(cel);
                }
            listo = true;
        }

        void OnDestroy()
        {
            foreach (var o in creados) if (o != null) Destroy(o);
        }

        // ================================================================== Construcción

        public ResultadoColonia Construir(int nivel)
        {
            int n = nivel % Mapas.Length;
            var mapa = Mapas[n];
            var tema = ObtenerTema(n);
            var res = new ResultadoColonia { nombre = Nombres[n] };
            int F = mapa.Length, C = mapa[0].Length;
            Vector3Int Cel(int f, int c) => new Vector3Int(c, F - 1 - f, 0);
            Vector3 Mundo(int f, int c) => colonia.Centro(new Vector2Int(c, F - 1 - f));

            // --- Tiles
            colonia.suelo.ClearAllTiles();
            colonia.obstaculos.ClearAllTiles();
            var tilesA = TilesDeRegionA(mapa, tema);
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                {
                    char ch = mapa[f][c];
                    var cel = Cel(f, c);
                    if (ch != '#') colonia.suelo.SetTile(cel, ch == ',' ? tema.sendero : Elegir(tema.calle, f, c));
                    switch (ch)
                    {
                        case '#': colonia.obstaculos.SetTile(cel, tema.muro); break;
                        case 'H': colonia.obstaculos.SetTile(cel, tema.baseCasa); break;
                        case 'P': colonia.obstaculos.SetTile(cel, tema.deco[(f + c) % tema.deco.Length]); break;
                        case 'X': colonia.obstaculos.SetTile(cel, Elegir(tema.obst, f, c)); break;
                        case 'A': colonia.obstaculos.SetTile(cel, tilesA[f * C + c]); break;
                    }
                }
            colonia.Reconstruir();
            if (gm.camara != null) gm.camara.backgroundColor = tema.fondo;

            // --- Casas y botes
            foreach (var b in botesPorNumero.Values) b.transform.SetParent(casasRaiz, true);
            var visto = new bool[F, C];
            var celdasBote = new HashSet<Vector2Int>();
            int k = 0;
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                {
                    if (mapa[f][c] != 'H' || visto[f, c]) continue;
                    int c2 = c, f2 = f;
                    while (c2 + 1 < C && mapa[f][c2 + 1] == 'H') c2++;
                    while (f2 + 1 < F && mapa[f2 + 1][c] == 'H') f2++;
                    for (int y = f; y <= f2; y++) for (int x = c; x <= c2; x++) visto[y, x] = true;

                    var casa = Casa(k);
                    casa.gameObject.SetActive(true);
                    casa.transform.position = (Mundo(f, c) + Mundo(f2, c2)) / 2f;
                    casa.sprite = tema.casas == null ? spritesOriginales[k % spritesOriginales.Count] : tema.casas[k % tema.casas.Length];
                    k++;

                    int fp = f2 + 1, cp = (c + c2) / 2;
                    char letra = fp < F ? mapa[fp][cp] : '#';
                    if (letra >= 'a' && letra <= 'z' && botesPorNumero.TryGetValue(letra - 'a' + 1, out var bote))
                    {
                        bote.transform.SetParent(casa.transform, true);
                        bote.transform.position = Mundo(fp, cp);
                        celdasBote.Add(new Vector2Int(fp, cp));
                    }
                }
            for (int i = k; i < casas.Count; i++) casas[i].gameObject.SetActive(false);

            // --- Camión y distancias
            var camion = new Vector2Int(-1, -1);
            for (int f = 0; f < F; f++) for (int c = 0; c < C; c++) if (mapa[f][c] == 'T') camion = new Vector2Int(f, c);
            res.camion = Mundo(camion.x, camion.y) + new Vector3(0f, 0.05f, 0f);
            var dist = Distancias(mapa, camion, null);
            var rnd = new System.Random(4321 + n * 101);

            bool Libre(int f, int c) => Caminable(mapa[f][c]) && !celdasBote.Contains(new Vector2Int(f, c)) && mapa[f][c] != 'T';

            // --- Farolas: junto a casas o muros, repartidas
            var candFarolas = new List<Vector2Int>();
            for (int f = 1; f < F - 1; f++)
                for (int c = 1; c < C - 1; c++)
                {
                    if (!Libre(f, c) || dist[f, c] < 2) continue;
                    bool pegada = false;
                    foreach (var d in Dirs) if (!Caminable(mapa[f + d.x][c + d.y])) pegada = true;
                    if (pegada) candFarolas.Add(new Vector2Int(f, c));
                }
            var posFarolas = Repartir(candFarolas, Mathf.Min(tema.farolas, farolas.Count), rnd, false);
            for (int i = 0; i < farolas.Count; i++)
            {
                if (n == 0) { farolas[i].gameObject.SetActive(true); farolas[i].position = farolasOriginales[i]; continue; }
                bool usar = i < posFarolas.Count;
                farolas[i].gameObject.SetActive(usar);
                if (usar) farolas[i].position = Mundo(posFarolas[i].x, posFarolas[i].y);
            }

            // --- Monumentos (sin cerrar caminos) y charcos tóxicos (en parejas)
            var candMon = new List<Vector2Int>();
            for (int f = 1; f < F - 1; f++)
                for (int c = 1; c < C - 1; c++)
                    if (Libre(f, c) && dist[f, c] >= 3 && (!tema.monumentosEnPlaza || mapa[f][c] == ',')) candMon.Add(new Vector2Int(f, c));
            var bloqueados = new HashSet<Vector2Int>();
            foreach (var p in Repartir(candMon, candMon.Count, rnd, false))
            {
                if (bloqueados.Count >= monumentos.Count) break;
                bool vecino = false;
                foreach (var b in bloqueados) if (Mathf.Abs(b.x - p.x) + Mathf.Abs(b.y - p.y) < 3) vecino = true;
                if (vecino) continue;
                bloqueados.Add(p);
                if (!Conectado(mapa, camion, bloqueados)) bloqueados.Remove(p);
            }
            int im = 0;
            foreach (var p in bloqueados) monumentos[im++].position = Mundo(p.x, p.y);
            for (; im < monumentos.Count; im++) monumentos[im].position = new Vector3(-100f, -100f, 0f);

            var candCharco = new List<Vector2Int>();
            for (int f = 1; f < F - 1; f++)
                for (int c = 1; c < C - 2; c++)
                    if (Libre(f, c) && Libre(f, c + 1) && dist[f, c] >= 3 && !bloqueados.Contains(new Vector2Int(f, c)) &&
                        !bloqueados.Contains(new Vector2Int(f, c + 1))) candCharco.Add(new Vector2Int(f, c));
            var posCharcos = Repartir(candCharco, charcos.Count / 2, rnd, false);
            for (int i = 0; i < charcos.Count; i++)
            {
                if (i / 2 < posCharcos.Count)
                {
                    var p = posCharcos[i / 2];
                    charcos[i].position = Mundo(p.x, p.y + (i % 2));
                }
                else charcos[i].position = new Vector3(-100f, -100f, 0f);
            }

            // --- Apariciones de los animales: lejos del camión y repartidas
            var candAnimales = new List<Vector2Int>();
            for (int f = 1; f < F - 1; f++)
                for (int c = 1; c < C - 1; c++)
                    if (Caminable(mapa[f][c]) && dist[f, c] >= 6 && !bloqueados.Contains(new Vector2Int(f, c))) candAnimales.Add(new Vector2Int(f, c));
            foreach (var p in Repartir(candAnimales, 40, rnd, true)) res.apariciones.Add(Mundo(p.x, p.y));

            return res;
        }

        /// <summary>Deja la colonia original (la del nivel 1) para el menú.</summary>
        public Vector3 Restaurar()
        {
            if (!listo) return gm != null ? gm.camion.position : Vector3.zero;
            var r = Construir(0);
            if (gm.camara != null) gm.camara.backgroundColor = fondoOriginal;
            return r.camion;
        }

        SpriteRenderer Casa(int k)
        {
            while (casas.Count <= k)
            {
                var copia = Instantiate(casas[0].gameObject, casasRaiz);
                copia.name = "Casa extra " + casas.Count;
                foreach (var b in copia.GetComponentsInChildren<BoteCasa>(true)) Destroy(b.gameObject);
                var sr = copia.GetComponent<SpriteRenderer>();
                casas.Add(sr);
                spritesOriginales.Add(sr.sprite);
            }
            return casas[k];
        }

        static TileBase Elegir(TileBase[] t, int f, int c) => t[(int)(Ruido(f, c, 77) * t.Length) % t.Length];

        static bool Caminable(char ch) => ch == '.' || ch == ',' || ch == 'T' || (ch >= 'a' && ch <= 'z');

        static int[,] Distancias(string[] mapa, Vector2Int desde, HashSet<Vector2Int> bloqueados)
        {
            int F = mapa.Length, C = mapa[0].Length;
            var d = new int[F, C];
            for (int f = 0; f < F; f++) for (int c = 0; c < C; c++) d[f, c] = -1;
            var q = new Queue<Vector2Int>();
            d[desde.x, desde.y] = 0;
            q.Enqueue(desde);
            while (q.Count > 0)
            {
                var p = q.Dequeue();
                foreach (var dir in Dirs)
                {
                    int f = p.x + dir.x, c = p.y + dir.y;
                    if (f < 0 || c < 0 || f >= F || c >= C || d[f, c] >= 0 || !Caminable(mapa[f][c])) continue;
                    if (bloqueados != null && bloqueados.Contains(new Vector2Int(f, c))) continue;
                    d[f, c] = d[p.x, p.y] + 1;
                    q.Enqueue(new Vector2Int(f, c));
                }
            }
            return d;
        }

        static bool Conectado(string[] mapa, Vector2Int desde, HashSet<Vector2Int> bloqueados)
        {
            var d = Distancias(mapa, desde, bloqueados);
            for (int f = 0; f < mapa.Length; f++)
                for (int c = 0; c < mapa[f].Length; c++)
                    if (Caminable(mapa[f][c]) && !bloqueados.Contains(new Vector2Int(f, c)) && d[f, c] < 0) return false;
            return true;
        }

        /// <summary>Elige n celdas lo más separadas posible entre sí. Si repetir, reutiliza cuando se acaban.</summary>
        static List<Vector2Int> Repartir(List<Vector2Int> cand, int n, System.Random rnd, bool repetir)
        {
            var r = new List<Vector2Int>();
            if (cand.Count == 0 || n <= 0) return r;
            var dmin = new int[cand.Count];
            for (int i = 0; i < dmin.Length; i++) dmin[i] = int.MaxValue;
            int sig = rnd.Next(cand.Count);
            while (r.Count < n)
            {
                if (dmin[sig] == 0)
                {
                    if (!repetir) break;
                    r.Add(r[r.Count % cand.Count]);
                    continue;
                }
                var p = cand[sig];
                r.Add(p);
                int mejor = -1, mejorD = -1;
                for (int i = 0; i < cand.Count; i++)
                {
                    int d = Mathf.Abs(cand[i].x - p.x) + Mathf.Abs(cand[i].y - p.y);
                    if (d < dmin[i]) dmin[i] = d;
                    int puntaje = dmin[i] * 16 + rnd.Next(16);
                    if (dmin[i] > 0 && puntaje > mejorD) { mejorD = puntaje; mejor = i; }
                }
                if (mejor < 0) { if (!repetir) break; sig = 0; dmin[0] = 0; continue; }
                sig = mejor;
            }
            return r;
        }

        // ================================================================== Regiones A (lago, fuente, kiosco, pozo)

        Dictionary<int, TileBase> TilesDeRegionA(string[] mapa, Tema tema)
        {
            var r = new Dictionary<int, TileBase>();
            int F = mapa.Length, C = mapa[0].Length;
            var visto = new bool[F, C];
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                {
                    if (mapa[f][c] != 'A' || visto[f, c]) continue;
                    var celdas = new List<Vector2Int>();
                    var q = new Queue<Vector2Int>();
                    q.Enqueue(new Vector2Int(f, c));
                    visto[f, c] = true;
                    while (q.Count > 0)
                    {
                        var p = q.Dequeue();
                        celdas.Add(p);
                        foreach (var d in Dirs)
                        {
                            int ff = p.x + d.x, cc = p.y + d.y;
                            if (ff < 0 || cc < 0 || ff >= F || cc >= C || visto[ff, cc] || mapa[ff][cc] != 'A') continue;
                            visto[ff, cc] = true;
                            q.Enqueue(new Vector2Int(ff, cc));
                        }
                    }
                    int fMin = int.MaxValue, fMax = int.MinValue, cMin = int.MaxValue, cMax = int.MinValue;
                    foreach (var p in celdas) { fMin = Mathf.Min(fMin, p.x); fMax = Mathf.Max(fMax, p.x); cMin = Mathf.Min(cMin, p.y); cMax = Mathf.Max(cMax, p.y); }
                    int w = cMax - cMin + 1, h = fMax - fMin + 1;
                    var mascara = new bool[w, h];
                    foreach (var p in celdas) mascara[p.y - cMin, fMax - p.x] = true;
                    int W = w * T, H = h * T;
                    var tex = Lienzo(W, H, (x, y) => mascara[x / T, y / T] ? tema.pintarA(x, y, W, H, mascara) : Color.clear);
                    foreach (var p in celdas)
                    {
                        var s = Sprite.Create(tex, new Rect((p.y - cMin) * T, (fMax - p.x) * T, T, T), new Vector2(0.5f, 0.5f), T);
                        creados.Add(s);
                        r[p.x * C + p.y] = NuevoTile(s);
                    }
                }
            return r;
        }

        // ================================================================== Temas

        Tema ObtenerTema(int n)
        {
            if (temas.TryGetValue(n, out var t)) return t;
            switch (n)
            {
                case 0: t = TemaOriginal(); break;
                case 1: t = TemaCiudad(); break;
                case 2: t = TemaCampo(); break;
                case 3: t = TemaCentro(); break;
                case 4: t = TemaIndustrial(); break;
                case 5: t = TemaCrisis(); break;
                default: t = TemaParque(); break;
            }
            temas[n] = t;
            return t;
        }

        Tema TemaOriginal() => new Tema
        {
            calle = new[] { oCalle }, sendero = oCalle, muro = oBarda, baseCasa = oBaseCasa,
            deco = new[] { oArbol, oPasto }, obst = new[] { oBarda },
            pintarA = (x, y, w, h, m) => H("#3E7FC4"),
            casas = null, fondo = fondoOriginal, farolas = 10,
        };

        // ---------------- 2. Ciudad
        Tema TemaCiudad()
        {
            Color concreto = H("#6B717D"), junta = H("#565B66");
            var tema = new Tema
            {
                calle = new[]
                {
                    TileDe((x, y) => (x % 8 == 0 || y % 8 == 0) ? junta : Var(concreto, x, y, 1, 0.03f)),
                    TileDe((x, y) => (x % 8 == 0 || y % 8 == 0) ? junta : (Ruido(x, y, 2) > 0.97f ? H("#4D525C") : Var(concreto, x, y, 2, 0.03f))),
                },
                sendero = TileDe((x, y) => Var(((x / 4 + y / 4) % 2 == 0) ? H("#B9B2A3") : H("#A39C8E"), x, y, 3, 0.02f)),
                muro = TileDe((x, y) =>
                {
                    if (y == 7 || y == 8) return H("#35D0E0");
                    if (y >= 14) return H("#46506A");
                    if ((x == 2 || x == 13) && (y == 3 || y == 11)) return H("#8892A6");
                    return Var(H("#2B3140"), x, y, 4, 0.02f);
                }),
                baseCasa = TileDe((x, y) => H("#15171F")),
                obst = new[] { Jardinera(H("#8C929C"), H("#2F6B34"), H("#4C9A50"), Color.clear) },
                pintarA = (x, y, w, h, m) =>
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(w / 2f, h / 2f));
                    if (d > 7.5f) return Var(((x / 4 + y / 4) % 2 == 0) ? H("#B9B2A3") : H("#A39C8E"), x, y, 3, 0.02f);
                    if (d > 6f) return H("#C9CCD4");
                    if (d < 1.5f) return Color.white;
                    if (Mathf.Abs(d - 3.5f) < 0.5f) return H("#8FD0FF");
                    return H("#3F8FD8");
                },
                fondo = H("#0E1424"),
                farolas = 12,
            };
            tema.deco = tema.obst;
            tema.casas = Casas((lz, v, rnd) =>
            {
                Color[] muros = { H("#5A6B85"), H("#7A8796"), H("#3F7C85") };
                Color muro = muros[v % 3], marco = H("#14161F");
                lz.Caja(0, 0, 48, 32, muro);
                for (int x = 0; x < 48; x += 6) lz.Caja(x, 0, 1, 27, Oscurecer(muro, 0.06f));
                lz.Caja(0, 27, 48, 5, H("#2E3440"));
                lz.Caja(38, 29, 6, 3, H("#5A6070"));
                int[] xs = { 4, 13, 28, 37 };
                foreach (int vx in xs)
                {
                    lz.Caja(vx - 1, 17, 9, 8, marco);
                    lz.Caja(vx, 18, 7, 6, rnd.NextDouble() < 0.7 ? H("#8FE3FF") : H("#24324A"));
                    lz.Caja(vx + 3, 18, 1, 6, marco);
                }
                lz.Caja(3, 6, 9, 7, marco); lz.Caja(4, 7, 7, 5, H("#FFE08A"));
                lz.Caja(36, 6, 9, 7, marco); lz.Caja(37, 7, 7, 5, H("#8FE3FF"));
                lz.Caja(18, 0, 12, 13, marco);
                lz.Caja(19, 1, 10, 11, H("#5FA8C8"));
                lz.Caja(24, 1, 1, 11, marco);
                if (v % 3 == 1)
                    for (int x = 15; x < 33; x++) lz.Caja(x, 13, 1, 3, ((x / 2) % 2 == 0) ? H("#D94A3A") : Color.white);
                lz.Borde(marco);
            });
            return tema;
        }

        // ---------------- 3. Campo
        Tema TemaCampo()
        {
            Color tierra = H("#8B6B42"), pasto = H("#4E7A34");
            var senda = TileDe((x, y) => Ruido(x, y, 5) > 0.93f ? H("#A88A5E") : Var(tierra, x, y, 6, 0.05f));
            var tema = new Tema
            {
                calle = new[] { senda }, sendero = senda,
                muro = TileDe((x, y) =>
                {
                    if ((x == 2 || x == 3 || x == 12 || x == 13) && y >= 1 && y <= 14) return x % 2 == 0 ? H("#6B4A2E") : H("#55391F");
                    if (y == 5 || y == 10) return H("#8A6440");
                    return Var(pasto, x, y, 7, 0.05f);
                }),
                baseCasa = TileDe((x, y) => H("#2A1E14")),
                deco = new[]
                {
                    TileDe((x, y) =>
                    {
                        if (y % 4 == 2 && x % 3 != 0) return Ruido(x, y, 8) > 0.5f ? H("#4FA046") : H("#3C8A38");
                        return y % 4 == 0 ? H("#4A321C") : Var(H("#5C3F25"), x, y, 9, 0.04f);
                    }),
                    TileDe((x, y) =>
                    {
                        int k = x % 4;
                        if (k == 1 && y >= 6 && y <= 9) return H("#E2C84A");
                        if (k == 1 || k == 2) return y > 12 ? H("#C9B84A") : H("#6E9A3A");
                        return Var(H("#5C3F25"), x, y, 10, 0.04f);
                    }),
                },
                pintarA = (x, y, w, h, m) =>
                {
                    if (x < 2 || y < 2 || x >= w - 2 || y >= h - 2) return Var(H("#8C8478"), x, y, 11, 0.06f);
                    return (y % 5 == 2 && Ruido(x, y, 12) > 0.4f) ? H("#6FA8E0") : H("#3E7FC4");
                },
                fondo = H("#2A1E14"),
                farolas = 4,
            };
            tema.obst = tema.deco;
            tema.casas = Casas((lz, v, rnd) =>
            {
                Color[] muros = { H("#C98E5A"), H("#D9A86C"), H("#B9764A") };
                Color[] techos = { H("#A0412B"), H("#8E3A26"), H("#B34A2E") };
                Color muro = muros[v % 3], techo = techos[v % 3], borde = H("#2A1A10");
                for (int y = 0; y < 32; y++)
                    for (int x = 0; x < 48; x++)
                        lz.P(x, y, Ruido(x, y, 20 + v) > 0.9f ? Oscurecer(muro, 0.08f) : muro);
                for (int y = 22; y < 32; y++)
                    for (int x = 0; x < 48; x++)
                        lz.P(x, y, (y % 3 == 0 || (x + (y / 3) * 2) % 4 == 0) ? Oscurecer(techo, 0.12f) : techo);
                lz.Caja(20, 0, 8, 13, borde);
                lz.Caja(21, 1, 6, 11, H("#6B3E26"));
                lz.Caja(23, 1, 1, 11, H("#55301C"));
                lz.P(25, 6, H("#F2D04A"));
                foreach (int vx in new[] { 6, 35 })
                {
                    lz.Caja(vx - 1, 10, 8, 8, borde);
                    lz.Caja(vx, 11, 6, 6, H("#FFD27A"));
                    lz.Caja(vx - 3, 10, 2, 8, H("#5A3A22"));
                    lz.Caja(vx + 7, 10, 2, 8, H("#5A3A22"));
                }
                lz.Caja(14, 1, 3, 2, H("#B5452F")); lz.P(15, 3, H("#4FA046"));
                lz.Borde(borde);
            });
            return tema;
        }

        // ---------------- 4. Centro histórico
        Tema TemaCentro()
        {
            Color mezcla = H("#4E473F");
            System.Func<int, int, Color> plaza = (x, y) => Var((((x + y) >> 2) & 1) == 0 ? H("#C77D5A") : H("#E3D3B5"), x, y, 13, 0.02f);
            var tema = new Tema
            {
                calle = new[]
                {
                    TileDe((x, y) => (y % 4 == 0 || (x + ((y / 4) % 2) * 2) % 4 == 0) ? mezcla : Var(H("#6F665B"), x / 4 + (y / 4) * 7, 0, 14, 0.07f)),
                },
                sendero = TileDe((x, y) => plaza(x, y)),
                muro = TileDe((x, y) => (y % 4 == 0 || (x + ((y / 4) % 2) * 4) % 8 == 0) ? H("#5E574E") : Var(H("#8C8478"), x / 8 + y / 4 * 3, 0, 15, 0.06f)),
                baseCasa = TileDe((x, y) => H("#1A1A22")),
                obst = new[] { Jardinera(H("#8C8478"), H("#3C6B34"), H("#D9485A"), H("#F2D04A")) },
                pintarA = (x, y, w, h, m) =>
                {
                    float dx = x + 0.5f - w / 2f, dy = y + 0.5f - h / 2f;
                    float r = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy) * 1.45f, (Mathf.Abs(dx) + Mathf.Abs(dy) * 1.45f) * 0.72f);
                    if (r > 15f) return plaza(x, y);
                    if (r > 14f) return H("#2A1A14");
                    if (r < 2f) return H("#F2D04A");
                    int sector = (int)((Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + 1f) * 8f) % 8;
                    Color c = sector % 2 == 0 ? H("#B23A2E") : H("#E8E2D0");
                    return r > 12f ? Oscurecer(c, 0.15f) : c;
                },
                fondo = H("#1C1713"),
                farolas = 10,
                monumentosEnPlaza = true,
            };
            tema.deco = tema.obst;
            tema.casas = Casas((lz, v, rnd) =>
            {
                Color[] muros = { H("#E8C15A"), H("#5B8FC9"), H("#D9738C") };
                Color muro = muros[v % 3], piedra = H("#E8DFC8"), borde = H("#2A1A14");
                lz.Caja(0, 0, 48, 32, muro);
                lz.Caja(0, 26, 48, 6, H("#A9563A"));
                lz.Caja(0, 25, 48, 1, piedra);
                for (int x = 0; x < 48; x += 4) lz.P(x, 31, Oscurecer(H("#A9563A"), 0.2f));
                lz.Caja(18, 0, 12, 15, piedra);
                lz.Caja(20, 0, 8, 11, H("#4A2C1A"));
                for (int x = 20; x < 28; x++)
                    for (int y = 11; y < 15; y++)
                        if (Vector2.Distance(new Vector2(x + 0.5f, y), new Vector2(24f, 11f)) < 4f) lz.P(x, y, H("#4A2C1A"));
                lz.Caja(24, 0, 1, 11, H("#3A2214"));
                foreach (int vx in new[] { 6, 35 })
                {
                    lz.Caja(vx - 1, 11, 8, 11, piedra);
                    lz.Caja(vx, 12, 6, 9, rnd.NextDouble() < 0.6 ? H("#FFD86B") : H("#34415E"));
                    lz.Caja(vx - 3, 12, 2, 9, H("#2F6B4A"));
                    lz.Caja(vx + 7, 12, 2, 9, H("#2F6B4A"));
                    lz.Caja(vx - 2, 10, 10, 1, H("#2A2A2A"));
                    for (int x = vx - 2; x < vx + 8; x += 2) lz.Caja(x, 10, 1, 3, H("#2A2A2A"));
                }
                lz.Borde(borde);
            });
            return tema;
        }

        // ---------------- 5. Zona industrial
        Tema TemaIndustrial()
        {
            Color concreto = H("#707379");
            var tema = new Tema
            {
                calle = new[]
                {
                    TileDe((x, y) => Var(concreto, x, y, 16, 0.04f)),
                    TileDe((x, y) => (x == y + 3 && x < 11) || (x == y + 4 && x < 6) ? H("#4E5156") : Var(concreto, x, y, 17, 0.04f)),
                    TileDe((x, y) => Vector2.Distance(new Vector2(x, y), new Vector2(10f, 5f)) < 3f ? H("#3E4044") : Var(concreto, x, y, 18, 0.04f)),
                },
                muro = TileDe((x, y) =>
                {
                    if (x == 0 || x == 15) return H("#9AA0A8");
                    if ((x + y) % 4 == 0 || ((x - y) % 4 + 4) % 4 == 0) return H("#8A9099");
                    return H("#2C2F33");
                }),
                baseCasa = TileDe((x, y) => H("#15171A")),
                obst = new[] { Contenedor(H("#B5452F")), Contenedor(H("#2F6FB5")), Contenedor(H("#D98A2B")), Contenedor(H("#3C8A50")) },
                pintarA = (x, y, w, h, m) => H("#3E4044"),
                fondo = H("#1E1B18"),
                farolas = 8,
            };
            tema.sendero = tema.calle[0];
            tema.deco = tema.obst;
            tema.casas = Casas((lz, v, rnd) =>
            {
                Color[] muros = { H("#8E959E"), H("#9A8A6E"), H("#6F7F8C") };
                Color muro = muros[v % 3], borde = H("#1A1C20");
                for (int y = 0; y < 32; y++) for (int x = 0; x < 48; x++) lz.P(x, y, x % 3 == 0 ? Oscurecer(muro, 0.1f) : muro);
                lz.Caja(0, 26, 48, 6, H("#3A3F45"));
                for (int x = 4; x < 48; x += 11) lz.Caja(x, 28, 4, 3, H("#5A6068"));
                lz.Caja(13, 0, 22, 17, borde);
                for (int y = 1; y < 15; y++) lz.Caja(14, y, 20, 1, y % 2 == 0 ? H("#B8BCC2") : H("#9EA3AA"));
                for (int x = 13; x < 35; x++) lz.Caja(x, 15, 1, 2, ((x / 2) % 2 == 0) ? H("#F2C230") : H("#1A1A1A"));
                foreach (int vx in new[] { 3, 38 })
                {
                    lz.Caja(vx - 1, 18, 9, 5, borde);
                    lz.Caja(vx, 19, 7, 3, rnd.NextDouble() < 0.6 ? H("#FFD86B") : H("#34415E"));
                }
                lz.Borde(borde);
            });
            return tema;
        }

        // ---------------- 6. Colonia en crisis
        Tema TemaCrisis()
        {
            Color asfalto = H("#3B3631"), toxico = H("#5E7A26");
            var tema = new Tema
            {
                calle = new[]
                {
                    TileDe((x, y) => Var(asfalto, x, y, 21, 0.05f)),
                    TileDe((x, y) => (x == 3 + y / 2 && y < 12) || (x == 9 - y / 3 && y > 6) ? H("#1F1C19") : Var(asfalto, x, y, 22, 0.05f)),
                    TileDe((x, y) => Vector2.Distance(new Vector2(x, y), new Vector2(7f, 8f)) < 4.5f + Ruido(x, y, 23) ? toxico : Var(asfalto, x, y, 24, 0.05f)),
                },
                muro = TileDe((x, y) =>
                {
                    bool mezcla = (y % 4 == 0) || ((x + ((y / 4) % 2) * 4) % 8 == 0);
                    if (mezcla) return H("#2E2420");
                    int ladrillo = (x + ((y / 4) % 2) * 4) / 8 + (y / 4) * 3;
                    if (Ruido(ladrillo, 0, 25) > 0.8f) return H("#151010");
                    return Var(H("#5A3A30"), ladrillo, 0, 26, 0.06f);
                }),
                baseCasa = TileDe((x, y) => H("#140E0C")),
                obst = new[] { Basura(0), Basura(1) },
                pintarA = (x, y, w, h, m) => toxico,
                fondo = H("#1A0F0D"),
                farolas = 5,
            };
            tema.sendero = tema.calle[0];
            tema.deco = tema.obst;
            tema.casas = Casas((lz, v, rnd) =>
            {
                Color[] muros = { H("#8A8170"), H("#6F7A6A"), H("#7D6458") };
                Color muro = muros[v % 3], borde = H("#140E0C");
                for (int y = 0; y < 32; y++)
                    for (int x = 0; x < 48; x++)
                        lz.P(x, y, Ruido(x / 3, y / 3, 30 + v) > 0.75f ? Oscurecer(muro, 0.15f) : muro);
                for (int y = 23; y < 32; y++)
                    for (int x = 0; x < 48; x++)
                        lz.P(x, y, Ruido(x, y, 31 + v) > 0.93f ? H("#0E0A08") : ((x + y) % 5 == 0 ? H("#3A2C25") : H("#4A3A32")));
                for (int i = 0; i < 9; i++) lz.P(30 + i, 20 - i, borde);
                lz.Caja(19, 0, 10, 13, borde);
                lz.Caja(20, 1, 8, 11, H("#3A2A1E"));
                lz.Caja(23, 1, 2, 11, H("#1A120C"));
                foreach (int vx in new[] { 4, 36 })
                {
                    lz.Caja(vx - 1, 9, 9, 9, borde);
                    lz.Caja(vx, 10, 7, 7, H("#1E2430"));
                    if ((vx + v) % 2 == 0)
                        for (int i = 0; i < 7; i++) { lz.P(vx + i, 10 + i, H("#8A6440")); lz.P(vx + i, 11 + i, H("#8A6440")); lz.P(vx + 6 - i, 10 + i, H("#7A5636")); }
                    else
                        for (int i = 0; i < 5; i++) lz.P(vx + 1 + i, 12 + (i % 2) * 2, H("#C9D2DC"));
                }
                lz.Borde(borde);
            });
            return tema;
        }

        // ---------------- 7. Parque ecológico
        Tema TemaParque()
        {
            Color grava = H("#CDBB8E"), pasto = H("#4E9A3E");
            var senda = TileDe((x, y) => Ruido(x, y, 40) > 0.9f ? H("#B5A273") : Var(grava, x, y, 41, 0.04f));
            var tema = new Tema
            {
                calle = new[] { senda }, sendero = senda,
                muro = TileDe((x, y) =>
                {
                    float r = Ruido(x, y, 42);
                    if (y >= 13) return r > 0.5f ? H("#4C9A50") : H("#3F8A45");
                    return r > 0.75f ? H("#3F8A45") : (r < 0.15f ? H("#1F4D25") : H("#2E6B34"));
                }),
                baseCasa = TileDe((x, y) => H("#10200F")),
                deco = new[]
                {
                    TileDe((x, y) =>
                    {
                        float dx = x - 7.5f, dy = y - 7.5f;
                        if (dx * dx + dy * dy < 42f) return ((dx + 2) * (dx + 2) + (dy - 2) * (dy - 2) < 10f) ? H("#3F9A4F") : H("#22602E");
                        return Var(pasto, x, y, 43, 0.06f);
                    }),
                    TileDe((x, y) =>
                    {
                        float r = Ruido(x, y, 44);
                        if (r > 0.86f) return H("#E84A5F");
                        if (r > 0.74f) return H("#F2D04A");
                        if (r > 0.66f) return H("#9B6BD9");
                        return Var(pasto, x, y, 45, 0.06f);
                    }),
                },
                pintarA = (x, y, w, h, m) =>
                {
                    int cx = x / T, cy = y / T, lx = x % T, ly = y % T;
                    bool Hay(int a, int b) => a >= 0 && b >= 0 && a < m.GetLength(0) && b < m.GetLength(1) && m[a, b];
                    float borde = 99f;
                    if (!Hay(cx - 1, cy)) borde = Mathf.Min(borde, lx);
                    if (!Hay(cx + 1, cy)) borde = Mathf.Min(borde, T - 1 - lx);
                    if (!Hay(cx, cy - 1)) borde = Mathf.Min(borde, ly);
                    if (!Hay(cx, cy + 1)) borde = Mathf.Min(borde, T - 1 - ly);
                    if (borde < 2f) return Var(H("#D9C9A0"), x, y, 46, 0.04f);
                    if (borde < 4f) return H("#5A9AD8");
                    if (y % 6 == 2 && Ruido(x / 3, y, 47) > 0.55f) return H("#7FB6E8");
                    return H("#3E7FC4");
                },
                fondo = H("#10200F"),
                farolas = 8,
            };
            tema.obst = tema.deco;
            tema.casas = Casas((lz, v, rnd) =>
            {
                Color[] muros = { H("#8A5A32"), H("#9C6B3E"), H("#7A4E2B") };
                Color[] techos = { H("#3F7A3A"), H("#5A8F3A"), H("#2F6B4A") };
                Color muro = muros[v % 3], techo = techos[v % 3], borde = H("#2A1A10");
                for (int y = 0; y < 32; y++) for (int x = 0; x < 48; x++) lz.P(x, y, y % 3 == 0 ? Oscurecer(muro, 0.15f) : muro);
                for (int y = 22; y < 32; y++)
                    for (int x = 0; x < 48; x++)
                        lz.P(x, y, ((x + (y % 2) * 3) % 6 == 0) ? Oscurecer(techo, 0.12f) : techo);
                if (v % 3 == 1)
                {
                    lz.Caja(28, 24, 14, 6, H("#2A4C8A"));
                    for (int x = 28; x < 42; x += 3) lz.Caja(x, 24, 1, 6, H("#7FA8E0"));
                    lz.Caja(28, 27, 14, 1, H("#7FA8E0"));
                }
                lz.Caja(20, 0, 8, 13, borde);
                lz.Caja(21, 1, 6, 11, H("#5A3A22"));
                lz.Caja(22, 7, 4, 3, H("#FFD86B"));
                foreach (int vx in new[] { 6, 35 })
                {
                    lz.Caja(vx - 1, 11, 8, 8, borde);
                    lz.Caja(vx, 12, 6, 6, H("#FFD86B"));
                    lz.Caja(vx + 2, 12, 1, 6, borde);
                    lz.Caja(vx, 14, 6, 1, borde);
                    for (int x = vx - 1; x < vx + 7; x++) lz.Caja(x, 9, 1, 2, x % 2 == 0 ? H("#E84A5F") : H("#F2D04A"));
                }
                lz.Borde(borde);
            });
            return tema;
        }

        // ---------------- Piezas compartidas

        Tile Jardinera(Color borde, Color hoja, Color flor1, Color flor2) => TileDe((x, y) =>
        {
            if (x < 2 || y < 2 || x > 13 || y > 13) return Var(borde, x, y, 50, 0.05f);
            float r = Ruido(x, y, 51);
            if (flor1.a > 0f && r > 0.85f) return flor1;
            if (flor2.a > 0f && r > 0.75f) return flor2;
            return r > 0.45f ? hoja : Oscurecer(hoja, 0.12f);
        });

        Tile Contenedor(Color c) => TileDe((x, y) =>
        {
            if (x == 0 || y == 0 || x == 15 || y == 15) return H("#1A1C20");
            if (y == 14) return Aclarar(c, 0.12f);
            return x % 2 == 0 ? Oscurecer(c, 0.1f) : c;
        });

        Tile Basura(int v) => TileDe((x, y) =>
        {
            var bolsas = v == 0
                ? new[] { new Vector3(5f, 6f, 4.2f), new Vector3(11f, 5f, 4f), new Vector3(8f, 10.5f, 4f) }
                : new[] { new Vector3(4.5f, 9f, 3.8f), new Vector3(10.5f, 9.5f, 4.2f), new Vector3(7.5f, 4.5f, 4f) };
            Color[] colores = { H("#1E1E1E"), H("#2F5A2A"), H("#2A2A30") };
            for (int i = bolsas.Length - 1; i >= 0; i--)
            {
                var b = bolsas[i];
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), b);
                if (d < b.z)
                    return (x + 0.5f - b.x < -1f && y + 0.5f - b.y > 1f) ? Aclarar(colores[i], 0.15f) : colores[i];
            }
            if (v == 1 && x >= 12 && x <= 13 && y >= 1 && y <= 3) return H("#C0392B");
            if (v == 0 && x >= 1 && x <= 2 && y >= 12 && y <= 13) return H("#D9D9D9");
            return Var(H("#3B3631"), x, y, 52, 0.05f);
        });

        // ================================================================== Pixel art en tiempo de ejecución

        class Lz
        {
            public readonly int w, h;
            public readonly Color[] px;
            public Lz(int w, int h) { this.w = w; this.h = h; px = new Color[w * h]; }
            public void P(int x, int y, Color c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
            public void Caja(int x0, int y0, int rw, int rh, Color c) { for (int y = y0; y < y0 + rh; y++) for (int x = x0; x < x0 + rw; x++) P(x, y, c); }
            public void Borde(Color c) { for (int x = 0; x < w; x++) { P(x, 0, c); P(x, h - 1, c); } for (int y = 0; y < h; y++) { P(0, y, c); P(w - 1, y, c); } }
        }

        Sprite[] Casas(System.Action<Lz, int, System.Random> pintar)
        {
            var r = new Sprite[3];
            for (int v = 0; v < 3; v++)
            {
                var lz = new Lz(48, 32);
                pintar(lz, v, new System.Random(17 + v));
                var tex = NuevaTextura(48, 32);
                tex.SetPixels(lz.px);
                tex.Apply();
                r[v] = Sprite.Create(tex, new Rect(0, 0, 48, 32), new Vector2(0.5f, 0.5f), T);
                creados.Add(r[v]);
            }
            return r;
        }

        Tile TileDe(System.Func<int, int, Color> f)
        {
            var tex = Lienzo(T, T, f);
            var s = Sprite.Create(tex, new Rect(0, 0, T, T), new Vector2(0.5f, 0.5f), T);
            creados.Add(s);
            return NuevoTile(s);
        }

        Tile NuevoTile(Sprite s)
        {
            var t = ScriptableObject.CreateInstance<Tile>();
            t.sprite = s;
            t.colliderType = Tile.ColliderType.None;
            creados.Add(t);
            return t;
        }

        Texture2D NuevaTextura(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            creados.Add(t);
            return t;
        }

        Texture2D Lienzo(int w, int h, System.Func<int, int, Color> f)
        {
            var t = NuevaTextura(w, h);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = f(x, y);
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static float Ruido(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + s * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        static Color Var(Color c, int x, int y, int s, float n)
        {
            float d = (Ruido(x, y, s) * 2f - 1f) * n;
            return new Color(Mathf.Clamp01(c.r + d), Mathf.Clamp01(c.g + d), Mathf.Clamp01(c.b + d), c.a);
        }

        static Color Oscurecer(Color c, float n) => new Color(Mathf.Clamp01(c.r - n), Mathf.Clamp01(c.g - n), Mathf.Clamp01(c.b - n), c.a);
        static Color Aclarar(Color c, float n) => new Color(Mathf.Clamp01(c.r + n), Mathf.Clamp01(c.g + n), Mathf.Clamp01(c.b + n), c.a);
        static Color H(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
    }
}
