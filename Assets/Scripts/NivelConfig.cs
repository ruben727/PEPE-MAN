using UnityEngine;

namespace PepeMan
{
    /// <summary>Datos de un nivel (Assets/Datos/Niveles). Se pueden editar desde el Inspector.</summary>
    [CreateAssetMenu(fileName = "Nivel", menuName = "Pepe-Man/Nivel")]
    public class NivelConfig : ScriptableObject
    {
        [Header("Historia")]
        public string titulo = "Colonia Los Pinos";
        [TextArea(3, 6)] public string introduccion;

        [Header("Objetivo")]
        [Tooltip("Cuántas casas hay que limpiar (usa los botes con número 1..N)")]
        [Range(1, 13)] public int casas = 10;

        [Header("Minijuego de clasificación")]
        public Categoria[] categorias = { Categoria.Reciclable, Categoria.NoReciclable };
        [Tooltip("Velocidad de caída de la basura (unidades/segundo del GDD)")]
        public float velocidadCaida = 5f;
        [Range(1, 8)] public int residuosPorCasa = 4;

        [Header("Zonas especiales")]
        [Tooltip("Activa los monumentos históricos: si Pepe los pisa pierde una vida")]
        public bool zonasFragiles;
        [Tooltip("Activa los charcos tóxicos: Pepe camina más lento sobre ellos")]
        public bool zonasPeligro;

        [Header("Ambiente")]
        [Tooltip("Color con el que se tiñe la colonia en este nivel")]
        public Color tinte = Color.white;
    }
}
