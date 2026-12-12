using UnityEngine;

public class RuntimeGrid : MonoBehaviour
{
    // referencia a la grilla del juego
    [SerializeField] private GridController grid;
    [SerializeField] private float lineWidth = 0.02f; //grosor de linea
    [SerializeField] private Color lineColor = new Color(1f, 1f, 0f, 0.6f); // amarillo

    private void Start()
    {
        // busca la grilla si no fue asignada
        if (!grid) grid = FindObjectOfType<GridController>();
        int rows = grid.Rows();
        int cols = grid.Cols();
        float cs = grid.CellSize();
        Vector2 o = grid.Origin(); // centro de (0,0)

        // bordes alineados a centros
        float left   = o.x - cs * 0.5f;
        float right  = o.x + cs * (cols - 0.5f);
        float bottom = o.y - cs * 0.5f;
        float top    = o.y + cs * (rows - 0.5f);

        // dibuja horizontales
        for (int r = 0; r <= rows; r++)
        {
            float y = bottom + r * cs;
            MakeLine(new Vector3(left,  y, 0f),
                    new Vector3(right, y, 0f));
        }
        // dibuja verticales
        for (int c = 0; c <= cols; c++)
        {
            float x = left + c * cs;
            MakeLine(new Vector3(x, bottom, 0f),
                    new Vector3(x, top,    0f));
        }
    }


    private void MakeLine(Vector3 a, Vector3 b)
    {
        // crea un objeto con LineRenderer
        var go = new GameObject("GridLine");
        var lr = go.AddComponent<LineRenderer>();
        // configura posiciones de los extremos
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        // ajusta grosor, material y color
        lr.startWidth = lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lr.endColor = lineColor;
        lr.sortingLayerName = "Grid";  // (crea esta Sorting Layer si quieres)
        lr.sortingOrder = -100;        // muy por debajo de personajes
    }
}
