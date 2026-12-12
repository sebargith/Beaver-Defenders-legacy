using UnityEngine;

public class ResourcePlant : Plant
{
    [SerializeField] private float interval = 10f;  // tiempo entre generaciones de recursos
    [SerializeField] private int amount = 10;  // cantidad de recursos por ciclo
    private float timer; // temporizador interno

    private void Update()
    {
        // solo activa durante el juego
        if (GameManager.I.State != GameState.Playing) return;
        timer += Time.deltaTime; // acumula tiempo y genera recursos al llegar al interval
        if (timer >= interval)
        {
        timer = 0f;
        ResourcePickup.Spawn(transform.position, amount); // ← antes hacía currency.Add(...)
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawCube(transform.position, Vector3.one * 0.8f);
    }
#endif
}
