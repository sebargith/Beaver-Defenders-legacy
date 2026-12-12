using UnityEngine;

public abstract class Plant : MonoBehaviour
{
    // posición de la planta en la grilla (fila y columna)
    protected int row, col;
    // inicializa la posición de la planta en la grilla
    public virtual void Init(int r, int c) { row = r; col = c; }
}
