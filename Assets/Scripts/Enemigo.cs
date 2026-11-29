using System.Collections.Generic;
using UnityEngine;

namespace PepeMan
{
    public enum TipoEnemigo { Bobtail, Rottweiler, Gato }

    /// <summary>
    /// Perros y gatos: patrullan las calles y persiguen a Pepe cuando está cerca.
    /// Los gatos se adelantan a hacia donde va Pepe y pueden dar media vuelta de golpe.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Enemigo : MonoBehaviour
    {
        [Header("Configuración")]
        public TipoEnemigo tipo = TipoEnemigo.Bobtail;
        [Tooltip("Casillas por segundo")]
        public float velocidad = 3f;
        [Tooltip("A cuántas casillas de distancia empieza a perseguir a Pepe")]
        public float radioPersecucion = 5f;

        [Header("Referencias")]
        public PepeController pepe;
        public Colonia colonia;
        [Tooltip("Ícono que aparece arriba del animal (hueso, pescado o Zzz)")]
        public SpriteRenderer icono;
        public Sprite spriteDormido;

        public bool EsPerro => tipo != TipoEnemigo.Gato;
        public bool Inofensivo => distraido > 0f || dormido > 0f;

        static readonly Vector2Int[] Direcciones = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        SpriteRenderer sr;
        Vector3 posicionInicial;
        bool listo;
        Vector2Int celda, destino, dir;
        float distraido, dormido, anim;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            posicionInicial = transform.position;
            listo = true;
            Reiniciar();
        }

        public void Reiniciar()
        {
            if (!listo) return;
            distraido = dormido = 0f;
            transform.position = posicionInicial;
            celda = destino = colonia.Celda(posicionInicial);
            dir = Vector2Int.zero;
            Despertar();
        }

        /// <summary>Cambia el lugar donde aparece el animal (cada colonia tiene sus propios puntos).</summary>
        public void FijarInicio(Vector3 posicion)
        {
            if (!listo) Awake();
            posicionInicial = posicion;
            Reiniciar();
        }

        public void Distraer(float segundos, Sprite s)
        {
            if (dormido > 0f) return;
            distraido = segundos;
            icono.sprite = s;
            icono.enabled = true;
        }

        public void Dormir(float segundos)
        {
            dormido = segundos;
            distraido = 0f;
            icono.sprite = spriteDormido;
            icono.enabled = true;
            sr.color = new Color(0.65f, 0.7f, 0.95f);
        }

        void Despertar()
        {
            if (icono != null)
            {
                icono.enabled = false;
                icono.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            }
            if (sr != null) sr.color = Color.white;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        void Update()
        {
            var gm = GameManager.Instancia;
            if (gm == null || gm.Estado != EstadoJuego.Jugando) return;
            float dt = Time.deltaTime;
            anim += dt;

            if (dormido > 0f)
            {
                dormido -= dt;
                icono.transform.localPosition = new Vector3(0.25f, 0.7f + Mathf.Sin(anim * 3f) * 0.12f, 0f);
                if (dormido <= 0f) Despertar();
                return;
            }
            if (distraido > 0f)
            {
                distraido -= dt;
                transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(anim * 20f) * 6f);
                if (distraido <= 0f) Despertar();
                return;
            }

            Mover(dt);
            transform.localScale = new Vector3(1f, 1f + Mathf.Abs(Mathf.Sin(anim * 12f)) * 0.06f, 1f);
        }

        void Mover(float dt)
        {
            float mover = velocidad * dt;
            Vector3 pos = transform.position;
            int guardia = 0;
            while (mover > 0f && guardia++ < 4)
            {
                Vector3 objetivo = colonia.Centro(destino);
                float d = Vector3.Distance(pos, objetivo);
                if (d > 1e-4f)
                {
                    float paso = Mathf.Min(d, mover);
                    pos = Vector3.MoveTowards(pos, objetivo, paso);
                    mover -= paso;
                    if (paso < d) break;
                }
                celda = destino;
                dir = ElegirDireccion();
                destino = celda + dir;
                if (dir == Vector2Int.zero) break;
            }
            transform.position = pos;
            if (dir.x != 0) sr.flipX = dir.x < 0;
        }

        Vector2Int ElegirDireccion()
        {
            var opciones = new List<Vector2Int>(4);
            foreach (var d in Direcciones)
                if (colonia.Caminable(celda + d) && (dir == Vector2Int.zero || d != -dir)) opciones.Add(d);
            if (opciones.Count == 0) return -dir;

            Vector2 pp = pepe.transform.position;
            Vector2 aqui = colonia.Centro(celda);
            bool perseguir = Vector2.Distance(pp, aqui) <= radioPersecucion && pepe.invulnerable <= 0f;

            if (perseguir)
            {
                Vector2 meta = pp;
                if (tipo == TipoEnemigo.Gato)
                {
                    meta += (Vector2)pepe.Direccion * 2f;
                    if (dir != Vector2Int.zero && colonia.Caminable(celda - dir)) opciones.Add(-dir);
                }
                float azar = tipo == TipoEnemigo.Bobtail ? 0.25f : 0.1f;
                if (Random.value > azar)
                {
                    Vector2Int mejor = opciones[0];
                    float mejorD = float.MaxValue;
                    foreach (var o in opciones)
                    {
                        float d = (meta - (Vector2)colonia.Centro(celda + o)).sqrMagnitude;
                        if (d < mejorD) { mejorD = d; mejor = o; }
                    }
                    return mejor;
                }
            }

            if (opciones.Contains(dir) && Random.value < 0.6f) return dir;
            return opciones[Random.Range(0, opciones.Count)];
        }
    }
}
