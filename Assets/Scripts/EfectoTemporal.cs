using UnityEngine;

namespace PepeMan
{
    /// <summary>Efecto visual que se mueve, crece, se desvanece y se destruye (mandarina, olor del calcetín).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class EfectoTemporal : MonoBehaviour
    {
        public float duracion = 1f;
        public Vector3 velocidad = Vector3.zero;
        [Tooltip("Si es mayor que 0, el efecto crece hasta este tamaño")]
        public float crecerHasta = 0f;

        SpriteRenderer sr;
        Color colorBase;
        float vida;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            colorBase = sr.color;
            vida = duracion;
        }

        void Update()
        {
            vida -= Time.deltaTime;
            float t = 1f - vida / duracion;
            transform.position += velocidad * Time.deltaTime;
            if (crecerHasta > 0f) transform.localScale = Vector3.one * Mathf.Lerp(0.5f, crecerHasta, t);
            var c = colorBase;
            c.a = colorBase.a * Mathf.Clamp01(vida / duracion * 1.5f);
            sr.color = c;
            if (vida <= 0f) Destroy(gameObject);
        }
    }
}
