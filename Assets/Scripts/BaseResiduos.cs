using System.Collections.Generic;
using UnityEngine;

namespace PepeMan
{
    [System.Serializable]
    public class Residuo
    {
        public string nombre;
        public Categoria categoria;
        public Sprite icono;
        [TextArea(2, 4)] public string consejo;
    }

    /// <summary>Lista de todos los residuos que pueden aparecer en el minijuego.</summary>
    [CreateAssetMenu(fileName = "BaseResiduos", menuName = "Pepe-Man/Base de residuos")]
    public class BaseResiduos : ScriptableObject
    {
        public List<Residuo> residuos = new List<Residuo>();
    }
}
