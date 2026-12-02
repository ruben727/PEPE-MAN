using UnityEngine;

namespace PepeMan
{
    /// <summary>
    /// Avisos de lo que pasa en el juego (golpes, casas limpias, calcetín, bote vaciado).
    /// El GameManager los dispara y EfectosJuego los escucha para poner temblor de cámara,
    /// partículas y post-procesado. No cambian las reglas del juego.
    /// </summary>
    public static class EventosJuego
    {
        public static event System.Action<Vector3> AlGolpearAPepe;
        public static event System.Action<Vector3> AlLimpiarCasa;
        public static event System.Action<Vector3> AlUsarCalcetin;
        public static event System.Action<Vector3> AlVaciarBote;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            AlGolpearAPepe = null;
            AlLimpiarCasa = null;
            AlUsarCalcetin = null;
            AlVaciarBote = null;
        }

        public static void Golpe(Vector3 p) => AlGolpearAPepe?.Invoke(p);
        public static void CasaLimpia(Vector3 p) => AlLimpiarCasa?.Invoke(p);
        public static void Calcetin(Vector3 p) => AlUsarCalcetin?.Invoke(p);
        public static void BoteVaciado(Vector3 p) => AlVaciarBote?.Invoke(p);
    }
}
