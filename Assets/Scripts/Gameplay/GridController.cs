using UnityEngine;

public class GridController : MonoBehaviour
{
    [SerializeField] private int rows = 5;          // lanes = filas
    [SerializeField] private int cols = 9;          // ancho del tablero
    // posición de origen (centro de la celda 0,0) y tamaño de celda
    [SerializeField] private Vector2 origin = new Vector2(-4f, -2f);
    [SerializeField] private float cellSize = 1f;
    // celdas ocupadas por plantas u objetos
    private bool[,] occupied;

    // inicializa la matriz de ocupación
    private void Awake()
    {
        occupied = new bool[rows, cols];
    }

    // validación de límites de grilla
    public bool IsInside(int r, int c) => r >= 0 && r < rows && c >= 0 && c < cols;
    // conversión de celda a posición en mundo (centro de la celda)
    public Vector3 CellToWorld(int r, int c) => new Vector3(origin.x + c * cellSize, origin.y + r * cellSize, 0f);
    // consulta y escritura de ocupación por celda
    public bool IsOccupied(int r, int c) => occupied[r, c];
    public void SetOccupied(int r, int c, bool value) => occupied[r, c] = value;

    // acceso a parámetros de la grilla
    public int Rows() => rows;
    public int Cols() => cols;
    public float CellSize() => cellSize;
    public Vector2 Origin() => origin;


    //Limpiar grilla
    public void ClearOccupied()
    {
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            occupied[r, c] = false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector3 p = new Vector3(origin.x + c * cellSize, origin.y + r * cellSize, 0f);
                Gizmos.DrawWireCube(p, new Vector3(cellSize * 0.95f, cellSize * 0.95f, 0f));
            }
        }
    }
#endif
}

