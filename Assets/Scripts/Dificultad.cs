using UnityEngine;

namespace PepeMan
{
    public enum Dificultad { Bajo = 0, Intermedio = 1, Avanzado = 2 }

    /// <summary>
    /// Reglas de la dificultad elegida en el menú. No reemplaza la progresión de los niveles:
    /// cada nivel sigue siendo más difícil que el anterior, la dificultad solo sube o baja todo junto.
    /// </summary>
    public static class Dificultades
    {
        const string Clave = "pepeman_dificultad";

        public static Dificultad Actual
        {
            get => (Dificultad)Mathf.Clamp(PlayerPrefs.GetInt(Clave, (int)Dificultad.Intermedio), 0, 2);
            set { PlayerPrefs.SetInt(Clave, (int)value); PlayerPrefs.Save(); }
        }

        public static string Nombre(Dificultad d) => d == Dificultad.Bajo ? "Bajo" : d == Dificultad.Avanzado ? "Avanzado" : "Intermedio";

        public static string Descripcion(Dificultad d) =>
            d == Dificultad.Bajo ? "Menos animales, más lentos y te detectan de más cerca. La basura cae más despacio."
          : d == Dificultad.Avanzado ? "Más animales, más rápidos y te detectan desde más lejos. La basura cae más rápido."
          : "Cada nivel tal como fue diseñado.";

        public static Color ColorDe(Dificultad d) =>
            d == Dificultad.Bajo ? new Color32(92, 200, 110, 255) : d == Dificultad.Avanzado ? new Color32(232, 72, 72, 255) : new Color32(255, 196, 64, 255);

        /// <summary>Multiplica cuántos animales trae cada nivel.</summary>
        public static float FactorCantidad(Dificultad d) => d == Dificultad.Bajo ? 0.6f : d == Dificultad.Avanzado ? 1.35f : 1f;
        /// <summary>Animales extra fijos (se suman después del factor).</summary>
        public static int Extra(Dificultad d) => d == Dificultad.Avanzado ? 2 : 0;
        public static float FactorVelocidad(Dificultad d) => d == Dificultad.Bajo ? 0.82f : d == Dificultad.Avanzado ? 1.12f : 1f;
        public static float FactorRadio(Dificultad d) => d == Dificultad.Bajo ? 0.7f : d == Dificultad.Avanzado ? 1.3f : 1f;
        public static float FactorCaida(Dificultad d) => d == Dificultad.Bajo ? 0.85f : d == Dificultad.Avanzado ? 1.15f : 1f;

        /// <summary>Velocidad máxima de un animal: nunca más rápido que Pepe, para que siempre se pueda escapar.</summary>
        public const float VelocidadTope = 5.45f;
        public const int MaximoAnimales = 30;

        /// <summary>
        /// Animales del nivel según la dificultad. Se garantiza que cada nivel tenga
        /// al menos un animal más que el anterior, elija el jugador lo que elija.
        /// </summary>
        public static int Cantidad(int[] basePorNivel, int nivel, Dificultad d)
        {
            int previo = 0, n = 0;
            for (int i = 0; i <= nivel && i < basePorNivel.Length; i++)
            {
                n = Mathf.Max(1, Mathf.RoundToInt(basePorNivel[i] * FactorCantidad(d)) + Extra(d));
                if (i > 0) n = Mathf.Max(n, previo + 1);
                n = Mathf.Min(n, MaximoAnimales);
                previo = n;
            }
            return n;
        }
    }
}
