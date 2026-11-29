using UnityEngine;
using UnityEngine.Tilemaps;

namespace PepeMan
{
    /// <summary>
    /// La colonia (laberinto). Lee el Tilemap "Obstaculos": donde hay un tile (barda, casa o parque)
    /// nadie puede pasar. Si pintas o borras tiles en el editor, cambian los caminos.
    /// </summary>
    [RequireComponent(typeof(Grid))]
    public class Colonia : MonoBehaviour
    {
        public Tilemap suelo;
        [Tooltip("Bardas, casas y parque: Pepe y los animales no pueden pasar por aquí")]
        public Tilemap obstaculos;

        Grid grid;
        BoundsInt limites;
        bool[,] solido;

        public BoundsInt Limites { get { Preparar(); return limites; } }

        void Awake() { Preparar(); }

        void Preparar()
        {
            if (solido != null) return;
            grid = GetComponent<Grid>();
            obstaculos.CompressBounds();
            limites = obstaculos.cellBounds;
            solido = new bool[limites.size.x, limites.size.y];
            for (int x = 0; x < limites.size.x; x++)
                for (int y = 0; y < limites.size.y; y++)
                    solido[x, y] = obstaculos.HasTile(new Vector3Int(limites.xMin + x, limites.yMin + y, 0));
        }

        /// <summary>Vuelve a leer los tiles (se usa cuando cada nivel arma su propia colonia).</summary>
        public void Reconstruir()
        {
            solido = null;
            Preparar();
        }

        public bool Caminable(Vector2Int c)
        {
            Preparar();
            int x = c.x - limites.xMin, y = c.y - limites.yMin;
            if (x < 0 || y < 0 || x >= limites.size.x || y >= limites.size.y) return false;
            return !solido[x, y];
        }

        public Vector3 Centro(Vector2Int c)
        {
            Preparar();
            var p = grid.GetCellCenterWorld(new Vector3Int(c.x, c.y, 0));
            p.z = 0f;
            return p;
        }

        public Vector2Int Celda(Vector3 p)
        {
            Preparar();
            var c = grid.WorldToCell(p);
            return new Vector2Int(c.x, c.y);
        }

        public void Tenir(Color c)
        {
            if (suelo != null) suelo.color = c;
            if (obstaculos != null) obstaculos.color = c;
        }
    }
}
