using UnityEngine;

namespace PepeMan
{
    /// <summary>
    /// Pasa la velocidad y la dirección del personaje a su Animator. El Animator usa un Blend Tree
    /// para elegir la animación (quieto, caminar de lado, de frente o de espaldas) con transiciones suaves.
    /// Solo lee el movimiento: no mueve al personaje.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AnimadorPersonaje : MonoBehaviour
    {
        [Tooltip("Segundos para suavizar el cambio de los parámetros del Blend Tree")]
        public float suavizado = 0.08f;
        [Tooltip("Velocidad (casillas por segundo) que cuenta como caminar al 100%")]
        public float velocidadReferencia = 5f;

        static readonly int ParamVelocidad = Animator.StringToHash("Velocidad");
        static readonly int ParamDirX = Animator.StringToHash("DirX");
        static readonly int ParamDirY = Animator.StringToHash("DirY");

        Animator animator;
        Vector3 ultimaPosicion;

        void Awake()
        {
            animator = GetComponent<Animator>();
            ultimaPosicion = transform.position;
        }

        void OnEnable() => ultimaPosicion = transform.position;

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || animator.runtimeAnimatorController == null) return;

            Vector2 v = (transform.position - ultimaPosicion) / dt;
            ultimaPosicion = transform.position;
            if (v.magnitude > 20f) v = Vector2.zero;   // teletransporte (reaparecer en el camión)

            float vel = Mathf.Clamp01(v.magnitude / velocidadReferencia);
            Vector2 dir = v.sqrMagnitude > 0.01f ? v.normalized * Mathf.Max(vel, 0.6f) : Vector2.zero;

            animator.SetFloat(ParamVelocidad, vel, suavizado, dt);
            animator.SetFloat(ParamDirX, dir.x, suavizado, dt);
            animator.SetFloat(ParamDirY, dir.y, suavizado, dt);
        }
    }
}
