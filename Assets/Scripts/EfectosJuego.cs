using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PepeMan
{
    /// <summary>
    /// Game Feel: cámaras de Cinemachine (vista general y cámara que sigue a Pepe con límites),
    /// temblor de cámara ante golpes, partículas y viñeta roja de post-procesado.
    /// Solo agrega efectos visuales: no cambia las reglas del juego.
    /// </summary>
    public class EfectosJuego : MonoBehaviour
    {
        [Header("Referencias")]
        public GameManager gm;
        [Tooltip("Cámara que muestra toda la colonia (menús, intro de nivel, llegada del camión)")]
        public CinemachineCamera camaraGeneral;
        [Tooltip("Cámara que sigue a Pepe mientras se juega, limitada por el Confiner 2D")]
        public CinemachineCamera camaraSeguimiento;
        public CinemachineImpulseSource impulso;
        public Volume postProcesado;

        [Header("Temblor de cámara (Camera Shake)")]
        public float fuerzaGolpe = 1f;
        public float fuerzaCalcetin = 0.35f;
        public float fuerzaCasa = 0.15f;

        [Header("Partículas")]
        public ParticleSystem particulasGolpe;
        public ParticleSystem particulasCasa;
        public ParticleSystem particulasCalcetin;
        public ParticleSystem particulasVaciar;

        [Header("Viñeta roja al recibir un golpe")]
        public Color colorGolpe = new Color(0.75f, 0.05f, 0.05f);
        [Range(0f, 1f)] public float intensidadGolpe = 0.55f;
        public float duracionGolpe = 0.7f;

        Vignette vineta;
        float vinetaBase, tiempoGolpe;
        Color colorBase;

        void OnEnable()
        {
            EventosJuego.AlGolpearAPepe += Golpe;
            EventosJuego.AlLimpiarCasa += CasaLimpia;
            EventosJuego.AlUsarCalcetin += Calcetin;
            EventosJuego.AlVaciarBote += Vaciar;
        }

        void OnDisable()
        {
            EventosJuego.AlGolpearAPepe -= Golpe;
            EventosJuego.AlLimpiarCasa -= CasaLimpia;
            EventosJuego.AlUsarCalcetin -= Calcetin;
            EventosJuego.AlVaciarBote -= Vaciar;
        }

        void Start()
        {
            // "profile" crea una copia para no modificar el archivo del perfil al jugar
            if (postProcesado != null && postProcesado.profile.TryGet(out vineta))
            {
                vinetaBase = vineta.intensity.value;
                colorBase = vineta.color.value;
            }
        }

        void LateUpdate()
        {
            if (gm == null) return;

            // Cámara: se sigue a Pepe mientras se juega; en menús y pantallas se ve toda la colonia
            var e = gm.Estado;
            bool seguir = e == EstadoJuego.Jugando || e == EstadoJuego.Pausa || e == EstadoJuego.Minijuego;
            if (camaraSeguimiento != null && camaraSeguimiento.gameObject.activeSelf != seguir)
                camaraSeguimiento.gameObject.SetActive(seguir);

            if (camaraGeneral != null && gm.camara != null && gm.colonia != null)
            {
                float ancho = gm.colonia.Limites.size.x;
                var lente = camaraGeneral.Lens;
                lente.OrthographicSize = Mathf.Max(8.6f, (ancho / 2f + 0.5f) / Mathf.Max(0.5f, gm.camara.aspect));
                camaraGeneral.Lens = lente;
            }

            // Viñeta roja que se desvanece después de un golpe
            if (vineta != null && tiempoGolpe > 0f)
            {
                tiempoGolpe -= Time.deltaTime;
                float k = Mathf.Clamp01(tiempoGolpe / duracionGolpe);
                vineta.intensity.value = Mathf.Lerp(vinetaBase, intensidadGolpe, k);
                vineta.color.value = Color.Lerp(colorBase, colorGolpe, k);
            }
        }

        void Temblor(float fuerza)
        {
            if (impulso != null && fuerza > 0f) impulso.GenerateImpulseWithForce(fuerza);
        }

        static void Particulas(ParticleSystem prefab, Vector3 p)
        {
            if (prefab != null) Instantiate(prefab, new Vector3(p.x, p.y, 0f), Quaternion.identity);
        }

        void Golpe(Vector3 p)
        {
            Temblor(fuerzaGolpe);
            Particulas(particulasGolpe, p);
            tiempoGolpe = duracionGolpe;
        }

        void CasaLimpia(Vector3 p)
        {
            Temblor(fuerzaCasa);
            Particulas(particulasCasa, p + Vector3.up * 0.3f);
        }

        void Calcetin(Vector3 p)
        {
            Temblor(fuerzaCalcetin);
            Particulas(particulasCalcetin, p);
        }

        void Vaciar(Vector3 p)
        {
            Particulas(particulasVaciar, p + Vector3.up * 0.3f);
        }
    }
}
