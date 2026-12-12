using System.Collections.Generic;
using UnityEngine;

public class ResourcePickup : MonoBehaviour
{
    // Pool estático para evitar allocs/Destroy en runtime
    private static readonly List<ResourcePickup> pool = new();
    private static CurrencySystem currency;   // cache del sistema de recursos
    private static Sprite pickupSprite;       // cache del sprite (Resources/spr_Seed)

    [SerializeField] private int amount = 10;        // cuánto otorga al recoger
    [SerializeField] private float lifetime = 20f;    // segundos antes de expirar
    [SerializeField] private float collectRadius = 1.1f; // radio de cobro (auto) alrededor del héroe
    [SerializeField] private float bobAmp = 0.07f, bobFreq = 3f; // “bob” vertical para visibilidad

    // “imán” hacia el héroe cuando está cerca
    [SerializeField] private float magnetRadius = 1.5f; // radio de atracción
    [SerializeField] private float magnetSpeed  = 4f;   // velocidad al acercarse

    private float t;           // tiempo interno
    private Vector3 basePos;   // posición base para el bob
    private bool active;

    /// <summary>
    /// Spawnea (o reutiliza) un pickup en 'pos' con la cantidad 'amount'.
    /// </summary>
    public static void Spawn(Vector3 pos, int amount)
    {
        var p = GetOrCreate();
        if (!currency) currency = FindObjectOfType<CurrencySystem>();
        if (!pickupSprite) pickupSprite = Resources.Load<Sprite>("Placeholders/Semilla"); // Assets/Resources/spr_Seed.png

        // pequeña aleatoriedad de aparición
        Vector2 j = Random.insideUnitCircle * 0.90f; // radio 
        p.transform.position = pos + new Vector3(j.x, j.y, 0f);
        p.basePos = p.transform.position; // ← deja esta línea tal cual, después del nuevo set

        p.basePos = p.transform.position;
        p.amount = amount;
        p.t = 0f;
        p.active = true;
        p.gameObject.SetActive(true);

        // SpriteRenderer (una sola vez por instancia)
        var sr = p.GetComponent<SpriteRenderer>();
        if (!sr) sr = p.gameObject.AddComponent<SpriteRenderer>();
        if (pickupSprite) sr.sprite = pickupSprite;

        // ⬇️ aquí pones Characters
        sr.sortingLayerName = "Characters";
        sr.sortingOrder = 9; // justo debajo de proyectiles si quieres




        // escala pensada para PPU=300 (ajusta a gusto)
        p.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
    }

    private static ResourcePickup GetOrCreate()
    {
        for (int i = 0; i < pool.Count; i++)
            if (!pool[i].active) return pool[i];

        var go = new GameObject("ResourcePickup");
        var rp = go.AddComponent<ResourcePickup>();
        pool.Add(rp);
        return rp;
    }

    private void Update()
    {
        if (!active || GameManager.I.State != GameState.Playing) return;

        t += Time.deltaTime;

        var hero = HeroController.I;
        if (hero)
        {
            Vector3 hp = hero.transform.position;
            Vector3 pos = transform.position;
            float sqr = (hp - pos).sqrMagnitude;

            // 1) Cobro si está suficientemente cerca
            if (sqr <= collectRadius * collectRadius)
            {
                Collect();
                return;
            }

            // 2) Atracción si está dentro del radio de imán
            if (sqr <= magnetRadius * magnetRadius)
            {
                transform.position = Vector3.MoveTowards(pos, hp, magnetSpeed * Time.deltaTime);
            }
            else
            {
                // 3) Bob vertical si está lejos del héroe
                float y = Mathf.Sin(t * bobFreq) * bobAmp;
                transform.position = new Vector3(basePos.x, basePos.y + y, 0f);
            }
        }
        else
        {
            // Sin héroe en escena: solo bob
            float y = Mathf.Sin(t * bobFreq) * bobAmp;
            transform.position = new Vector3(basePos.x, basePos.y + y, 0f);
        }

        // Expira si nadie lo recoge
        if (t >= lifetime)
        {
            Despawn();
        }
    }

    private void Collect()
    {
        if (currency) currency.Add(amount);
        Despawn();
    }

    private void Despawn()
    {
        active = false;
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Limpia el pool en resets duros.
    /// </summary>
    public static void ClearPool()
    {
        for (int i = 0; i < pool.Count; i++)
            if (pool[i] != null) Destroy(pool[i].gameObject);
        pool.Clear();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Visualización del radio de atracción y cobro (Editor)
        Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, collectRadius);
    }
#endif
}
