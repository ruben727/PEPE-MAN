using UnityEngine;

namespace PepeMan
{
    /// <summary>Categorías de residuos del juego (basadas en la separación usada en México).</summary>
    public enum Categoria { Organico, Reciclable, NoReciclable, Peligroso }

    public static class Categorias
    {
        public static string Nombre(Categoria c)
        {
            switch (c)
            {
                case Categoria.Organico: return "Orgánico";
                case Categoria.Reciclable: return "Reciclable";
                case Categoria.NoReciclable: return "No reciclable";
                default: return "Peligroso";
            }
        }

        public static Color Color(Categoria c)
        {
            switch (c)
            {
                // Colores de la norma de separación de la CDMX (NADF-024)
                case Categoria.Organico: return new Color32(63, 163, 77, 255);      // verde
                case Categoria.Reciclable: return new Color32(140, 147, 157, 255);  // gris
                case Categoria.NoReciclable: return new Color32(232, 134, 46, 255); // naranja
                default: return new Color32(200, 64, 47, 255);                      // rojo (manejo especial)
            }
        }
    }
}
