using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace PepeMan.Herramientas
{
    /// <summary>
    /// Menú "Pepe-Man > Generar escena del juego".
    /// Crea los sprites (PNG), tiles, sonidos (WAV), datos (ScriptableObjects), prefabs
    /// y la escena Assets/Scenes/PepeMan.unity con todos los objetos en la Hierarchy.
    /// </summary>
    public static class GeneradorPepeMan
    {
        const string RutaEscena = "Assets/Scenes/PepeMan.unity";
        const string EscenaBase = "Assets/Scenes/SampleScene.unity";

        // ------------------------------------------------------------------ Diseño del nivel (GDD)

        // #  barda   H  casa   P  parque   .  calle   T  camión   a..m  bote de basura (orden)
        static readonly string[] Mapa =
        {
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
        };

        // (fila, columna)
        static readonly Vector2Int[] Farolas =
        {
            new Vector2Int(1, 5), new Vector2Int(1, 17), new Vector2Int(4, 9), new Vector2Int(4, 21),
            new Vector2Int(7, 1), new Vector2Int(7, 13), new Vector2Int(10, 5), new Vector2Int(10, 17),
            new Vector2Int(13, 9), new Vector2Int(13, 21),
        };

        static readonly Vector2Int[] Apariciones =
        {
            new Vector2Int(1, 1), new Vector2Int(1, 21), new Vector2Int(13, 21), new Vector2Int(13, 1),
            new Vector2Int(1, 11), new Vector2Int(7, 1), new Vector2Int(7, 21), new Vector2Int(1, 6),
            new Vector2Int(1, 16), new Vector2Int(4, 11), new Vector2Int(13, 5), new Vector2Int(13, 17),
            new Vector2Int(7, 13),
            // Extras para el Nivel 7 (más de 13 enemigos)
            new Vector2Int(1, 3), new Vector2Int(1, 19), new Vector2Int(4, 5), new Vector2Int(4, 17),
            new Vector2Int(7, 3), new Vector2Int(7, 17), new Vector2Int(13, 13),
        };

        // Monumentos históricos (zona frágil) y charcos tóxicos (zona de peligro): (fila, columna)
        static readonly Vector2Int[] Monumentos =
        {
            new Vector2Int(2, 9), new Vector2Int(5, 13), new Vector2Int(11, 5), new Vector2Int(11, 17),
        };

        static readonly Vector2Int[] Charcos =
        {
            new Vector2Int(1, 8), new Vector2Int(1, 9), new Vector2Int(7, 18), new Vector2Int(7, 19),
            new Vector2Int(10, 13), new Vector2Int(10, 14), new Vector2Int(13, 10), new Vector2Int(13, 11),
        };

        class DatosNivel
        {
            public string titulo, intro;
            public int casas, residuos, bobtails, rottweilers, gatos;
            public Categoria[] categorias;
            public float caida, vBobtail = 3f, vRottweiler = 4f, vGato = 3.6f;
            public float rBobtail = 5f, rRottweiler = 7f, rGato = 6f;
            public bool tranquilos, fragiles, peligro;
            public Color tinte = Color.white;
        }

        static DatosNivel[] DatosNiveles()
        {
            var c2 = new[] { Categoria.Reciclable, Categoria.NoReciclable };
            var c3 = new[] { Categoria.Reciclable, Categoria.NoReciclable, Categoria.Peligroso };
            var c4 = new[] { Categoria.Organico, Categoria.Reciclable, Categoria.NoReciclable, Categoria.Peligroso };
            return new[]
            {
                new DatosNivel { titulo = "Colonia Los Pinos", casas = 10, categorias = c2, caida = 5.0f, residuos = 4,
                    bobtails = 2, gatos = 1, vBobtail = 3.0f, vGato = 3.6f,
                    intro = "Pepe recibe un reporte: en la Colonia Los Pinos nadie separa su basura. Llega en su camión verde dispuesto a enseñarle a cada familia. Empieza por lo básico: lo que se recicla y lo que no." },
                new DatosNivel { titulo = "Pilas y celulares", casas = 10, categorias = c3, caida = 5.2f, residuos = 4,
                    bobtails = 4, gatos = 2, vBobtail = 3.2f, vGato = 3.8f,
                    intro = "Los vecinos aprenden rápido, pero en sus botes aparecen pilas, focos y celulares viejos. Son residuos peligrosos: contaminan el agua y la tierra si se tiran con lo demás." },
                new DatosNivel { titulo = "La composta", casas = 10, categorias = c4, caida = 5.5f, residuos = 5,
                    bobtails = 5, gatos = 4, vBobtail = 3.5f, vGato = 4.0f,
                    intro = "Ahora toca separar lo orgánico: cáscaras, hojas y sobras de comida sirven para hacer composta. Termina este nivel para ganar el Calcetín Sucio." },
                new DatosNivel { titulo = "El centro histórico", casas = 11, categorias = c4, caida = 5.7f, residuos = 5,
                    bobtails = 4, rottweilers = 2, gatos = 4, vBobtail = 3.8f, vRottweiler = 4.2f, vGato = 4.2f,
                    tinte = new Color(1f, 0.97f, 0.92f), fragiles = true,
                    intro = "Pepe es invitado a limpiar las casas cerca del centro histórico. Hay más casas, más basura... y aparecen los Rottweilers, más rápidos que los Bobtail." },
                new DatosNivel { titulo = "La fábrica", casas = 12, categorias = c4, caida = 5.9f, residuos = 5,
                    bobtails = 3, rottweilers = 3, gatos = 4, vBobtail = 4.0f, vRottweiler = 4.4f, vGato = 4.4f,
                    tinte = new Color(0.95f, 0.95f, 0.82f), fragiles = true, peligro = true,
                    intro = "Una fábrica cercana deja residuos por toda la colonia. Los animales están inquietos y la basura cae cada vez más rápido." },
                new DatosNivel { titulo = "Crisis ambiental", casas = 13, categorias = c4, caida = 6.1f, residuos = 5,
                    bobtails = 4, rottweilers = 4, gatos = 5, vBobtail = 4.2f, vRottweiler = 4.6f, vGato = 4.6f,
                    tinte = new Color(1f, 0.8f, 0.78f), fragiles = true, peligro = true,
                    intro = "¡Crisis ambiental! El barrio está lleno de basura y de animales hambrientos. El Calcetín Sucio será tu mejor aliado." },
                new DatosNivel { titulo = "Parque Ecológico", casas = 13, categorias = c4, caida = 7.2f, residuos = 7,
                    bobtails = 5, rottweilers = 9, gatos = 6, vBobtail = 5.0f, vRottweiler = 5.3f, vGato = 5.2f,
                    rBobtail = 10f, rRottweiler = 12f, rGato = 10f,
                    tinte = new Color(0.85f, 1f, 0.88f), fragiles = true, peligro = true,
                    intro = "Para inaugurar el Parque Ecológico falta el último recorrido, pero todos los perros y gatos del barrio se juntaron y están furiosos. ¡Es la prueba final!" },
            };
        }

        static readonly (string nombre, Categoria cat, string forma, string a, string b, string consejo)[] Residuos =
        {
            ("Botella de PET", Categoria.Reciclable, "bottle", "#8FD3FF", "#E84A4A", "El PET se enjuaga, se aplasta y se recicla."),
            ("Lata de refresco", Categoria.Reciclable, "can", "#D9DDE3", "#E23B3B", "El aluminio se puede reciclar una y otra vez."),
            ("Periódico", Categoria.Reciclable, "sheet", "#EDEBE3", "#8A8A8A", "El papel limpio y seco se recicla."),
            ("Caja de cartón", Categoria.Reciclable, "box", "#C79A5B", "#8E6A3A", "Desarma las cajas para que ocupen menos espacio."),
            ("Frasco de vidrio", Categoria.Reciclable, "bottle", "#9FE0C8", "#5BAF8E", "El vidrio se recicla sin perder calidad."),
            ("Servilleta usada", Categoria.NoReciclable, "blob", "#F2F2F2", "#C9B48A", "El papel sucio con comida ya no se puede reciclar."),
            ("Envoltura de papitas", Categoria.NoReciclable, "blob", "#E8C23A", "#C2412D", "Las envolturas metalizadas casi nunca se reciclan."),
            ("Unicel sucio", Categoria.NoReciclable, "box", "#FAFAFA", "#D7D7D7", "El unicel con restos de comida no se recicla."),
            ("Pañal desechable", Categoria.NoReciclable, "blob", "#DDE8F5", "#9CC3E6", "Los pañales usados van a no reciclables."),
            ("Cepillo de dientes", Categoria.NoReciclable, "stick", "#4AA3E8", "#FFFFFF", "Mezcla plásticos y cerdas: no se recicla fácilmente."),
            ("Chicle", Categoria.NoReciclable, "blob", "#F58AC0", "#D45E9A", "El chicle va a no reciclables... ¡y nunca al suelo!"),
            ("Pila", Categoria.Peligroso, "battery", "#3A3A3A", "#E8B33A", "Las pilas contaminan el agua: llévalas a un centro de acopio."),
            ("Celular viejo", Categoria.Peligroso, "phone", "#7AD0FF", "#3C6E91", "Los electrónicos tienen metales tóxicos: se llevan a reciclaje especial."),
            ("Foco ahorrador", Categoria.Peligroso, "bulb", "#FFF6C2", "#9A9A9A", "Los focos ahorradores tienen mercurio: son peligrosos."),
            ("Medicinas caducadas", Categoria.Peligroso, "box", "#FFFFFF", "#E04848", "Las medicinas caducadas se entregan en farmacias con contenedor especial."),
            ("Cable USB roto", Categoria.Peligroso, "stick", "#2A2A2A", "#9A9A9A", "Los cables y cargadores son residuos electrónicos."),
            ("Cáscara de plátano", Categoria.Organico, "peel", "#F2D43A", "#C9A92A", "Las cáscaras se convierten en composta para las plantas."),
            ("Corazón de manzana", Categoria.Organico, "apple", "#F4E6B8", "#C0392B", "Los restos de fruta son orgánicos."),
            ("Cascarón de huevo", Categoria.Organico, "egg", "#F3E9DA", "#D8C8AE", "El cascarón de huevo le da calcio a la composta."),
            ("Hojas secas", Categoria.Organico, "leaf", "#C98B2E", "#8A5A1C", "Las hojas secas son perfectas para la composta."),
            ("Cáscara de naranja", Categoria.Organico, "apple", "#F28C1E", "#FFFFFF", "Las cáscaras de fruta son orgánicas."),
            ("Tortilla dura", Categoria.Organico, "blob", "#E9D08F", "#C8A55E", "Las sobras de comida van a orgánicos."),
        };

        // ------------------------------------------------------------------ Contenedores

        class Sprites
        {
            public Sprite pepe, bobtail, rottweiler, gatoCafe, gatoNegro, camion, bote, farola, mandarina, hueso, pescado,
                calcetin, zzz, corazon, brillo, anillo, calle, barda, pasto, arbol, baseCasa, monumento, charco, vecino, estrellaVacia, estrellaLlena, candado, boteBlanco;
            public Sprite[] casas = new Sprite[6];
            public Sprite[] residuos;
        }

        class Tiles { public Tile calle, barda, pasto, arbol, baseCasa; }

        class Sonidos
        {
            public AudioClip correcto, incorrecto, golpe, mandarina, lanzar, distraer, calcetin, nivel, gameOver, abrir, sinRecurso, inicio, musica;
        }

        class Prefabs { public GameObject pepe, bobtail, rottweiler, gato, bote, casa, farola, camion, hueso, pescado, mandarina, olor, monumento, charco, vecino; }

        // ------------------------------------------------------------------ Menú

        [MenuItem("Pepe-Man/Generar escena del juego", priority = 0)]
        public static void Generar()
        {
            if (!EditorUtility.DisplayDialog("Pepe-Man",
                    "Se van a crear (o volver a crear) los sprites, sonidos, prefabs, datos de niveles y la escena Assets/Scenes/PepeMan.unity.\n\nSi ya existían, se reemplazan.",
                    "Generar", "Cancelar"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            try
            {
                var escena = File.Exists(EscenaBase)
                    ? EditorSceneManager.OpenScene(EscenaBase, OpenSceneMode.Single)
                    : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

                Progreso("Creando carpetas", 0.02f); CrearCarpetas();
                Progreso("Dibujando sprites", 0.1f); var s = CrearSprites();
                Progreso("Creando tiles", 0.3f); var t = CrearTiles(s);
                Progreso("Generando sonidos y música", 0.4f); var a = CrearSonidos();
                Progreso("Guardando datos de niveles", 0.6f); var residuos = CrearBaseResiduos(s); var niveles = CrearNiveles();
                Progreso("Creando prefabs", 0.7f); var p = CrearPrefabs(s);
                Progreso("Armando la escena", 0.85f); CrearEscena(escena, s, t, a, residuos, niveles, p);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            Debug.Log("Pepe-Man: escena generada en " + RutaEscena + ". ¡Dale Play!");
        }

        static void Progreso(string texto, float valor) => EditorUtility.DisplayProgressBar("Pepe-Man", texto, valor);

        static void Carpeta(string ruta)
        {
            if (AssetDatabase.IsValidFolder(ruta)) return;
            int i = ruta.LastIndexOf('/');
            string padre = ruta.Substring(0, i);
            Carpeta(padre);
            AssetDatabase.CreateFolder(padre, ruta.Substring(i + 1));
        }

        static void CrearCarpetas()
        {
            foreach (var c in new[]
                     {
                         "Assets/Scenes", "Assets/Sprites/Personajes", "Assets/Sprites/Objetos", "Assets/Sprites/Mapa",
                         "Assets/Sprites/Residuos", "Assets/Tiles", "Assets/Audio", "Assets/Prefabs", "Assets/Datos/Niveles",
                     })
                Carpeta(c);
        }

        // ------------------------------------------------------------------ Sprites

        static Sprite GuardarSprite(Texture2D tex, string ruta, float unidades, bool suave = false)
        {
            float ppu = Mathf.Max(tex.width, tex.height) / unidades;
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(ruta);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu;
            ti.filterMode = suave ? FilterMode.Bilinear : FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            var ajustes = new TextureImporterSettings();
            ti.ReadTextureSettings(ajustes);
            ajustes.spriteMeshType = SpriteMeshType.FullRect;
            ajustes.spriteAlignment = (int)SpriteAlignment.Center;
            ti.SetTextureSettings(ajustes);
            ti.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        }

        static string NombreArchivo(string nombre)
        {
            var sb = new StringBuilder();
            foreach (char ch in nombre)
            {
                char c = ch;
                switch (c)
                {
                    case 'á': c = 'a'; break;
                    case 'é': c = 'e'; break;
                    case 'í': c = 'i'; break;
                    case 'ó': c = 'o'; break;
                    case 'ú': c = 'u'; break;
                    case 'ñ': c = 'n'; break;
                    case ' ': c = '_'; break;
                }
                if (char.IsLetterOrDigit(c) || c == '_') sb.Append(c);
            }
            return sb.ToString();
        }

        static Sprites CrearSprites()
        {
            const string P = "Assets/Sprites/Personajes/", O = "Assets/Sprites/Objetos/", M = "Assets/Sprites/Mapa/", R = "Assets/Sprites/Residuos/";
            var s = new Sprites
            {
                pepe = GuardarSprite(PixelArt.Pepe(), P + "Pepe.png", 0.95f),
                bobtail = GuardarSprite(PixelArt.Bobtail(), P + "Perro_Bobtail.png", 0.95f),
                rottweiler = GuardarSprite(PixelArt.Rottweiler(), P + "Perro_Rottweiler.png", 1f),
                gatoCafe = GuardarSprite(PixelArt.GatoCafe(), P + "Gato_Cafe.png", 0.8f),
                gatoNegro = GuardarSprite(PixelArt.GatoNegro(), P + "Gato_Negro.png", 0.8f),
                camion = GuardarSprite(PixelArt.Camion(), O + "Camion_Basura.png", 1.6f),
                bote = GuardarSprite(PixelArt.Bote(), O + "Bote_Basura.png", 1f),
                farola = GuardarSprite(PixelArt.Farola(), O + "Farola.png", 0.7f),
                mandarina = GuardarSprite(PixelArt.Mandarina(), O + "Mandarina.png", 0.8f),
                hueso = GuardarSprite(PixelArt.Hueso(), O + "Hueso.png", 0.8f),
                pescado = GuardarSprite(PixelArt.Pescado(), O + "Pescado.png", 0.8f),
                calcetin = GuardarSprite(PixelArt.Calcetin(), O + "Calcetin_Sucio.png", 0.8f),
                zzz = GuardarSprite(PixelArt.Zzz(), O + "Dormido_Zzz.png", 0.6f),
                corazon = GuardarSprite(PixelArt.Corazon(), O + "Corazon.png", 1f),
                brillo = GuardarSprite(PixelArt.Brillo(), O + "Luz_Farola.png", 1f, true),
                anillo = GuardarSprite(PixelArt.Anillo(), O + "Olor_Calcetin.png", 2f, true),
                calle = GuardarSprite(PixelArt.Calle(), M + "Calle.png", 1f),
                barda = GuardarSprite(PixelArt.Barda(), M + "Barda.png", 1f),
                pasto = GuardarSprite(PixelArt.Pasto(), M + "Pasto.png", 1f),
                arbol = GuardarSprite(PixelArt.Arbol(), M + "Arbol.png", 1f),
                baseCasa = GuardarSprite(PixelArt.BaseCasa(), M + "Base_Casa.png", 1f),
                monumento = GuardarSprite(PixelArt.Monumento(), M + "Monumento_Historico.png", 1f),
                charco = GuardarSprite(PixelArt.Charco(), M + "Charco_Toxico.png", 1f),
                vecino = GuardarSprite(PixelArt.Vecino(), P + "Vecino.png", 0.9f),
                estrellaVacia = GuardarSprite(PixelArt.EstrellaVacia(), O + "Estrella_Vacia.png", 1f),
                estrellaLlena = GuardarSprite(PixelArt.EstrellaLlena(), O + "Estrella_Llena.png", 1f),
                candado = GuardarSprite(PixelArt.Candado(), O + "Candado.png", 1f),
                boteBlanco = GuardarSprite(PixelArt.BoteBlanco(), O + "Bote_Minijuego.png", 1f),
            };
            string[] colores = { "Blanca", "Verde", "Roja" };
            for (int i = 0; i < s.casas.Length; i++)
                s.casas[i] = GuardarSprite(PixelArt.Casa(i), M + "Casa_" + colores[i % 3] + "_" + (i / 3 + 1) + ".png", 3f);

            s.residuos = new Sprite[Residuos.Length];
            for (int i = 0; i < Residuos.Length; i++)
            {
                var r = Residuos[i];
                s.residuos[i] = GuardarSprite(PixelArt.Residuo(r.forma, r.a, r.b), R + NombreArchivo(r.nombre) + ".png", 1f);
            }
            return s;
        }

        // ------------------------------------------------------------------ Tiles

        static Tile GuardarTile(Sprite s, string ruta)
        {
            AssetDatabase.DeleteAsset(ruta);
            var t = ScriptableObject.CreateInstance<Tile>();
            t.sprite = s;
            t.colliderType = Tile.ColliderType.None;
            AssetDatabase.CreateAsset(t, ruta);
            return t;
        }

        static Tiles CrearTiles(Sprites s) => new Tiles
        {
            calle = GuardarTile(s.calle, "Assets/Tiles/Calle.asset"),
            barda = GuardarTile(s.barda, "Assets/Tiles/Barda.asset"),
            pasto = GuardarTile(s.pasto, "Assets/Tiles/Pasto.asset"),
            arbol = GuardarTile(s.arbol, "Assets/Tiles/Arbol.asset"),
            baseCasa = GuardarTile(s.baseCasa, "Assets/Tiles/Base_Casa.asset"),
        };

        // ------------------------------------------------------------------ Sonidos

        const int Frecuencia = 44100;

        static AudioClip GuardarWav(string ruta, float[] datos)
        {
            using (var fs = new FileStream(ruta, FileMode.Create))
            using (var bw = new BinaryWriter(fs))
            {
                int n = datos.Length;
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + n * 2);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(Frecuencia);
                bw.Write(Frecuencia * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(n * 2);
                foreach (var f in datos) bw.Write((short)(Mathf.Clamp(f, -1f, 1f) * 32767f));
            }
            AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        }

        static float[] Tono(float[] notas, float duracion, float volumen, bool cuadrada)
        {
            int porNota = Mathf.CeilToInt(Frecuencia * duracion);
            var d = new float[porNota * notas.Length];
            for (int i = 0; i < d.Length; i++)
            {
                float f = notas[i / porNota];
                float t = (i % porNota) / (float)Frecuencia;
                float w = Mathf.Sin(2f * Mathf.PI * f * t);
                if (cuadrada) w = w >= 0f ? 0.6f : -0.6f;
                float env = Mathf.Clamp01(1f - t / duracion) * Mathf.Clamp01(t * 200f);
                d[i] = w * env * volumen;
            }
            return d;
        }

        static float Midi(int nota) => 440f * Mathf.Pow(2f, (nota - 69) / 12f);

        static float[] Musica()
        {
            // Melodía alegre en Do mayor, 8 compases de corcheas a 120 bpm (16 s, se repite en bucle)
            int[] melodia =
            {
                72, 76, 79, 76, 72, 76, 79, 84,
                81, 79, 76, 72, 74, 76, 72, 0,
                77, 81, 84, 81, 77, 76, 74, 72,
                74, 76, 79, 77, 76, 74, 71, 0,
                72, 76, 79, 84, 83, 79, 76, 79,
                81, 84, 81, 79, 76, 79, 76, 72,
                77, 76, 74, 77, 79, 77, 74, 71,
                72, 0, 79, 0, 72, 0, 0, 0,
            };
            int[] bajos = { 48, 45, 41, 43, 48, 45, 41, 43 };
            const float paso = 0.25f;
            int porPaso = (int)(Frecuencia * paso);
            var d = new float[porPaso * melodia.Length];
            for (int i = 0; i < melodia.Length; i++)
            {
                int nota = melodia[i];
                bool tocaBajo = i % 2 == 0;
                int notaBajo = (i % 4 == 0) ? bajos[i / 8] : bajos[i / 8] + 12;
                for (int k = 0; k < porPaso; k++)
                {
                    float t = k / (float)Frecuencia;
                    float v = 0f;
                    if (nota > 0)
                    {
                        float f = Midi(nota);
                        float env = Mathf.Exp(-t * 6f) * Mathf.Clamp01(t * 300f);
                        float w = Mathf.Sin(2f * Mathf.PI * f * t) + 0.15f * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * t));
                        v += w * env * 0.16f;
                    }
                    if (tocaBajo)
                    {
                        float fb = Midi(notaBajo);
                        float env = Mathf.Exp(-t * 4f) * Mathf.Clamp01(t * 300f);
                        float tri = 2f * Mathf.Abs(2f * ((fb * t) % 1f) - 1f) - 1f;
                        v += tri * env * 0.14f;
                    }
                    d[i * porPaso + k] = v;
                }
            }
            return d;
        }

        static Sonidos CrearSonidos()
        {
            const string A = "Assets/Audio/";
            return new Sonidos
            {
                correcto = GuardarWav(A + "Correcto.wav", Tono(new[] { 660f, 880f }, 0.08f, 0.25f, false)),
                incorrecto = GuardarWav(A + "Incorrecto.wav", Tono(new[] { 220f, 165f }, 0.14f, 0.18f, true)),
                golpe = GuardarWav(A + "Golpe.wav", Tono(new[] { 300f, 200f, 120f }, 0.09f, 0.22f, true)),
                mandarina = GuardarWav(A + "Mandarina.wav", Tono(new[] { 523f, 659f, 784f, 1047f }, 0.08f, 0.22f, false)),
                lanzar = GuardarWav(A + "Lanzar.wav", Tono(new[] { 500f, 700f }, 0.05f, 0.15f, false)),
                distraer = GuardarWav(A + "Distraer.wav", Tono(new[] { 900f }, 0.06f, 0.12f, false)),
                calcetin = GuardarWav(A + "Calcetin.wav", Tono(new[] { 150f, 120f, 100f, 80f }, 0.1f, 0.2f, true)),
                nivel = GuardarWav(A + "Nivel_Completado.wav", Tono(new[] { 523f, 659f, 784f, 659f, 784f, 1047f }, 0.11f, 0.22f, false)),
                gameOver = GuardarWav(A + "Game_Over.wav", Tono(new[] { 392f, 330f, 262f, 196f }, 0.18f, 0.22f, false)),
                abrir = GuardarWav(A + "Abrir_Bote.wav", Tono(new[] { 440f, 550f }, 0.06f, 0.18f, false)),
                sinRecurso = GuardarWav(A + "Sin_Recurso.wav", Tono(new[] { 180f }, 0.1f, 0.12f, true)),
                inicio = GuardarWav(A + "Inicio_Nivel.wav", Tono(new[] { 392f, 523f }, 0.1f, 0.2f, false)),
                musica = GuardarWav(A + "Musica_Colonia.wav", Musica()),
            };
        }

        // ------------------------------------------------------------------ Datos (ScriptableObjects)

        static BaseResiduos CrearBaseResiduos(Sprites s)
        {
            const string ruta = "Assets/Datos/BaseResiduos.asset";
            AssetDatabase.DeleteAsset(ruta);
            var b = ScriptableObject.CreateInstance<BaseResiduos>();
            for (int i = 0; i < Residuos.Length; i++)
            {
                var r = Residuos[i];
                b.residuos.Add(new Residuo { nombre = r.nombre, categoria = r.cat, icono = s.residuos[i], consejo = r.consejo });
            }
            AssetDatabase.CreateAsset(b, ruta);
            return b;
        }

        static NivelConfig[] CrearNiveles()
        {
            var datos = DatosNiveles();
            var res = new NivelConfig[datos.Length];
            for (int i = 0; i < datos.Length; i++)
            {
                string ruta = "Assets/Datos/Niveles/Nivel_" + (i + 1) + ".asset";
                AssetDatabase.DeleteAsset(ruta);
                var n = ScriptableObject.CreateInstance<NivelConfig>();
                n.titulo = datos[i].titulo;
                n.introduccion = datos[i].intro;
                n.casas = datos[i].casas;
                n.categorias = datos[i].categorias;
                n.velocidadCaida = datos[i].caida;
                n.residuosPorCasa = datos[i].residuos;
                n.tinte = datos[i].tinte;
                n.zonasFragiles = datos[i].fragiles;
                n.zonasPeligro = datos[i].peligro;
                AssetDatabase.CreateAsset(n, ruta);
                res[i] = n;
            }
            AssetDatabase.SaveAssets();
            return res;
        }

        // ------------------------------------------------------------------ Prefabs

        static GameObject ConSprite(string nombre, Sprite s, int orden)
        {
            var go = new GameObject(nombre);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.sortingOrder = orden;
            return go;
        }

        static GameObject GuardarPrefab(GameObject go, string ruta)
        {
            var p = PrefabUtility.SaveAsPrefabAsset(go, ruta);
            Object.DestroyImmediate(go);
            return p;
        }

        static GameObject PrefabEnemigo(string nombre, Sprite s, Sprite zzz, TipoEnemigo tipo, float velocidad, float radio)
        {
            var go = ConSprite(nombre, s, 6);
            var icono = ConSprite("Icono", zzz, 10);
            icono.transform.SetParent(go.transform, false);
            icono.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            icono.transform.localScale = Vector3.one * 0.6f;
            icono.GetComponent<SpriteRenderer>().enabled = false;
            var e = go.AddComponent<Enemigo>();
            e.tipo = tipo;
            e.velocidad = velocidad;
            e.radioPersecucion = radio;
            e.icono = icono.GetComponent<SpriteRenderer>();
            e.spriteDormido = zzz;
            return GuardarPrefab(go, "Assets/Prefabs/" + nombre + ".prefab");
        }

        static Prefabs CrearPrefabs(Sprites s)
        {
            const string P = "Assets/Prefabs/";
            var p = new Prefabs();

            var pepe = ConSprite("Pepe", s.pepe, 7);
            pepe.AddComponent<PepeController>();
            p.pepe = GuardarPrefab(pepe, P + "Pepe.prefab");

            p.bobtail = PrefabEnemigo("Perro_Bobtail", s.bobtail, s.zzz, TipoEnemigo.Bobtail, 3f, 5f);
            p.rottweiler = PrefabEnemigo("Perro_Rottweiler", s.rottweiler, s.zzz, TipoEnemigo.Rottweiler, 4.2f, 7f);
            p.gato = PrefabEnemigo("Gato", s.gatoCafe, s.zzz, TipoEnemigo.Gato, 3.6f, 6f);

            var bote = ConSprite("Bote", s.bote, 4);
            bote.transform.localScale = Vector3.one * 0.75f;
            bote.AddComponent<BoteCasa>();
            p.bote = GuardarPrefab(bote, P + "Bote_Basura.prefab");

            p.casa = GuardarPrefab(ConSprite("Casa", s.casas[0], 3), P + "Casa.prefab");

            var farola = new GameObject("Farola");
            var luz = ConSprite("Luz", s.brillo, 2);
            luz.transform.SetParent(farola.transform, false);
            luz.transform.localScale = Vector3.one * 3.2f;
            luz.GetComponent<SpriteRenderer>().color = new Color(1f, 0.85f, 0.45f, 0.22f);
            var poste = ConSprite("Poste", s.farola, 5);
            poste.transform.SetParent(farola.transform, false);
            poste.transform.localPosition = new Vector3(0.38f, 0.3f, 0f);
            poste.transform.localScale = Vector3.one * 0.8f;
            p.farola = GuardarPrefab(farola, P + "Farola.prefab");

            p.camion = GuardarPrefab(ConSprite("Camion_Basura", s.camion, 5), P + "Camion_Basura.prefab");

            var hueso = ConSprite("Hueso", s.hueso, 8);
            hueso.transform.localScale = Vector3.one * 0.6f;
            hueso.AddComponent<Proyectil>();
            p.hueso = GuardarPrefab(hueso, P + "Hueso.prefab");

            var pescado = ConSprite("Pescado", s.pescado, 8);
            pescado.transform.localScale = Vector3.one * 0.6f;
            pescado.AddComponent<Proyectil>();
            p.pescado = GuardarPrefab(pescado, P + "Pescado.prefab");

            var mandarina = ConSprite("Mandarina", s.mandarina, 9);
            var em = mandarina.AddComponent<EfectoTemporal>();
            em.duracion = 1.2f;
            em.velocidad = new Vector3(0f, 1.2f, 0f);
            p.mandarina = GuardarPrefab(mandarina, P + "Mandarina_Regalo.prefab");

            var olor = ConSprite("Olor_Calcetin", s.anillo, 9);
            olor.GetComponent<SpriteRenderer>().color = new Color(0.6f, 0.9f, 0.3f, 0.9f);
            var eo = olor.AddComponent<EfectoTemporal>();
            eo.duracion = 0.6f;
            eo.crecerHasta = 13f;
            p.olor = GuardarPrefab(olor, P + "Olor_Calcetin.prefab");

            var monumento = ConSprite("Monumento_Historico", s.monumento, 1);
            var zm = monumento.AddComponent<ZonaEspecial>();
            zm.tipo = TipoZona.Fragil;
            zm.radio = 0.45f;
            p.monumento = GuardarPrefab(monumento, P + "Monumento_Historico.prefab");

            var charco = ConSprite("Charco_Toxico", s.charco, 1);
            var zc = charco.AddComponent<ZonaEspecial>();
            zc.tipo = TipoZona.Peligro;
            zc.radio = 0.5f;
            zc.factorVelocidad = 0.45f;
            p.charco = GuardarPrefab(charco, P + "Charco_Toxico.prefab");

            var vecino = ConSprite("Vecino", s.vecino, 9);
            var ev = vecino.AddComponent<EfectoTemporal>();
            ev.duracion = 1.8f;
            ev.velocidad = new Vector3(0f, 0.15f, 0f);
            p.vecino = GuardarPrefab(vecino, P + "Vecino.prefab");

            return p;
        }

        static GameObject Instancia(GameObject prefab, string nombre, Transform padre, Vector3 pos)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
            go.name = nombre;
            go.transform.position = pos;
            return go;
        }

        static void Registrar(GameObject go)
        {
            foreach (var c in go.GetComponentsInChildren<Component>(true))
                if (c != null) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }

        // ------------------------------------------------------------------ Escena

        static void CrearEscena(UnityEngine.SceneManagement.Scene escena, Sprites s, Tiles t, Sonidos a,
                                BaseResiduos residuos, NivelConfig[] niveles, Prefabs p)
        {
            // Conservar solo la cámara y la luz global de la escena base
            Camera cam = null;
            foreach (var raiz in escena.GetRootGameObjects())
            {
                if (raiz.GetComponent<Camera>() != null && cam == null) { cam = raiz.GetComponent<Camera>(); continue; }
                if (raiz.name.Contains("Light")) continue;
                Object.DestroyImmediate(raiz);
            }
            if (cam == null)
            {
                var cg = new GameObject("Main Camera");
                cg.tag = "MainCamera";
                cam = cg.AddComponent<Camera>();
                cg.AddComponent<AudioListener>();
            }

            int filas = Mapa.Length, cols = Mapa[0].Length;
            Vector3 C(int fila, int col) => new Vector3(col, filas - 1 - fila, 0f);

            cam.name = "Main Camera";
            cam.orthographic = true;
            cam.orthographicSize = 8.6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = PixelArt.Hex("#12141F");
            cam.transform.position = new Vector3((cols - 1) / 2f, (filas - 1) / 2f + 0.6f, -10f);

            // --- Managers
            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();

            var audioGo = new GameObject("AudioManager");
            var am = audioGo.AddComponent<AudioManager>();
            am.fuenteEfectos = audioGo.AddComponent<AudioSource>();
            am.fuenteMusica = audioGo.AddComponent<AudioSource>();
            am.fuenteEfectos.playOnAwake = false;
            am.fuenteMusica.playOnAwake = false;
            am.correcto = a.correcto; am.incorrecto = a.incorrecto; am.golpe = a.golpe; am.mandarina = a.mandarina;
            am.lanzar = a.lanzar; am.distraer = a.distraer; am.calcetin = a.calcetin; am.nivelCompletado = a.nivel;
            am.gameOver = a.gameOver; am.abrirBote = a.abrir; am.sinRecurso = a.sinRecurso; am.inicio = a.inicio;
            am.musica = a.musica;

            // --- Colonia (Grid + Tilemaps)
            var coloniaGo = new GameObject("Colonia", typeof(Grid));
            coloniaGo.transform.position = new Vector3(-0.5f, -0.5f, 0f);
            var colonia = coloniaGo.AddComponent<Colonia>();
            Tilemap NuevoTilemap(string nombre, int orden)
            {
                var go = new GameObject(nombre, typeof(Tilemap), typeof(TilemapRenderer));
                go.transform.SetParent(coloniaGo.transform, false);
                go.GetComponent<TilemapRenderer>().sortingOrder = orden;
                return go.GetComponent<Tilemap>();
            }
            colonia.suelo = NuevoTilemap("Suelo", 0);
            colonia.obstaculos = NuevoTilemap("Obstaculos", 1);

            Vector2Int camion = Vector2Int.zero;
            for (int f = 0; f < filas; f++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = Mapa[f][c];
                    var celda = new Vector3Int(c, filas - 1 - f, 0);
                    if (ch != '#') colonia.suelo.SetTile(celda, t.calle);
                    if (ch == '#') colonia.obstaculos.SetTile(celda, t.barda);
                    else if (ch == 'P') colonia.obstaculos.SetTile(celda, (f + c) % 2 == 0 ? t.arbol : t.pasto);
                    else if (ch == 'H') colonia.obstaculos.SetTile(celda, t.baseCasa);
                    else if (ch == 'T') camion = new Vector2Int(f, c);
                }

            // --- Casas y botes
            var casasRaiz = new GameObject("Casas").transform;
            var botes = new List<BoteCasa>();
            var visto = new bool[filas, cols];
            int indiceCasa = 0, sinBote = 0;
            for (int f = 0; f < filas; f++)
                for (int c = 0; c < cols; c++)
                {
                    if (Mapa[f][c] != 'H' || visto[f, c]) continue;
                    int c2 = c, f2 = f;
                    while (c2 + 1 < cols && Mapa[f][c2 + 1] == 'H') c2++;
                    while (f2 + 1 < filas && Mapa[f2 + 1][c] == 'H') f2++;
                    for (int y = f; y <= f2; y++) for (int x = c; x <= c2; x++) visto[y, x] = true;

                    Vector3 centro = new Vector3((c + c2) / 2f, filas - 1 - (f + f2) / 2f, 0f);
                    int filaPuerta = f2 + 1, colPuerta = (c + c2) / 2;
                    char letra = filaPuerta < filas ? Mapa[filaPuerta][colPuerta] : '#';
                    bool tieneBote = letra >= 'a' && letra <= 'z';
                    int numero = tieneBote ? letra - 'a' + 1 : 0;
                    string nombre = tieneBote ? "Casa " + numero.ToString("00") : "Casa sin bote " + (++sinBote);

                    var casa = Instancia(p.casa, nombre, casasRaiz, centro);
                    casa.GetComponent<SpriteRenderer>().sprite = s.casas[indiceCasa++ % s.casas.Length];
                    Registrar(casa);

                    if (tieneBote)
                    {
                        var b = Instancia(p.bote, "Bote " + numero.ToString("00"), casa.transform, C(filaPuerta, colPuerta));
                        var bc = b.GetComponent<BoteCasa>();
                        bc.numero = numero;
                        Registrar(b);
                        botes.Add(bc);
                    }
                }
            botes.Sort((x, y) => x.numero.CompareTo(y.numero));

            // --- Farolas
            var farolasRaiz = new GameObject("Farolas").transform;
            for (int i = 0; i < Farolas.Length; i++)
                Registrar(Instancia(p.farola, "Farola " + (i + 1), farolasRaiz, C(Farolas[i].x, Farolas[i].y)));

            // --- Zonas especiales
            var zonasRaiz = new GameObject("Zonas especiales").transform;
            var grupoMonumentos = new GameObject("Monumentos historicos (niveles 4 a 6)");
            grupoMonumentos.transform.SetParent(zonasRaiz, false);
            for (int i = 0; i < Monumentos.Length; i++)
                Registrar(Instancia(p.monumento, "Monumento " + (i + 1), grupoMonumentos.transform, C(Monumentos[i].x, Monumentos[i].y)));
            var grupoCharcos = new GameObject("Charcos toxicos (niveles 5 y 6)");
            grupoCharcos.transform.SetParent(zonasRaiz, false);
            for (int i = 0; i < Charcos.Length; i++)
                Registrar(Instancia(p.charco, "Charco " + (i + 1), grupoCharcos.transform, C(Charcos[i].x, Charcos[i].y)));

            // --- Camión y Pepe
            var camionGo = Instancia(p.camion, "Camion de basura", null, C(camion.x, camion.y) + new Vector3(0f, 0.05f, 0f));
            Registrar(camionGo);

            var pepeGo = Instancia(p.pepe, "Pepe", null, C(camion.x, camion.y));
            var pepe = pepeGo.GetComponent<PepeController>();
            pepe.colonia = colonia;
            Registrar(pepeGo);

            // --- Enemigos por nivel
            var enemigosRaiz = new GameObject("Enemigos").transform;
            var datos = DatosNiveles();
            var grupos = new GameObject[datos.Length];
            for (int n = 0; n < datos.Length; n++)
            {
                var d = datos[n];
                var grupo = new GameObject("Nivel " + (n + 1) + " - " + d.titulo);
                grupo.transform.SetParent(enemigosRaiz, false);
                grupos[n] = grupo;

                var lista = new List<(GameObject prefab, string nombre, float vel, float radio, bool negro)>();
                for (int i = 0; i < d.bobtails; i++) lista.Add((p.bobtail, "Perro Bobtail " + (i + 1), d.vBobtail, d.rBobtail, false));
                for (int i = 0; i < d.rottweilers; i++) lista.Add((p.rottweiler, "Perro Rottweiler " + (i + 1), d.vRottweiler, d.rRottweiler, false));
                for (int i = 0; i < d.gatos; i++) lista.Add((p.gato, "Gato " + (i + 1), d.vGato, d.rGato, i % 2 == 1));

                for (int i = 0; i < lista.Count; i++)
                {
                    var item = lista[i];
                    var ap = Apariciones[i % Apariciones.Length];
                    var go = Instancia(item.prefab, item.nombre, grupo.transform, C(ap.x, ap.y));
                    var e = go.GetComponent<Enemigo>();
                    e.velocidad = item.vel;
                    e.radioPersecucion = d.tranquilos ? 2f : item.radio;
                    e.pepe = pepe;
                    e.colonia = colonia;
                    if (item.negro) go.GetComponent<SpriteRenderer>().sprite = s.gatoNegro;
                    Registrar(go);
                }
                grupo.SetActive(n == 0);
            }

            // --- Interfaz
            gm.niveles = niveles;
            var ui = CrearInterfaz(gm, s, out var minijuego);

            // --- Conectar el GameManager
            gm.camara = cam;
            gm.colonia = colonia;
            gm.pepe = pepe;
            gm.camion = camionGo.transform;
            gm.botes = botes.ToArray();
            gm.enemigosPorNivel = grupos;
            gm.ui = ui;
            gm.minijuego = minijuego;
            gm.sonido = am;
            gm.niveles = niveles;
            gm.baseResiduos = residuos;
            gm.prefabHueso = p.hueso.GetComponent<Proyectil>();
            gm.prefabPescado = p.pescado.GetComponent<Proyectil>();
            gm.prefabMandarina = p.mandarina.GetComponent<EfectoTemporal>();
            gm.prefabOlor = p.olor.GetComponent<EfectoTemporal>();
            gm.prefabVecino = p.vecino.GetComponent<EfectoTemporal>();
            gm.grupoMonumentos = grupoMonumentos;
            gm.grupoCharcos = grupoCharcos;

            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena, RutaEscena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(RutaEscena, true) };
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = gmGo;
        }

        // ------------------------------------------------------------------ Interfaz (Canvas)

        static Font fuente;
        static readonly Vector2 V00 = new Vector2(0f, 0f), V11 = new Vector2(1f, 1f), VMid = new Vector2(0.5f, 0.5f);
        static readonly Vector2 VArr = new Vector2(0.5f, 1f), VArrIzq = new Vector2(0f, 1f), VArrDer = new Vector2(1f, 1f);
        static readonly Vector2 VAba = new Vector2(0.5f, 0f), VAbaIzq = new Vector2(0f, 0f), VAbaDer = new Vector2(1f, 0f);
        static readonly Color Naranja = new Color32(255, 122, 26, 255), Dorado = new Color32(255, 216, 107, 255),
            Mandarina = new Color32(255, 193, 107, 255), Oscuro = new Color(0.08f, 0.1f, 0.16f, 1f);

        static RectTransform Rt(Transform padre, string nombre, Vector2 aMin, Vector2 aMax, Vector2 pivote, Vector2 pos, Vector2 tam)
        {
            var go = new GameObject(nombre, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.pivot = pivote;
            rt.anchoredPosition = pos;
            rt.sizeDelta = tam;
            return rt;
        }

        static Image Img(Transform padre, string nombre, Color color, Vector2 aMin, Vector2 aMax, Vector2 pivote, Vector2 pos, Vector2 tam, Sprite s = null)
        {
            var rt = Rt(padre, nombre, aMin, aMax, pivote, pos, tam);
            var im = rt.gameObject.AddComponent<Image>();
            im.color = color;
            im.sprite = s;
            im.preserveAspect = s != null;
            im.raycastTarget = false;
            return im;
        }

        static Text Txt(Transform padre, string nombre, string texto, int tam, Color color, TextAnchor alineacion,
                        Vector2 aMin, Vector2 aMax, Vector2 pivote, Vector2 pos, Vector2 caja, bool negrita = false)
        {
            var rt = Rt(padre, nombre, aMin, aMax, pivote, pos, caja);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = fuente;
            t.text = texto;
            t.fontSize = tam;
            t.color = color;
            t.alignment = alineacion;
            t.fontStyle = negrita ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true;
            t.raycastTarget = false;
            var sombra = rt.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sombra.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        static Button Boton(Transform padre, string nombre, string texto, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam, int tamTexto = 24)
        {
            var im = Img(padre, nombre, Color.white, ancla, ancla, pivote, pos, tam);
            im.raycastTarget = true;
            var b = im.gameObject.AddComponent<Button>();
            b.targetGraphic = im;
            var cb = b.colors;
            cb.normalColor = new Color32(42, 53, 80, 255);
            cb.highlightedColor = new Color32(61, 111, 176, 255);
            cb.selectedColor = new Color32(255, 138, 42, 255);
            cb.pressedColor = new Color32(201, 102, 26, 255);
            cb.disabledColor = new Color32(70, 70, 80, 255);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            Txt(im.transform, "Texto", texto, tamTexto, Color.white, TextAnchor.MiddleCenter, V00, V11, VMid, Vector2.zero, Vector2.zero, true);
            return b;
        }

        static void AlHacerClic(Button b, UnityAction accion) => UnityEventTools.AddPersistentListener(b.onClick, accion);

        /// <summary>Ventana con borde de color; devuelve el fondo interior donde van los textos.</summary>
        static Transform Ventana(Transform padre, string nombre, Color borde, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam)
        {
            var b = Img(padre, nombre, borde, ancla, ancla, pivote, pos, tam);
            var fondo = Img(b.transform, "Fondo", Oscuro, V00, V11, VMid, Vector2.zero, new Vector2(-6f, -6f));
            return fondo.transform;
        }

        /// <summary>Pantalla con título, texto y una fila de botones abajo.</summary>
        static UIManager.PanelMensaje PanelMensaje(Transform canvas, string nombre, Color colorTitulo,
                                                   params (string texto, UnityAction accion)[] botones)
        {
            var raiz = Img(canvas, nombre, new Color(0f, 0f, 0f, 0.55f), V00, V11, VMid, Vector2.zero, Vector2.zero);
            var v = Ventana(raiz.transform, "Ventana", Naranja, VMid, VMid, Vector2.zero, new Vector2(820f, 480f));
            var panel = new UIManager.PanelMensaje
            {
                raiz = raiz.gameObject,
                titulo = Txt(v, "Titulo", nombre, 36, colorTitulo, TextAnchor.UpperCenter, VArrIzq, VArrDer, VArr, new Vector2(0f, -22f), new Vector2(-60f, 50f), true),
                cuerpo = Txt(v, "Cuerpo", "", 20, Color.white, TextAnchor.UpperCenter, VArrIzq, VArrDer, VArr, new Vector2(0f, -84f), new Vector2(-80f, 290f)),
            };
            const float ancho = 230f, espacio = 24f;
            float total = botones.Length * ancho + (botones.Length - 1) * espacio;
            for (int i = 0; i < botones.Length; i++)
            {
                float x = -total / 2f + ancho / 2f + i * (ancho + espacio);
                var b = Boton(v, "Boton " + botones[i].texto, botones[i].texto, VAba, VAba, new Vector2(x, 22f), new Vector2(ancho, 56f));
                AlHacerClic(b, botones[i].accion);
                if (i == 0) panel.botonPrincipal = b;
            }
            raiz.gameObject.SetActive(false);
            return panel;
        }

        static UIManager CrearInterfaz(GameManager gm, Sprites s, out Minijuego mj)
        {
            fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Sistema de eventos para usar botones con mouse, flechas y Enter
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            var canvasGo = new GameObject("Canvas UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var escalador = canvasGo.GetComponent<CanvasScaler>();
            escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1280f, 720f);
            escalador.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            escalador.matchWidthOrHeight = 1f;
            var ui = canvasGo.AddComponent<UIManager>();
            var c = canvasGo.transform;
            var blanco = Color.white;
            var gris = new Color(1f, 1f, 1f, 0.7f);

            // --- HUD
            var hud = Rt(c, "HUD", V00, V11, VMid, Vector2.zero, Vector2.zero);
            ui.hud = hud.gameObject;
            Img(hud, "BarraSuperior", new Color(0f, 0f, 0f, 0.6f), VArrIzq, VArrDer, VArr, Vector2.zero, new Vector2(0f, 66f));
            ui.textoNivel = Txt(hud, "TextoNivel", "Nivel 1 · Colonia Los Pinos", 22, blanco, TextAnchor.UpperLeft, VArrIzq, VArrIzq, VArrIzq, new Vector2(16f, -6f), new Vector2(460f, 30f), true);
            var vidas = Rt(hud, "Vidas", VArrIzq, VArrIzq, VArrIzq, new Vector2(16f, -38f), new Vector2(100f, 22f));
            ui.corazones = new Image[3];
            for (int i = 0; i < 3; i++)
                ui.corazones[i] = Img(vidas, "Corazon " + (i + 1), blanco, VArrIzq, VArrIzq, VArrIzq, new Vector2(i * 30f, 0f), new Vector2(24f, 22f), s.corazon);

            Img(hud, "IconoCarga", blanco, VArrIzq, VArrIzq, VArrIzq, new Vector2(112f, -36f), new Vector2(20f, 22f), s.bote);
            var barraCarga = Img(hud, "BarraCarga", new Color(1f, 1f, 1f, 0.15f), VArrIzq, VArrIzq, VArrIzq, new Vector2(138f, -42f), new Vector2(110f, 12f));
            ui.imagenRellenoCarga = Img(barraCarga.transform, "Relleno", new Color32(107, 214, 107, 255), V00, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
            ui.rellenoCarga = ui.imagenRellenoCarga.rectTransform;
            ui.textoCarga = Txt(hud, "TextoCarga", "0/15", 16, blanco, TextAnchor.UpperLeft, VArrIzq, VArrIzq, VArrIzq, new Vector2(254f, -36f), new Vector2(80f, 24f));

            Img(hud, "IconoMandarina", blanco, VArr, VArr, VArr, new Vector2(-118f, -10f), new Vector2(44f, 44f), s.mandarina);
            ui.textoMandarinas = Txt(hud, "TextoMandarinas", "Mandarinas 0/10", 22, Mandarina, TextAnchor.UpperLeft, VArr, VArr, VArrIzq, new Vector2(-88f, -6f), new Vector2(260f, 30f), true);
            var barra = Img(hud, "BarraMandarinas", new Color(1f, 1f, 1f, 0.15f), VArr, VArr, VArrIzq, new Vector2(-88f, -40f), new Vector2(220f, 14f));
            ui.rellenoMandarinas = Img(barra.transform, "Relleno", new Color32(242, 140, 30, 255), V00, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero).rectTransform;

            ui.textoPuntos = Txt(hud, "TextoPuntos", "Puntos: 0", 22, blanco, TextAnchor.UpperRight, VArrDer, VArrDer, VArrDer, new Vector2(-16f, -6f), new Vector2(320f, 30f), true);
            Img(hud, "IconoHueso", blanco, VArrDer, VArrDer, VArrIzq, new Vector2(-276f, -36f), new Vector2(26f, 24f), s.hueso);
            ui.textoHuesos = Txt(hud, "TextoHuesos", "x3", 18, blanco, TextAnchor.UpperLeft, VArrDer, VArrDer, VArrIzq, new Vector2(-246f, -36f), new Vector2(50f, 26f));
            Img(hud, "IconoPescado", blanco, VArrDer, VArrDer, VArrIzq, new Vector2(-196f, -36f), new Vector2(26f, 24f), s.pescado);
            ui.textoPescados = Txt(hud, "TextoPescados", "x3", 18, blanco, TextAnchor.UpperLeft, VArrDer, VArrDer, VArrIzq, new Vector2(-166f, -36f), new Vector2(50f, 26f));
            Img(hud, "IconoCalcetin", blanco, VArrDer, VArrDer, VArrIzq, new Vector2(-116f, -34f), new Vector2(22f, 28f), s.calcetin);
            ui.textoCalcetin = Txt(hud, "TextoCalcetin", "Nv. 4", 18, gris, TextAnchor.UpperLeft, VArrDer, VArrDer, VArrIzq, new Vector2(-90f, -36f), new Vector2(86f, 26f));

            var aviso = Img(hud, "Aviso", new Color(0f, 0f, 0f, 0.7f), VArr, VArr, VArr, new Vector2(0f, -78f), new Vector2(760f, 40f));
            ui.aviso = aviso.gameObject;
            ui.textoAviso = Txt(aviso.transform, "Texto", "", 19, new Color32(255, 231, 160, 255), TextAnchor.MiddleCenter, V00, V11, VMid, Vector2.zero, Vector2.zero, true);
            aviso.gameObject.SetActive(false);

            var ayuda = Img(hud, "BarraAyuda", new Color(0f, 0f, 0f, 0.55f), VAbaIzq, VAbaDer, VAba, Vector2.zero, new Vector2(0f, 30f));
            ui.barraAyuda = ayuda.gameObject;
            Txt(ayuda.transform, "Texto", "Flechas/WASD: mover   ·   L: hueso (perros)   ·   K: pescado (gatos)   ·   Espacio: Calcetín Sucio   ·   Esc: pausa",
                15, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleCenter, V00, V11, VMid, Vector2.zero, Vector2.zero);
            hud.gameObject.SetActive(false);

            // --- Menú principal: Jugar / Salir
            var menu = Img(c, "PanelMenuPrincipal", new Color(0f, 0f, 0f, 0.5f), V00, V11, VMid, Vector2.zero, Vector2.zero);
            ui.panelMenuPrincipal = menu.gameObject;
            var mt = menu.transform;
            Img(mt, "Pepe", blanco, VArr, VArr, VArr, new Vector2(-265f, -80f), new Vector2(130f, 130f), s.pepe);
            Txt(mt, "Titulo", "PEPE-MAN", 92, Naranja, TextAnchor.UpperLeft, VArr, VArr, VArrIzq, new Vector2(-190f, -80f), new Vector2(600f, 110f), true);
            Txt(mt, "Subtitulo", "El guardián ambiental de la Colonia Los Pinos", 22, blanco, TextAnchor.UpperLeft, VArr, VArr, VArrIzq, new Vector2(-186f, -188f), new Vector2(600f, 40f));
            ui.botonJugar = Boton(mt, "BotonJugar", "JUGAR", VArr, VArr, new Vector2(0f, -290f), new Vector2(300f, 70f), 32);
            AlHacerClic(ui.botonJugar, gm.Jugar);
            AlHacerClic(Boton(mt, "BotonSalir", "SALIR", VArr, VArr, new Vector2(0f, -380f), new Vector2(300f, 70f), 32), gm.Salir);
            ui.textoRecord = Txt(mt, "Record", "Récord: 0", 20, gris, TextAnchor.MiddleCenter, VArr, VArr, VArr, new Vector2(0f, -470f), new Vector2(600f, 30f));
            Txt(mt, "Instrucciones", "Flechas y Enter (o el mouse) para elegir", 17, new Color(1f, 1f, 1f, 0.6f), TextAnchor.MiddleCenter, VAba, VAba, VAba, new Vector2(0f, 30f), new Vector2(700f, 30f));

            // --- Selección de niveles (20 casillas)
            var niv = Img(c, "PanelNiveles", new Color(0f, 0f, 0f, 0.6f), V00, V11, VMid, Vector2.zero, Vector2.zero);
            ui.panelNiveles = niv.gameObject;
            var vn = Ventana(niv.transform, "Ventana", new Color32(46, 154, 85, 255), VMid, VMid, Vector2.zero, new Vector2(920f, 660f));
            Txt(vn, "Titulo", "Selecciona un nivel", 36, Mandarina, TextAnchor.UpperCenter, VArrIzq, VArrDer, VArr, new Vector2(0f, -16f), new Vector2(0f, 50f), true);
            const int columnas = 5, total = 20;
            const float anchoC = 156f, altoC = 104f, sepX = 18f, sepY = 14f;
            float anchoGrid = columnas * anchoC + (columnas - 1) * sepX;
            var grid = Rt(vn, "Niveles", VArr, VArr, VArr, new Vector2(0f, -78f), new Vector2(anchoGrid, 4 * altoC + 3 * sepY));
            ui.botonesNivel = new Button[total];
            ui.estrellas = new Image[total];
            ui.candados = new GameObject[total];
            ui.titulosNivel = new Text[total];
            for (int i = 0; i < total; i++)
            {
                int col = i % columnas, fila = i / columnas;
                var b = Boton(grid, "Nivel " + (i + 1), "", VArrIzq, VArrIzq, new Vector2(col * (anchoC + sepX), -fila * (altoC + sepY)), new Vector2(anchoC, altoC));
                ((RectTransform)b.transform).pivot = VArrIzq;
                Object.DestroyImmediate(b.transform.Find("Texto").gameObject);
                var bt = b.transform;
                Txt(bt, "Numero", (i + 1).ToString(), 30, blanco, TextAnchor.UpperLeft, VArrIzq, VArrIzq, VArrIzq, new Vector2(10f, -4f), new Vector2(70f, 40f), true);
                ui.estrellas[i] = Img(bt, "Estrella", blanco, VArrDer, VArrDer, VArrDer, new Vector2(-8f, -8f), new Vector2(34f, 34f), s.estrellaVacia);
                var candado = Img(bt, "Candado", blanco, VMid, VMid, VMid, new Vector2(0f, 8f), new Vector2(34f, 40f), s.candado);
                ui.candados[i] = candado.gameObject;
                ui.titulosNivel[i] = Txt(bt, "Titulo", "", 14, new Color(1f, 1f, 1f, 0.9f), TextAnchor.LowerCenter, VAbaIzq, VAbaDer, VAba, new Vector2(0f, 6f), new Vector2(-10f, 36f), true);
                bool existe = i < gm.niveles.Length;
                candado.gameObject.SetActive(!existe);
                ui.estrellas[i].gameObject.SetActive(existe);
                ui.titulosNivel[i].text = existe ? gm.niveles[i].titulo : "No disponible";
                if (!existe) b.image.color = new Color(0.55f, 0.55f, 0.6f);
                UnityEventTools.AddIntPersistentListener(b.onClick, gm.SeleccionarNivel, i);
                ui.botonesNivel[i] = b;
            }
            ui.textoInfoNiveles = Txt(vn, "Info", "Elige un nivel", 18, gris, TextAnchor.MiddleCenter, VAbaIzq, VAbaDer, VAba, new Vector2(0f, 84f), new Vector2(-40f, 30f));
            AlHacerClic(Boton(vn, "BotonVolver", "Volver", VAba, VAba, new Vector2(0f, 20f), new Vector2(220f, 52f)), gm.IrAlMenu);
            ui.estrellaVacia = s.estrellaVacia;
            ui.estrellaLlena = s.estrellaLlena;
            niv.gameObject.SetActive(false);

            // --- Pantallas de mensaje con botones
            ui.panelIntro = PanelMensaje(c, "PanelIntro", Mandarina, ("Comenzar", gm.Comenzar));
            ui.panelPausa = PanelMensaje(c, "PanelPausa", blanco, ("Continuar", gm.Continuar), ("Menú", gm.IrAlMenu));
            ui.panelNivelCompletado = PanelMensaje(c, "PanelNivelCompletado", new Color32(124, 255, 138, 255),
                ("Siguiente nivel", gm.SiguienteNivel), ("Repetir", gm.Repetir), ("Menú", gm.IrAlMenu));
            ui.textoBotonSiguiente = ui.panelNivelCompletado.botonPrincipal.GetComponentInChildren<Text>();
            ui.panelGameOver = PanelMensaje(c, "PanelGameOver", new Color32(255, 154, 138, 255), ("Repetir", gm.Repetir), ("Menú", gm.IrAlMenu));
            ui.panelVictoria = PanelMensaje(c, "PanelVictoria", Dorado, ("Menú", gm.IrAlMenu));

            // --- Minijuego: Pepe atrapa la basura
            var pm = Rt(c, "PanelMinijuego", V00, V11, VMid, Vector2.zero, Vector2.zero);
            ui.panelMinijuego = pm.gameObject;
            mj = pm.gameObject.AddComponent<Minijuego>();
            var v = Ventana(pm, "Ventana", Naranja, VArr, VArr, new Vector2(0f, -72f), new Vector2(1180f, 636f));
            mj.titulo = Txt(v, "Titulo", "Casa #1 — ¡Atrapa la basura con el bote correcto!", 24, blanco, TextAnchor.UpperLeft, VArrIzq, VArrIzq, VArrIzq, new Vector2(17f, -10f), new Vector2(800f, 34f), true);
            mj.progreso = Txt(v, "Progreso", "0/4", 22, Dorado, TextAnchor.UpperRight, VArrDer, VArrDer, VArrDer, new Vector2(-17f, -11f), new Vector2(300f, 34f), true);

            var esc = Img(v, "Escenario", new Color32(28, 36, 60, 255), VArrIzq, VArrIzq, VArrIzq, new Vector2(17f, -50f), new Vector2(1140f, 440f));
            mj.escenario = esc.rectTransform;
            Img(esc.transform, "Cielo", new Color32(38, 48, 82, 255), VArrIzq, VArrDer, VArr, Vector2.zero, new Vector2(0f, 300f));
            Img(esc.transform, "Banqueta", new Color32(74, 79, 102, 255), VAbaIzq, VAbaDer, VAba, Vector2.zero, new Vector2(0f, 12f));

            var plantilla = Img(esc.transform, "Residuo (plantilla)", blanco, VArrIzq, VArrIzq, VMid, new Vector2(100f, -100f), new Vector2(60f, 60f), s.residuos[0]);
            Txt(plantilla.transform, "Nombre", "Residuo", 15, blanco, TextAnchor.UpperCenter, VAba, VAba, VArr, new Vector2(0f, -2f), new Vector2(200f, 22f), true);
            mj.plantillaResiduo = plantilla.rectTransform;
            plantilla.gameObject.SetActive(false);

            var pepeUi = Rt(esc.transform, "Pepe", VAbaIzq, VAbaIzq, VAba, new Vector2(570f, 10f), new Vector2(96f, 96f));
            mj.pepe = pepeUi;
            mj.imagenPepe = Img(pepeUi, "Imagen", blanco, V00, V11, VMid, Vector2.zero, Vector2.zero, s.pepe).rectTransform;
            var boteMano = Img(pepeUi, "BoteEnMano", blanco, VArr, VArr, VAba, new Vector2(0f, 14f), new Vector2(56f, 56f), s.boteBlanco);
            mj.boteEnMano = boteMano.rectTransform;
            mj.imagenBote = boteMano;
            mj.letraBote = Txt(boteMano.transform, "Letra", "E", 26, blanco, TextAnchor.MiddleCenter, V00, V11, VMid, new Vector2(0f, -4f), Vector2.zero, true);
            mj.textoSinBote = Txt(pepeUi, "SinBote", "¡Saca un bote!", 16, Dorado, TextAnchor.LowerCenter, VArr, VArr, VAba, new Vector2(0f, 18f), new Vector2(200f, 24f), true);

            mj.mensajeFinal = Txt(esc.transform, "MensajeFinal", "", 32, Dorado, TextAnchor.MiddleCenter, V00, V11, VMid, new Vector2(0f, 40f), Vector2.zero, true);
            mj.leyenda = Txt(v, "Leyenda", "", 20, blanco, TextAnchor.MiddleCenter, VArrIzq, VArrDer, VArr, new Vector2(0f, -496f), new Vector2(-40f, 30f), true);
            mj.retroalimentacion = Txt(v, "Retroalimentacion", "", 17, blanco, TextAnchor.UpperCenter, VArrIzq, VArrDer, VArr, new Vector2(0f, -530f), new Vector2(-40f, 54f));
            mj.ayuda = Txt(v, "Ayuda", "←/→ o A/D: mover a Pepe", 15, new Color(1f, 1f, 1f, 0.6f), TextAnchor.MiddleCenter, VAbaIzq, VAbaDer, VAba, new Vector2(0f, 6f), new Vector2(-40f, 24f));
            pm.gameObject.SetActive(false);

            return ui;
        }
    }
}
