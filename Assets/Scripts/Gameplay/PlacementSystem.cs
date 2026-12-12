using UnityEngine;

public enum PlantType { Defense, Resource }

public class PlacementSystem : MonoBehaviour
{   
    // referencias a grilla, economía y prefabs de plantas
    [SerializeField] private GridController grid;
    [SerializeField] private CurrencySystem currency;
    [SerializeField] private Plant defensePrefab;
    [SerializeField] private Plant resourcePrefab;
    // costes de colocación por tipo
    [SerializeField] private int defenseCost = 50;
    [SerializeField] private int resourceCost = 25;

    private PlantType current = PlantType.Defense; // tipo de torre actualmente seleccionada

    public void SelectDefense() => current = PlantType.Defense; //selecionar defensa
    public void SelectResource() => current = PlantType.Resource; //seleccionar recursos

    // lectura de input: click/touch → mundo → celda → intentar colocar
    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 w = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            w.z = 0;
            if (TryWorldToCell(w, out int r, out int c))
                TryPlace(r, c);
        }
        if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
        {
            Vector3 w = Camera.main.ScreenToWorldPoint(Input.touches[0].position);
            w.z = 0;
            if (TryWorldToCell(w, out int r, out int c))
                TryPlace(r, c);
        }
    }

    // convierte posición en mundo a índices de celda
    private bool TryWorldToCell(Vector3 world, out int r, out int c)
    {
        float cs = grid.CellSize();
        Vector2 o = grid.Origin();
        r = Mathf.FloorToInt((world.y - o.y) / cs + 0.5f);
        c = Mathf.FloorToInt((world.x - o.x) / cs + 0.5f);
        return grid.IsInside(r, c);
    }

    // valida y coloca la planta en la celda
    private void TryPlace(int r, int c)
    {
        if (!grid.IsInside(r, c) || grid.IsOccupied(r, c)) return;

        // (pendiente) limitar columnas de plantado
        // if (c > 2) return;

        Plant prefab = (current == PlantType.Defense) ? defensePrefab : resourcePrefab;
        int cost = (current == PlantType.Defense) ? defenseCost : resourceCost;
        if (!currency.TrySpend(cost)) return;

        Vector3 pos = grid.CellToWorld(r, c);
        Plant p = Instantiate(prefab, pos, Quaternion.identity);
        p.Init(r, c);
        grid.SetOccupied(r, c, true);
    }
}
