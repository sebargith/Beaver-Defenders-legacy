using UnityEngine;

public class DefensePlant : Plant
{
    [SerializeField] private float fireRate = 1.2f;  // cadencia de disparo en segundos
    [SerializeField] private float projectileSpeed = 6f; // velocidad del proyectil
    [SerializeField] private int damage = 1; // daño por proyectil
    private float timer; // acumulador de tiempo entre disparos


    private void Update()
    {
        // solo dispara durante el estado de juego activo
        if (GameManager.I.State != GameState.Playing) return;
        timer += Time.deltaTime; // acumula tiempo y verifica si toca disparar
        if (timer >= fireRate)
        {
            // reinicia temporizador y genera un proyectil hacia la derecha en su fila
            timer = 0f;
            Projectile.Spawn(transform.position, Vector2.right, projectileSpeed, damage, row);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawCube(transform.position, Vector3.one * 0.8f);
    }
#endif
}
