using UnityEngine;

namespace PepeMan
{
    /// <summary>Bote de basura de una casa. Cuando Pepe llega aquí empieza el minijuego.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class BoteCasa : MonoBehaviour
    {
        [Tooltip("Orden del bote. Un nivel de N casas usa los botes 1..N")]
        public int numero = 1;
        public Color colorLimpio = new Color(0.55f, 1f, 0.6f);

        public bool Limpio { get; private set; }
        SpriteRenderer sr;

        public void Reiniciar()
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            Limpio = false;
            sr.color = Color.white;
        }

        public void MarcarLimpio()
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            Limpio = true;
            sr.color = colorLimpio;
        }
    }
}
