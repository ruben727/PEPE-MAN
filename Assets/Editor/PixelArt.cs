using System.Collections.Generic;
using UnityEngine;

namespace PepeMan.Herramientas
{
    /// <summary>
    /// Dibujos provisionales en pixel art. El generador los guarda como PNG en Assets/Sprites;
    /// después el artista puede reemplazar esos PNG por los definitivos.
    /// </summary>
    public static class PixelArt
    {
        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString(h, out var c);
            return c;
        }

        static Dictionary<char, Color> Pal(params string[] entradas)
        {
            var d = new Dictionary<char, Color>();
            foreach (var e in entradas) d[e[0]] = Hex(e.Substring(2));
            return d;
        }

        public static Texture2D Desde(string[] filas, Dictionary<char, Color> pal)
        {
            int h = filas.Length, w = 0;
            foreach (var r in filas) w = Mathf.Max(w, r.Length);
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                string r = filas[h - 1 - y];
                for (int x = 0; x < w; x++)
                {
                    char c = x < r.Length ? r[x] : '.';
                    px[y * w + x] = pal.TryGetValue(c, out var col) ? col : Color.clear;
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static Texture2D Desde(string[] filas, params string[] pal) => Desde(filas, Pal(pal));

        // ---------------- Personajes ----------------

        public static Texture2D Pepe() => Desde(new[]
        {
            "....hhhh....",
            "...hhhhhh...",
            "...hsssks...",
            "...sssssss..",
            "....ssss....",
            ".gGoooooo...",
            ".gGoyyyyo...",
            ".gGoooooos..",
            ".gGoooooo...",
            "...bb..bb...",
            "..kkk..kkk..",
        }, "h=#3B2416", "s=#C98A5A", "k=#111111", "o=#FF7A1A", "y=#F2E94E", "g=#2E8B57", "G=#1F5E3B", "b=#2B2B3A");

        static readonly string[] FilasPerro =
        {
            ".........WW.",
            "........WWWW",
            "g.......WkWk",
            "gWWWWWWWWWW.",
            ".WWWWWWWWg..",
            ".WgWWWWgW...",
            ".W.W..W.W...",
            ".k.k..k.k...",
        };

        public static Texture2D Bobtail() => Desde(FilasPerro, "W=#E6E6E6", "g=#9A9AA8", "k=#111111");
        public static Texture2D Rottweiler() => Desde(FilasPerro, "W=#26262B", "g=#9B6A35", "k=#D9A54A");

        static readonly string[] FilasGato =
        {
            ".......C.C",
            ".......CCC",
            "c......CeC",
            ".c.....CCC",
            "..CCCCCCC.",
            "..CcCCcCC.",
            "..C.C.C.C.",
        };

        public static Texture2D GatoCafe() => Desde(FilasGato, "C=#C8964F", "c=#8A5A2C", "e=#2A2A2A");
        public static Texture2D GatoNegro() => Desde(FilasGato, "C=#2A2A2E", "c=#55555E", "e=#B8E04A");

        // ---------------- Objetos ----------------

        public static Texture2D Camion() => Desde(new[]
        {
            ".GGGGGGGGGG.....",
            ".GPPPGGGGGG.gg..",
            ".GPGGPGGGGG.gww.",
            ".GPPPGGGGGG.gwwg",
            ".GPGGGGGGGGGgggg",
            ".GPGGGGGGGGGgggy",
            ".GGGGGGGGGGGgggg",
            "..kk.....kk.kk..",
            "..kk.....kk.kk..",
        }, "G=#2E9A55", "g=#1F6B3B", "P=#FFFFFF", "w=#9FD8FF", "k=#151515", "y=#FFE27A");

        public static Texture2D Bote() => Desde(new[]
        {
            ".llllll.",
            "llllllll",
            ".MmmmmM.",
            ".MmMmmM.",
            ".MmMmmM.",
            ".MmMmmM.",
            ".MmmmmM.",
            "..MMMM..",
        }, "l=#B8BEC8", "m=#8E96A3", "M=#5D6573");

        public static Texture2D Farola() => Desde(new[]
        {
            ".y.", "yyy", ".g.", ".g.", ".g.", ".g.", ".g.", "ggg",
        }, "y=#FFE7A0", "g=#55606E");

        public static Texture2D Mandarina() => Desde(new[]
        {
            "....ll..",
            "...ll...",
            ".oooooo.",
            "oooooooo",
            "oooooooo",
            "ooooooOo",
            ".oooOOo.",
            "..oooo..",
        }, "o=#F28C1E", "O=#C9661A", "l=#3FA34D");

        public static Texture2D Hueso() => Desde(new[]
        {
            "ww....ww",
            "wwwwwwww",
            ".wWwwWw.",
            "wwwwwwww",
            "ww....ww",
        }, "w=#F4F0E4", "W=#CFC8B4");

        public static Texture2D Pescado() => Desde(new[]
        {
            "..bbbb..b",
            ".bbbbbbbb",
            "bebbbbbb.",
            ".bbbbbbbb",
            "..bbbb..b",
        }, "b=#7FA7C9", "e=#1A1A1A");

        public static Texture2D Calcetin() => Desde(new[]
        {
            ".ssss..",
            ".rrrr..",
            ".ssss..",
            ".sdss..",
            ".ssss..",
            ".ssds..",
            ".sssss.",
            ".ssssss",
            "..dsss.",
        }, "s=#D8D2B8", "d=#8A6A3A", "r=#D9483B");

        public static Texture2D Zzz() => Desde(new[]
        {
            "zzzzz", "...z.", "..z..", ".z...", "zzzzz",
        }, "z=#BFD4FF");

        public static Texture2D Corazon() => Desde(new[]
        {
            ".rr.rr.",
            "rrrrrrr",
            "rrrrrrr",
            ".rrrrr.",
            "..rrr..",
            "...r...",
        }, "r=#E8404A");

        public static Texture2D Brillo()
        {
            const int n = 32;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    px[y * n + x] = new Color(1f, 1f, 1f, a * a);
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        public static Texture2D Anillo()
        {
            const int n = 64;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Exp(-Mathf.Pow((d - 0.85f) / 0.07f, 2f));
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // ---------------- Iconos de residuos ----------------

        static readonly Dictionary<string, string[]> Formas = new Dictionary<string, string[]>
        {
            ["bottle"] = new[] { "....bb....", "....aa....", "...aaaa...", "..aaaaaa..", "..abbbba..", "..abbbba..", "..aaaaaa..", "..aaaaaa..", "..aaaaaa..", "...aaaa..." },
            ["can"] = new[] { "..kkkkkk..", ".aaaaaaaa.", ".aaaaaaaa.", ".abbbbbba.", ".abbbbbba.", ".abbbbbba.", ".aaaaaaaa.", ".aaaaaaaa.", ".kkkkkkkk." },
            ["sheet"] = new[] { ".aaaaaaa..", ".abbbbaaa.", ".aaaaaaaa.", ".abbbbbba.", ".aaaaaaaa.", ".abbbbbba.", ".aaaaaaaa.", ".abbbbbba.", ".aaaaaaaa." },
            ["box"] = new[] { "..........", ".bbbbbbbb.", ".aaaabaaa.", ".aaaabaaa.", ".aaaaaaaa.", ".aaabbaaa.", ".aaaaaaaa.", ".aaaaaaaa.", ".kkkkkkkk." },
            ["blob"] = new[] { "..........", "...aaaa...", "..aabaaa..", ".aaaaaaba.", ".abaaaaaa.", ".aaaabaaa.", "..aaaaaa..", "...aaaa..." },
            ["battery"] = new[] { "....kk....", "..aaaaaa..", "..abbbba..", "..aaaaaa..", "..aaaaaa..", "..aaaaaa..", "..bbbbbb..", "..bbbbbb..", "..bbbbbb.." },
            ["phone"] = new[] { "..kkkkkk..", "..kbbbbk..", "..kbaabk..", "..kbbbbk..", "..kbbbbk..", "..kbbbbk..", "..kkkkkk..", "..kkaakk..", "..kkkkkk.." },
            ["bulb"] = new[] { "...aaaa...", "..aaaaaa..", "..aaaaaa..", "..aaaaaa..", "...aaaa...", "....bb....", "...bbbb...", "....bb...." },
            ["peel"] = new[] { "....kk....", "....aa....", "...aaaa...", "..aabbaa..", ".aa....aa.", ".a......a." },
            ["apple"] = new[] { "....k.....", "....kb....", "...aaaa...", "..aaaaaa..", "...aaaa...", "....aa....", "...aaaa...", "..aaaaaa..", "...aaaa..." },
            ["egg"] = new[] { "..........", "...aaaa...", "..aaaaaa..", ".aaaaaaaa.", ".abababa..", "..........", "..abababa.", "..aaaaaaa.", "...aaaaa.." },
            ["leaf"] = new[] { ".......a..", ".....aaa..", "...aaaaa..", "..aaabaa..", ".aaabaa...", ".aabaa....", ".baa......", "b........." },
            ["stick"] = new[] { ".......aa.", "......aaa.", ".....bb...", "....bb....", "...bb.....", "..bb......", ".bb.......", "bb........" },
        };

        public static Texture2D Residuo(string forma, string a, string b)
        {
            var pal = new Dictionary<char, Color> { { 'a', Hex(a) }, { 'b', Hex(b) }, { 'k', Hex("#2A2A2A") } };
            return Desde(Formas.TryGetValue(forma, out var f) ? f : Formas["blob"], pal);
        }

        // ---------------- Tiles del mapa (16x16) ----------------

        const int T = 16;

        static Color Sombra(Color c, float n) => new Color(c.r + n, c.g + n, c.b + n, 1f);

        static Texture2D Lienzo(int w, int h, System.Func<int, int, Color> pintar)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = pintar(x, y);
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        public static Texture2D Calle()
        {
            var rng = new System.Random(3);
            var c = Hex("#262B3D");
            return Lienzo(T, T, (x, y) => Sombra(c, (float)rng.NextDouble() * 0.04f - 0.02f));
        }

        public static Texture2D Barda()
        {
            var rng = new System.Random(5);
            Color ladrillo = Hex("#7A4B3A"), mezcla = Hex("#4A3A33");
            return Lienzo(T, T, (x, y) =>
            {
                bool m = (y % 4 == 0) || ((x + ((y / 4) % 2) * 4) % 8 == 0);
                return Sombra(m ? mezcla : ladrillo, (float)rng.NextDouble() * 0.04f - 0.02f);
            });
        }

        public static Texture2D Pasto()
        {
            var rng = new System.Random(9);
            Color pasto = Hex("#2E5E35"), flor = Hex("#E8C84A");
            return Lienzo(T, T, (x, y) =>
            {
                if (rng.NextDouble() < 0.015) return flor;
                return Sombra(pasto, (float)rng.NextDouble() * 0.08f - 0.04f);
            });
        }

        public static Texture2D Arbol()
        {
            var rng = new System.Random(11);
            Color pasto = Hex("#2E5E35"), copa = Hex("#1E4426"), luz = Hex("#2F7A3F");
            return Lienzo(T, T, (x, y) =>
            {
                float dx = x - 7.5f, dy = y - 7.5f;
                if (dx * dx + dy * dy < 42f)
                    return ((dx + 2) * (dx + 2) + (dy - 2) * (dy - 2) < 10f) ? luz : copa;
                return Sombra(pasto, (float)rng.NextDouble() * 0.08f - 0.04f);
            });
        }

        public static Texture2D BaseCasa() => Lienzo(T, T, (x, y) => Hex("#1A1A22"));


        // ---------------- Zonas especiales y vecino ----------------

        public static Texture2D Monumento()
        {
            Color plaza = Hex("#7D7468"), plaza2 = Hex("#6A6257"), cuerda = Hex("#D9483B"), poste = Hex("#E8E2D0");
            var t = Lienzo(T, T, (x, y) =>
            {
                if (x == 0 || y == 0 || x == T - 1 || y == T - 1) return ((x + y) % 2 == 0) ? cuerda : poste;
                return ((x / 4 + y / 4) % 2 == 0) ? plaza : plaza2;
            });
            string[] estatua =
            {
                "....kk....",
                "...kbbk...",
                "....bb....",
                "...bbbb...",
                "..b.bb.b..",
                "....bb....",
                "...b..b...",
                "..gggggg..",
                "..gGGGGg..",
                ".gggggggg.",
            };
            var pal = Pal("k=#5A3A1A", "b=#B07A3A", "g=#C9C2B2", "G=#9E978A");
            for (int fila = 0; fila < estatua.Length; fila++)
                for (int x = 0; x < estatua[fila].Length; x++)
                    if (pal.TryGetValue(estatua[fila][x], out var c))
                        t.SetPixel(3 + x, 2 + (estatua.Length - 1 - fila), c);
            t.Apply();
            return t;
        }

        public static Texture2D Charco()
        {
            var rng = new System.Random(23);
            Color toxico = Hex("#7DDC3A"), borde = Hex("#3F8A1E"), burbuja = Hex("#D8FF8A");
            return Lienzo(T, T, (x, y) =>
            {
                float dx = (x - 7.5f) / 7f, dy = (y - 7.5f) / 5.5f;
                float d = dx * dx + dy * dy + (float)rng.NextDouble() * 0.12f;
                if (d > 1f) return Color.clear;
                if (d > 0.78f) return borde;
                if (rng.NextDouble() < 0.06) return burbuja;
                return toxico;
            });
        }

        public static Texture2D Vecino() => Desde(new[]
        {
            "...hhhh...",
            "..hhhhhh..",
            "..skssks..",
            "..ssssss..",
            "...ssss...",
            "..cccccc..",
            ".scccccsoo",
            ".scccccsoo",
            "..pppppp..",
            "..pp..pp..",
            "..pp..pp..",
            ".kkk..kkk.",
        }, "h=#2B1A10", "s=#D9A070", "k=#111111", "c=#3F7FD6", "p=#4A4A5A", "o=#F28C1E");


        // ---------------- Menú: estrellas, candado y bote para el minijuego ----------------

        static readonly string[] FilasEstrella =
        {
            ".....y.....",
            "....yyy....",
            "....yyy....",
            "yyyyyyyyyyy",
            ".yyyyyyyyy.",
            "..yyyyyyy..",
            "...yyyyy...",
            "..yyy.yyy..",
            "..yy...yy..",
            ".yy.....yy.",
            ".y.......y.",
        };

        public static Texture2D EstrellaLlena() => Desde(FilasEstrella, "y=#FFD23F");

        public static Texture2D EstrellaVacia()
        {
            // Solo el contorno de la estrella
            int h = FilasEstrella.Length, w = FilasEstrella[0].Length;
            bool Dentro(int x, int f) => x >= 0 && f >= 0 && x < w && f < h && FilasEstrella[f][x] == 'y';
            var filas = new string[h];
            for (int f = 0; f < h; f++)
            {
                var sb = new System.Text.StringBuilder();
                for (int x = 0; x < w; x++)
                {
                    bool borde = Dentro(x, f) && (!Dentro(x - 1, f) || !Dentro(x + 1, f) || !Dentro(x, f - 1) || !Dentro(x, f + 1));
                    sb.Append(borde ? 'y' : '.');
                }
                filas[f] = sb.ToString();
            }
            return Desde(filas, "y=#E8E2D0");
        }

        public static Texture2D Candado() => Desde(new[]
        {
            "...kkkk...",
            "..k....k..",
            "..k....k..",
            "..k....k..",
            "kkkkkkkkkk",
            "kyyyyyyyyk",
            "kyyyykyyyk",
            "kyyyykyyyk",
            "kyyyyyyyyk",
            "kkkkkkkkkk",
        }, "k=#3A3A44", "y=#D9A73A");

        public static Texture2D BoteBlanco() => Desde(new[]
        {
            ".llllll.",
            "llllllll",
            ".MmmmmM.",
            ".MmMmmM.",
            ".MmMmmM.",
            ".MmMmmM.",
            ".MmmmmM.",
            "..MMMM..",
        }, "l=#FFFFFF", "m=#E6E6E6", "M=#B0B0B0");

        // ---------------- Casas (3x2 casillas = 48x32 px) ----------------

        public static Texture2D Casa(int variante)
        {
            string[] muros = { "#E9E2CF", "#5FA36A", "#C8553D" };
            string[] techos = { "#A63F2C", "#7A2E22", "#5A2A22" };
            Color muro = Hex(muros[variante % 3]);
            Color techo = Hex(techos[variante % 3]);
            Color techoOscuro = techo * 0.7f; techoOscuro.a = 1f;
            Color borde = Hex("#1A1A22");
            const int w = 48, h = 32, alturaTecho = 9;
            var rng = new System.Random(17 + variante);

            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            void Pon(int x, int y, Color c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
            void Caja(int x0, int y0, int rw, int rh, Color c) { for (int y = y0; y < y0 + rh; y++) for (int x = x0; x < x0 + rw; x++) Pon(x, y, c); }

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = y >= h - alturaTecho ? (((x + (y % 2) * 2) % 4 == 0) ? techoOscuro : techo) : muro;
                    if (y == h - alturaTecho) c = techoOscuro;
                    if (x == 0 || x == w - 1 || y == 0 || y == h - 1) c = borde;
                    Pon(x, y, c);
                }

            // Puerta abajo al centro (junto al bote)
            int pw = 8, ph = 12, px0 = w / 2 - pw / 2;
            Caja(px0 - 1, 0, pw + 2, ph + 1, borde);
            Caja(px0, 1, pw, ph - 1, Hex("#6B3E26"));
            Pon(px0 + pw - 3, 6, Hex("#F2D04A"));

            // Ventanas iluminadas
            for (int i = 0; i < 3; i++)
            {
                if (i == 1) continue;
                int vx = i * 16 + 4, vy = 9;
                bool encendida = rng.NextDouble() < 0.75;
                Caja(vx - 1, vy - 1, 9, 9, borde);
                Caja(vx, vy, 7, 7, encendida ? Hex("#FFD86B") : Hex("#34415E"));
                Caja(vx + 3, vy, 1, 7, borde);
                Caja(vx, vy + 3, 7, 1, borde);
            }

            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }
}
