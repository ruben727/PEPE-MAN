using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PepeMan.Herramientas
{
    /// <summary>
    /// Menú "Pepe-Man > Agregar Game Feel".
    /// Agrega a la escena actual (sin borrar nada): Cinemachine con Confiner 2D y Camera Shake,
    /// post-procesado (Volume), partículas y animaciones con Blend Trees.
    /// Se puede volver a ejecutar: reemplaza solo lo que esta herramienta creó.
    /// </summary>
    public static class HerramientaGameFeel
    {
        const string Escena = "Assets/Scenes/PepeMan.unity";
        const string Anim = "Assets/Animaciones";
        const string Part = "Assets/Prefabs/Particulas";
        const string Mat = "Assets/Materiales";

        [MenuItem("Pepe-Man/Agregar Game Feel (Cinemachine, partículas, post-procesado, animaciones)", priority = 20)]
        public static void Agregar()
        {
            if (!EditorUtility.DisplayDialog("Pepe-Man",
                    "Se agregarán a la escena PepeMan: cámaras de Cinemachine, temblor de cámara, post-procesado, partículas y animaciones con Blend Trees.\n\nNo se borra nada de la escena.",
                    "Agregar", "Cancelar"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            try
            {
                foreach (var c in new[] { Anim + "/Pepe", Anim + "/Animales", Part, Mat, "Assets/Sprites/Animaciones" }) Carpeta(c);

                EditorUtility.DisplayProgressBar("Pepe-Man", "Animaciones y Blend Trees", 0.1f);
                var controles = CrearAnimaciones();

                EditorUtility.DisplayProgressBar("Pepe-Man", "Partículas", 0.4f);
                var particulas = CrearParticulas();
                ActualizarPrefabs(controles, particulas);

                EditorUtility.DisplayProgressBar("Pepe-Man", "Cámaras, post-procesado y escena", 0.7f);
                AssetDatabase.ImportAsset("Assets/Prefabs", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
                // La escena se abre después de crear los assets para que tome las referencias nuevas
                var escena = EditorSceneManager.OpenScene(Escena, OpenSceneMode.Single);
                ArmarEscena(controles, particulas);

                EditorSceneManager.MarkSceneDirty(escena);
                EditorSceneManager.SaveScene(escena);
                AssetDatabase.SaveAssets();
            }
            finally { EditorUtility.ClearProgressBar(); }
            Debug.Log("Pepe-Man: Game Feel agregado (Cinemachine, partículas, post-procesado y animaciones).");
        }

        static void Carpeta(string ruta)
        {
            if (AssetDatabase.IsValidFolder(ruta)) return;
            int i = ruta.LastIndexOf('/');
            Carpeta(ruta.Substring(0, i));
            AssetDatabase.CreateFolder(ruta.Substring(0, i), ruta.Substring(i + 1));
        }

        // ================================================================== Sprites de animación

        static Dictionary<char, Color> Pal(params string[] e)
        {
            var d = new Dictionary<char, Color>();
            foreach (var s in e) d[s[0]] = PixelArt.Hex(s.Substring(2));
            return d;
        }

        static Sprite Guardar(Texture2D tex, string ruta, float ppu)
        {
            File.WriteAllBytes(ruta, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(ruta);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            var aj = new TextureImporterSettings();
            ti.ReadTextureSettings(aj);
            aj.spriteMeshType = SpriteMeshType.FullRect;
            aj.spriteAlignment = (int)SpriteAlignment.Center;
            ti.SetTextureSettings(aj);
            ti.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        }

        static Sprite Cargar(string ruta) => AssetDatabase.LoadAssetAtPath<Sprite>(ruta);

        static Sprite Frame(string nombre, string[] filas, Dictionary<char, Color> pal, float ppu) =>
            Guardar(PixelArt.Desde(filas, pal), "Assets/Sprites/Animaciones/" + nombre + ".png", ppu);

        // ================================================================== Animaciones y Blend Trees

        class Controles
        {
            public AnimatorController pepe, bobtail;
            public AnimatorOverrideController rottweiler, gatoCafe, gatoNegro;
            public Sprite spriteGatoNegro;
        }

        static AnimationClip Clip(string ruta, float fps, params Sprite[] cuadros)
        {
            AssetDatabase.DeleteAsset(ruta);
            var clip = new AnimationClip { frameRate = fps };
            var enlace = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var claves = new List<ObjectReferenceKeyframe>();
            for (int i = 0; i < cuadros.Length; i++) claves.Add(new ObjectReferenceKeyframe { time = i / fps, value = cuadros[i] });
            claves.Add(new ObjectReferenceKeyframe { time = cuadros.Length / fps, value = cuadros[0] });
            AnimationUtility.SetObjectReferenceCurve(clip, enlace, claves.ToArray());
            var ajustes = AnimationUtility.GetAnimationClipSettings(clip);
            ajustes.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, ajustes);
            AssetDatabase.CreateAsset(clip, ruta);
            return clip;
        }

        static AnimatorController NuevoControlador(string ruta)
        {
            AssetDatabase.DeleteAsset(ruta);
            var c = AnimatorController.CreateAnimatorControllerAtPath(ruta);
            c.AddParameter("Velocidad", AnimatorControllerParameterType.Float);
            c.AddParameter("DirX", AnimatorControllerParameterType.Float);
            c.AddParameter("DirY", AnimatorControllerParameterType.Float);
            return c;
        }

        static Controles CrearAnimaciones()
        {
            var r = new Controles();

            // ---- Pepe: lado, frente y espalda (2 cuadros caminando)
            var palPepe = Pal("h=#3B2416", "s=#C98A5A", "k=#111111", "o=#FF7A1A", "y=#F2E94E", "g=#2E8B57", "G=#1F5E3B", "b=#2B2B3A");
            float ppuPepe = Cargar("Assets/Sprites/Personajes/Pepe.png").pixelsPerUnit;
            string[] cuerpoLado =
            {
                "....hhhh....", "...hhhhhh...", "...hsssks...", "...sssssss..", "....ssss....",
                ".gGoooooo...", ".gGoyyyyo...", ".gGoooooos..", ".gGoooooo...",
            };
            string[] cuerpoFrente =
            {
                "....hhhh....", "...hhhhhh...", "...skssks...", "...ssssss...", "....ssss....",
                "..oooooooo..", "..oyyyyyyo..", ".soooooooos.", "..oooooooo..",
            };
            string[] cuerpoEspalda =
            {
                "....hhhh....", "...hhhhhh...", "...hhhhhh...", "...shhhhs...", "....ssss....",
                "..gGGGGGGg..", "..gGGGGGGg..", ".sgGGGGGGgs.", "..oyyyyyyo..",
            };
            string[] piesA = { "...bb..bb...", "..kkk..kkk.." };
            string[] piesB = { "....bbbb....", "...kkkkk...." };
            string[] Une(string[] a, string[] b) { var l = new List<string>(a); l.AddRange(b); return l.ToArray(); }

            var ladoA = Frame("Pepe_Lado_1", Une(cuerpoLado, piesA), palPepe, ppuPepe);
            var ladoB = Frame("Pepe_Lado_2", Une(cuerpoLado, piesB), palPepe, ppuPepe);
            var frenteA = Frame("Pepe_Frente_1", Une(cuerpoFrente, piesA), palPepe, ppuPepe);
            var frenteB = Frame("Pepe_Frente_2", Une(cuerpoFrente, piesB), palPepe, ppuPepe);
            var espaldaA = Frame("Pepe_Espalda_1", Une(cuerpoEspalda, piesA), palPepe, ppuPepe);
            var espaldaB = Frame("Pepe_Espalda_2", Une(cuerpoEspalda, piesB), palPepe, ppuPepe);

            string P = Anim + "/Pepe/";
            var quieto = Clip(P + "Pepe_Quieto.anim", 1f, ladoA);
            var lado = Clip(P + "Pepe_Camina_Lado.anim", 8f, ladoA, ladoB);
            var frente = Clip(P + "Pepe_Camina_Frente.anim", 8f, frenteA, frenteB);
            var espalda = Clip(P + "Pepe_Camina_Espalda.anim", 8f, espaldaA, espaldaB);

            r.pepe = NuevoControlador(P + "Pepe.controller");
            var estado = r.pepe.CreateBlendTreeInController("Movimiento", out BlendTree arbol, 0);
            arbol.blendType = BlendTreeType.FreeformDirectional2D;
            arbol.blendParameter = "DirX";
            arbol.blendParameterY = "DirY";
            arbol.AddChild(quieto, Vector2.zero);
            arbol.AddChild(lado, new Vector2(1f, 0f));
            arbol.AddChild(lado, new Vector2(-1f, 0f));
            arbol.AddChild(espalda, new Vector2(0f, 1f));
            arbol.AddChild(frente, new Vector2(0f, -1f));

            // ---- Animales: Blend Tree 1D por velocidad (quieto / caminando)
            string A = Anim + "/Animales/";
            string[] perroCuerpo = { ".........WW.", "........WWWW", "g.......WkWk", "gWWWWWWWWWW.", ".WWWWWWWWg..", ".WgWWWWgW..." };
            string[] perroPatasA = { ".W.W..W.W...", ".k.k..k.k..." };
            string[] perroPatasB = { "W..W.W..W...", "k..k.k..k..." };
            string[] gatoCuerpo = { ".......C.C", ".......CCC", "c......CeC", ".c.....CCC", "..CCCCCCC.", "..CcCCcCC." };
            string[] gatoPatasA = { "..C.C.C.C." };
            string[] gatoPatasB = { ".C..C.C..C" };

            AnimationClip[] Animal(string nombre, string[] cuerpo, string[] pa, string[] pb, Dictionary<char, Color> pal, string original)
            {
                float ppu = Cargar(original).pixelsPerUnit;
                var a = Frame(nombre + "_1", Une(cuerpo, pa), pal, ppu);
                var b = Frame(nombre + "_2", Une(cuerpo, pb), pal, ppu);
                return new[] { Clip(A + nombre + "_Quieto.anim", 1f, a), Clip(A + nombre + "_Camina.anim", 8f, a, b) };
            }

            var bob = Animal("Bobtail", perroCuerpo, perroPatasA, perroPatasB, Pal("W=#E6E6E6", "g=#9A9AA8", "k=#111111"), "Assets/Sprites/Personajes/Perro_Bobtail.png");
            var rot = Animal("Rottweiler", perroCuerpo, perroPatasA, perroPatasB, Pal("W=#26262B", "g=#9B6A35", "k=#D9A54A"), "Assets/Sprites/Personajes/Perro_Rottweiler.png");
            var gc = Animal("Gato_Cafe", gatoCuerpo, gatoPatasA, gatoPatasB, Pal("C=#C8964F", "c=#8A5A2C", "e=#2A2A2A"), "Assets/Sprites/Personajes/Gato_Cafe.png");
            var gn = Animal("Gato_Negro", gatoCuerpo, gatoPatasA, gatoPatasB, Pal("C=#2A2A2E", "c=#55555E", "e=#B8E04A"), "Assets/Sprites/Personajes/Gato_Negro.png");
            r.spriteGatoNegro = Cargar("Assets/Sprites/Personajes/Gato_Negro.png");

            r.bobtail = NuevoControlador(A + "Animal.controller");
            r.bobtail.CreateBlendTreeInController("Movimiento", out BlendTree arbolAnimal, 0);
            arbolAnimal.blendType = BlendTreeType.Simple1D;
            arbolAnimal.blendParameter = "Velocidad";
            arbolAnimal.useAutomaticThresholds = false;
            arbolAnimal.AddChild(bob[0], 0f);
            arbolAnimal.AddChild(bob[1], 0.3f);

            AnimatorOverrideController Variante(string nombre, AnimationClip[] clips)
            {
                string ruta = A + nombre + ".overrideController";
                AssetDatabase.DeleteAsset(ruta);
                var o = new AnimatorOverrideController(r.bobtail);
                o[bob[0]] = clips[0];
                o[bob[1]] = clips[1];
                AssetDatabase.CreateAsset(o, ruta);
                return o;
            }
            r.rottweiler = Variante("Rottweiler", rot);
            r.gatoCafe = Variante("Gato_Cafe", gc);
            r.gatoNegro = Variante("Gato_Negro", gn);
            AssetDatabase.SaveAssets();
            return r;
        }

        // ================================================================== Partículas

        class Particulas { public ParticleSystem golpe, casa, calcetin, vaciar; public Material suave, pixel; }

        static Material CrearMaterial(string nombre, Texture tex)
        {
            string ruta = Mat + "/" + nombre + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                AssetDatabase.CreateAsset(m, ruta);
            }
            m.mainTexture = tex;
            EditorUtility.SetDirty(m);
            return m;
        }

        static Gradient Desvanecer(Color a, Color b)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(a, 0f), new GradientColorKey(b, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
            return g;
        }

        static ParticleSystem Configurar(GameObject go, Material mat, int orden, float vidaMin, float vidaMax, float velMin, float velMax,
                                         float tamMin, float tamMax, Color c1, Color c2, float gravedad, float radio)
        {
            var ps = go.GetComponent<ParticleSystem>();
            if (ps == null) ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 1f;
            main.loop = false;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(vidaMin, vidaMax);
            main.startSpeed = new ParticleSystem.MinMaxCurve(velMin, velMax);
            main.startSize = new ParticleSystem.MinMaxCurve(tamMin, tamMax);
            main.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
            main.gravityModifier = gravedad;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 200;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var forma = ps.shape;
            forma.enabled = true;
            forma.shapeType = ParticleSystemShapeType.Circle;
            forma.radius = radio;
            forma.rotation = Vector3.zero;
            var color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(Desvanecer(Color.white, Color.white));
            var tam = ps.sizeOverLifetime;
            tam.enabled = true;
            tam.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = mat;
            rend.sortingOrder = orden;
            rend.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        static void Rafaga(ParticleSystem ps, int cantidad)
        {
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.rateOverDistance = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)cantidad) });
        }

        static ParticleSystem PrefabParticulas(string nombre, System.Action<GameObject> armar)
        {
            var go = new GameObject(nombre);
            armar(go);
            var p = PrefabUtility.SaveAsPrefabAsset(go, Part + "/" + nombre + ".prefab");
            Object.DestroyImmediate(go);
            return p.GetComponent<ParticleSystem>();
        }

        static Particulas CrearParticulas()
        {
            var r = new Particulas();
            var texPixel = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var blanco = new Color[16];
            for (int i = 0; i < 16; i++) blanco[i] = Color.white;
            texPixel.SetPixels(blanco);
            texPixel.Apply();
            var pixel = Guardar(texPixel, "Assets/Sprites/Animaciones/Particula_Pixel.png", 4f);
            var suave = Cargar("Assets/Sprites/Objetos/Luz_Farola.png");
            r.pixel = CrearMaterial("Particula_Pixel", pixel.texture);
            r.suave = CrearMaterial("Particula_Suave", suave != null ? suave.texture : pixel.texture);

            r.golpe = PrefabParticulas("Particulas_Golpe", go =>
            {
                var ps = Configurar(go, r.pixel, 11, 0.35f, 0.6f, 3f, 6f, 0.12f, 0.22f, new Color(1f, 0.95f, 0.5f), new Color(1f, 0.4f, 0.3f), 0f, 0.1f);
                Rafaga(ps, 24);
            });
            r.casa = PrefabParticulas("Particulas_Casa_Limpia", go =>
            {
                var ps = Configurar(go, r.pixel, 11, 0.8f, 1.3f, 2.5f, 4.5f, 0.1f, 0.18f, new Color(0.35f, 0.85f, 0.4f), new Color(1f, 0.6f, 0.15f), 0.6f, 0.2f);
                Rafaga(ps, 40);
            });
            r.calcetin = PrefabParticulas("Particulas_Calcetin", go =>
            {
                var ps = Configurar(go, r.suave, 8, 0.8f, 1.4f, 2f, 5f, 0.6f, 1.2f, new Color(0.55f, 0.85f, 0.25f, 0.8f), new Color(0.75f, 0.9f, 0.3f, 0.6f), -0.05f, 0.4f);
                Rafaga(ps, 45);
            });
            r.vaciar = PrefabParticulas("Particulas_Bote_Vaciado", go =>
            {
                var ps = Configurar(go, r.pixel, 11, 0.6f, 1f, 1.5f, 3.5f, 0.08f, 0.16f, new Color(1f, 0.95f, 0.6f), new Color(0.5f, 1f, 0.6f), -0.4f, 0.3f);
                Rafaga(ps, 30);
            });
            return r;
        }

        static void Estela(GameObject padre, string nombre, Material mat, Color color, float tam, float porDistancia, int orden, Vector3 pos)
        {
            var viejo = padre.transform.Find(nombre);
            if (viejo != null) Object.DestroyImmediate(viejo.gameObject);
            var go = new GameObject(nombre);
            go.transform.SetParent(padre.transform, false);
            go.transform.localPosition = pos;
            var ps = Configurar(go, mat, orden, 0.3f, 0.5f, 0.1f, 0.4f, tam * 0.7f, tam, color, color, 0f, 0.05f);
            var main = ps.main;
            main.loop = true;
            main.stopAction = ParticleSystemStopAction.None;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.rateOverDistance = porDistancia;
            em.SetBursts(new ParticleSystem.Burst[0]);
        }

        // ================================================================== Prefabs

        static void EditarPrefab(string ruta, System.Action<GameObject> cambio)
        {
            var raiz = PrefabUtility.LoadPrefabContents(ruta);
            cambio(raiz);
            PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
            PrefabUtility.UnloadPrefabContents(raiz);
        }

        static void AgregarAnimador(GameObject go, RuntimeAnimatorController control)
        {
            var an = go.GetComponent<Animator>();
            if (an == null) an = go.AddComponent<Animator>();
            an.runtimeAnimatorController = control;
            an.applyRootMotion = false;
            an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            if (go.GetComponent<AnimadorPersonaje>() == null) go.AddComponent<AnimadorPersonaje>();
        }

        static void ActualizarPrefabs(Controles c, Particulas p)
        {
            EditarPrefab("Assets/Prefabs/Pepe.prefab", go =>
            {
                AgregarAnimador(go, c.pepe);
                Estela(go, "Polvo al caminar", p.suave, new Color(0.75f, 0.7f, 0.6f, 0.45f), 0.35f, 3f, 6, new Vector3(0f, -0.4f, 0f));
            });
            EditarPrefab("Assets/Prefabs/Perro_Bobtail.prefab", go => AgregarAnimador(go, c.bobtail));
            EditarPrefab("Assets/Prefabs/Perro_Rottweiler.prefab", go => AgregarAnimador(go, c.rottweiler));
            EditarPrefab("Assets/Prefabs/Gato.prefab", go => AgregarAnimador(go, c.gatoCafe));
            EditarPrefab("Assets/Prefabs/Hueso.prefab", go => Estela(go, "Estela", p.pixel, new Color(1f, 1f, 0.9f, 0.8f), 0.12f, 10f, 7, Vector3.zero));
            EditarPrefab("Assets/Prefabs/Pescado.prefab", go => Estela(go, "Estela", p.pixel, new Color(0.7f, 0.85f, 1f, 0.8f), 0.12f, 10f, 7, Vector3.zero));
        }

        // ================================================================== Escena

        static void Quitar(string nombre)
        {
            var go = GameObject.Find(nombre);
            if (go != null) Object.DestroyImmediate(go);
        }

        static VolumeProfile CrearPerfil()
        {
            const string ruta = "Assets/Settings/PepeMan_PostProcesado.asset";
            AssetDatabase.DeleteAsset(ruta);
            var perfil = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(perfil, ruta);

            var bloom = perfil.Add<Bloom>(true);
            bloom.threshold.value = 0.8f;
            bloom.intensity.value = 0.9f;
            bloom.scatter.value = 0.6f;

            var vineta = perfil.Add<Vignette>(true);
            vineta.intensity.value = 0.28f;
            vineta.smoothness.value = 0.45f;
            vineta.color.value = Color.black;

            var color = perfil.Add<ColorAdjustments>(true);
            color.contrast.value = 8f;
            color.saturation.value = 10f;

            foreach (var comp in perfil.components)
            {
                comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(comp, perfil);
            }
            EditorUtility.SetDirty(perfil);
            AssetDatabase.SaveAssets();
            return perfil;
        }

        static void ArmarEscena(Controles c, Particulas p)
        {
            var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
            if (gm == null) throw new System.Exception("No se encontró el GameManager en la escena PepeMan.");

            foreach (var n in new[] { "Camaras Cinemachine", "Post Procesado", "Game Feel" }) Quitar(n);

            // --- Gato negro: usa su propia variante de animación
            foreach (var e in Object.FindObjectsByType<Enemigo>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var sr = e.GetComponent<SpriteRenderer>();
                var an = e.GetComponent<Animator>();
                if (an == null) continue;
                if (e.tipo == TipoEnemigo.Gato && sr != null && sr.sprite == c.spriteGatoNegro)
                {
                    an.runtimeAnimatorController = c.gatoNegro;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(an);
                }
            }

            // --- Cámara principal: Cinemachine Brain + post-procesado
            var cam = gm.camara;
            var brain = cam.GetComponent<CinemachineBrain>();
            if (brain == null) brain = cam.gameObject.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.8f);
            brain.LensModeOverride.Enabled = true;
            brain.LensModeOverride.DefaultMode = LensSettings.OverrideModes.Orthographic;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            // --- Cámaras virtuales
            var raiz = new GameObject("Camaras Cinemachine").transform;
            var limites = new GameObject("Limites de la camara (Confiner 2D)");
            limites.transform.SetParent(raiz, false);
            var poli = limites.AddComponent<PolygonCollider2D>();
            poli.isTrigger = true;
            poli.points = new[] { new Vector2(-0.5f, -1.0f), new Vector2(22.5f, -1.0f), new Vector2(22.5f, 16.2f), new Vector2(-0.5f, 16.2f) };

            var general = new GameObject("CM Vista General").AddComponent<CinemachineCamera>();
            general.transform.SetParent(raiz, false);
            general.transform.position = new Vector3(11f, 7.6f, -10f);
            var lente = LensSettings.Default;
            lente.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lente.OrthographicSize = 8.6f;
            general.Lens = lente;
            general.gameObject.AddComponent<CinemachineImpulseListener>();

            var sigue = new GameObject("CM Sigue a Pepe").AddComponent<CinemachineCamera>();
            sigue.transform.SetParent(raiz, false);
            sigue.transform.position = new Vector3(11f, 7.6f, -10f);
            var lente2 = LensSettings.Default;
            lente2.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lente2.OrthographicSize = 7f;   // casi todo el mapa visible: se mueve un poco para seguir a Pepe
            sigue.Lens = lente2;
            sigue.Follow = gm.pepe.transform;
            var composer = sigue.gameObject.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 10f;
            composer.Damping = new Vector3(0.6f, 0.6f, 0f);
            var confiner = sigue.gameObject.AddComponent<CinemachineConfiner2D>();
            confiner.BoundingShape2D = poli;
            confiner.Damping = 0.3f;
            sigue.gameObject.AddComponent<CinemachineImpulseListener>();
            sigue.gameObject.SetActive(false);

            // --- Post-procesado global
            var vol = new GameObject("Post Procesado").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 1f;
            vol.sharedProfile = CrearPerfil();

            // --- Game Feel (temblor de cámara y partículas)
            var gf = new GameObject("Game Feel");
            var impulso = gf.AddComponent<CinemachineImpulseSource>();
            impulso.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            impulso.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Explosion;
            impulso.ImpulseDefinition.ImpulseDuration = 0.35f;
            impulso.DefaultVelocity = new Vector3(0.35f, 0.35f, 0f);

            var ef = gf.AddComponent<EfectosJuego>();
            ef.gm = gm;
            ef.camaraGeneral = general;
            ef.camaraSeguimiento = sigue;
            ef.impulso = impulso;
            ef.postProcesado = vol;
            ef.particulasGolpe = p.golpe;
            ef.particulasCasa = p.casa;
            ef.particulasCalcetin = p.calcetin;
            ef.particulasVaciar = p.vaciar;

            Selection.activeGameObject = gf;
        }
    }
}
