using UnityEngine;

namespace PepeMan
{
    public enum TipoZona { Fragil, Peligro }

    /// <summary>
    /// Zona especial de la colonia (GDD niveles 4 y 5):
    /// - Frágil (monumento histórico): si Pepe la pisa, pierde una vida.
    /// - Peligro (charco tóxico): Pepe camina más lento mientras está encima.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ZonaEspecial : MonoBehaviour
    {
        public TipoZona tipo = TipoZona.Fragil;
        [Tooltip("Qué tan cerca (en casillas) debe estar Pepe para contar como dentro")]
        public float radio = 0.45f;
        [Tooltip("Solo charcos: multiplica la velocidad de Pepe")]
        [Range(0.1f, 1f)] public float factorVelocidad = 0.45f;

        SpriteRenderer sr;
        float fase;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            fase = Random.value * 10f;
        }

        public bool Contiene(Vector3 p)
        {
            Vector3 c = transform.position;
            return Mathf.Abs(p.x - c.x) < radio && Mathf.Abs(p.y - c.y) < radio;
        }

        void Update()
        {
            // Los charcos "burbujean" un poco
            if (tipo == TipoZona.Peligro)
            {
                float a = 0.8f + Mathf.Sin(Time.time * 3f + fase) * 0.15f;
                sr.color = new Color(1f, 1f, 1f, a);
            }
        }
    }
}
