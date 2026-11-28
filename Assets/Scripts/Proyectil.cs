using UnityEngine;

namespace PepeMan
{
    /// <summary>Hueso o pescado lanzado hacia un animal para distraerlo.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Proyectil : MonoBehaviour
    {
        public float tiempoVuelo = 0.35f;
        public float alturaArco = 0.8f;

        Vector3 origen;
        Enemigo objetivo;
        float t, duracionEfecto;

        public void Lanzar(Enemigo e, float duracion)
        {
            origen = transform.position;
            objetivo = e;
            duracionEfecto = duracion;
        }

        void Update()
        {
            var gm = GameManager.Instancia;
            if (gm == null || gm.Estado != EstadoJuego.Jugando) return;
            if (objetivo == null) { Destroy(gameObject); return; }

            t += Time.deltaTime / tiempoVuelo;
            float k = Mathf.Clamp01(t);
            Vector3 p = Vector3.Lerp(origen, objetivo.transform.position, k);
            p.y += Mathf.Sin(k * Mathf.PI) * alturaArco;
            transform.position = p;
            transform.Rotate(0f, 0f, 720f * Time.deltaTime);

            if (t >= 1f)
            {
                objetivo.Distraer(duracionEfecto, GetComponent<SpriteRenderer>().sprite);
                gm.sonido.Reproducir(gm.sonido.distraer);
                Destroy(gameObject);
            }
        }
    }
}
