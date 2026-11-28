using UnityEngine;

namespace PepeMan
{
    /// <summary>Música y efectos de sonido (archivos en Assets/Audio).</summary>
    public class AudioManager : MonoBehaviour
    {
        public AudioSource fuenteEfectos;
        public AudioSource fuenteMusica;

        [Header("Efectos")]
        public AudioClip correcto;
        public AudioClip incorrecto;
        public AudioClip golpe;
        public AudioClip mandarina;
        public AudioClip lanzar;
        public AudioClip distraer;
        public AudioClip calcetin;
        public AudioClip nivelCompletado;
        public AudioClip gameOver;
        public AudioClip abrirBote;
        public AudioClip sinRecurso;
        public AudioClip inicio;

        [Header("Música")]
        public AudioClip musica;
        [Range(0f, 1f)] public float volumenMusica = 0.3f;

        void Start()
        {
            if (fuenteMusica != null && musica != null)
            {
                fuenteMusica.clip = musica;
                fuenteMusica.loop = true;
                fuenteMusica.volume = volumenMusica;
                fuenteMusica.Play();
            }
        }

        public void Reproducir(AudioClip c)
        {
            if (c != null && fuenteEfectos != null) fuenteEfectos.PlayOneShot(c);
        }
    }
}
