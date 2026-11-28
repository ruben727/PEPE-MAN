using UnityEngine;
using UnityEngine.InputSystem;

namespace PepeMan
{
    /// <summary>
    /// Movimiento de Pepe por la colonia estilo Pac-Man (flechas o WASD).
    /// Si mantienes una dirección que todavía no se puede tomar, Pepe gira en la siguiente esquina.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PepeController : MonoBehaviour
    {
        [Header("Movimiento")]
        [Tooltip("Casillas por segundo")]
        public float velocidad = 5.5f;

        [Header("Referencias")]
        public Colonia colonia;

        [HideInInspector] public float invulnerable;
        public Vector2Int Direccion => dir;

        SpriteRenderer sr;
        Vector2Int celda, destino, dir;
        float anim;

        void Awake() { sr = GetComponent<SpriteRenderer>(); }

        public void ColocarEn(Vector3 posicion)
        {
            celda = destino = colonia.Celda(posicion);
            dir = Vector2Int.zero;
            transform.position = colonia.Centro(celda);
            transform.localScale = Vector3.one;
        }

        static Vector2Int LeerEntrada()
        {
            var k = Keyboard.current;
            if (k == null) return Vector2Int.zero;
            if (k.upArrowKey.isPressed || k.wKey.isPressed) return Vector2Int.up;
            if (k.downArrowKey.isPressed || k.sKey.isPressed) return Vector2Int.down;
            if (k.leftArrowKey.isPressed || k.aKey.isPressed) return Vector2Int.left;
            if (k.rightArrowKey.isPressed || k.dKey.isPressed) return Vector2Int.right;
            return Vector2Int.zero;
        }

        void Update()
        {
            var gm = GameManager.Instancia;
            if (gm == null || gm.Estado != EstadoJuego.Jugando) { sr.enabled = true; return; }
            float dt = Time.deltaTime;

            if (invulnerable > 0f)
            {
                invulnerable -= dt;
                sr.enabled = invulnerable <= 0f || Mathf.Repeat(invulnerable, 0.2f) > 0.1f;
            }
            else sr.enabled = true;

            Vector2Int quiere = LeerEntrada();

            // Dar media vuelta es instantáneo
            if (quiere != Vector2Int.zero && dir != Vector2Int.zero && quiere == -dir)
            {
                var t = celda; celda = destino; destino = t; dir = quiere;
            }

            Vector3 pos = transform.position;
            float mover = velocidad * gm.FactorVelocidad(transform.position) * dt;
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
                Vector2Int siguiente = Vector2Int.zero;
                if (quiere != Vector2Int.zero)
                {
                    if (colonia.Caminable(celda + quiere)) siguiente = quiere;
                    else if (dir != Vector2Int.zero && colonia.Caminable(celda + dir)) siguiente = dir;
                }
                dir = siguiente;
                if (siguiente == Vector2Int.zero) break;
                destino = celda + siguiente;
            }
            transform.position = pos;

            if (dir.x != 0) sr.flipX = dir.x < 0;
            if (dir != Vector2Int.zero)
            {
                anim += dt;
                transform.localScale = new Vector3(1f, 1f + Mathf.Abs(Mathf.Sin(anim * 14f)) * 0.07f, 1f);
            }
            else transform.localScale = Vector3.one;
        }
    }
}
