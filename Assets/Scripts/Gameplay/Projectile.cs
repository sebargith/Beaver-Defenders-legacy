using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{   
    // pool de proyectiles reutilizables
    private static readonly List<Projectile> pool = new();

    // sprite en caché para no recargar en cada creación
    private static Sprite cachedSprite;
    // permite asignar un sprite por defecto desde fuera
    public static void SetDefaultSprite(Sprite s) => cachedSprite = s; // opcional (ver alternativa abajo)

    public static void Spawn(Vector3 pos, Vector2 dir, float speed, int dmg, int lane)
    {
        Projectile p = GetOrCreate();
        p.transform.position = pos;
        p.dir = dir.normalized;
        p.speed = speed;
        p.damage = dmg;
        p.lane = lane;
        p.active = true;
        p.gameObject.SetActive(true);
    }
    
    private static Projectile GetOrCreate()
    {
        // devuelve uno inactivo del pool si existe
        foreach (var p in pool) if (!p.active) return p;

        var go = new GameObject("Projectile");
        var pr = go.AddComponent<Projectile>();

        // asegura un SpriteRenderer para visualizar el proyectil
        var sr = go.AddComponent<SpriteRenderer>();

        // carga el sprite una sola vez si no fue asignado
        if (cachedSprite == null)
            cachedSprite = Resources.Load<Sprite>("Placeholders/pina");
        sr.sprite = cachedSprite;


        // capa por defecto al crear
        sr.sortingLayerName = "Characters";
        sr.sortingOrder = 10;



        // Tamaño del proyectil
        go.transform.localScale = new Vector3(0.25f, 0.25f, 1f);

        pool.Add(pr);
        return pr;
    }

    // dirección, velocidad, daño, carril y estado
    private Vector2 dir;
    private float speed;
    private int damage;
    private int lane;
    private bool active;

    private void Update()
    {
        if (!active || GameManager.I.State != GameState.Playing) return;
        // mover proyectil
        transform.position += (Vector3)(dir * speed * Time.deltaTime);
        // colisión simple por distancia en el mismo carril
        var enemies = Enemy.All;
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            var e = enemies[i];
            if (e.Lane == lane && Vector2.Distance(transform.position, e.transform.position) < 0.4f)
            {
                e.TakeDamage(damage);
                Despawn();
                return;
            }
        }
        if (transform.position.x > 100f) Despawn(); // si sale de rango, desactivar
    }

    private void Despawn()
    {
        // marcar como inactivo y ocultar
        active = false;
        gameObject.SetActive(false);
    }

    // destruir todos los proyectiles del pool
    public static void ClearPool()
    {
        foreach (var p in pool)
            if (p != null) Destroy(p.gameObject);
        pool.Clear();
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.15f);
    }
#endif
}
