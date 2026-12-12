using UnityEngine;

public class HeroController : MonoBehaviour
{
    public static HeroController I;  
    // movimiento e input
    [Header("Movement / Input")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float boundaryPadding = 0.4f; // margen para no salir de pantalla
    [SerializeField] private VirtualJoystick joystick; // referencia al joystick virtual

    // ataque del héroe
    [Header("Attack")]
    [SerializeField] private int attackCost = 30;
    [SerializeField] private float attackCooldown = 6f;
    [SerializeField] private float attackRadius = 2.5f;
    [SerializeField] private int attackDamage = 3;
    [SerializeField] private CurrencySystem currency; // referencia al sistema de recursos

    private float cd; // temporizador de cooldown
    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
        I = this; // referencia estática para pickups, etc.
    }

    private void OnDestroy()
    {
        if (I == this) I = null;
    }

    private void Update()
    {
        // solo activo en estado Playing
        if (GameManager.I.State != GameState.Playing) return;

        // leer joystick 
        Vector2 move = Vector2.zero;
        if (joystick != null) move = joystick.Direction;

        // sino teclado
        if (move == Vector2.zero)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            move = new Vector2(h, v);
        }

        // normalizar y mover
        if (move.sqrMagnitude > 1f) move.Normalize();
        transform.position += (Vector3)(move * (moveSpeed * Time.unscaledDeltaTime));
        ClampToCameraBounds();

        // entrada extra para atacar (tecla espacio) — gesto desactivado
        if (Input.GetKeyDown(KeyCode.Space))
            TryAttack();

        if (cd > 0f) cd -= Time.deltaTime; // actualizar cooldown
    }

    // botón ATACAR (UI)
    public void PressAttackButton() => TryAttack();

    // usado por la UI para habilitar/deshabilitar el botón (pendiente)
    public bool CanAttackNow() => cd <= 0f && currency != null && currency.Resources >= attackCost;

    // evita que el héroe salga de los límites visibles de la cámara
    private void ClampToCameraBounds()
    {
        if (mainCam == null || !mainCam.orthographic) return;

        float halfHeight = mainCam.orthographicSize;
        float halfWidth = halfHeight * mainCam.aspect;

        Vector3 camPos = mainCam.transform.position;
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, camPos.x - halfWidth + boundaryPadding, camPos.x + halfWidth - boundaryPadding);
        pos.y = Mathf.Clamp(pos.y, camPos.y - halfHeight + boundaryPadding, camPos.y + halfHeight - boundaryPadding);
        transform.position = pos;
    }

    // lógica de ataque AOE con coste y cooldown
    private void TryAttack()
    {
        if (cd > 0f) return;
        if (currency == null) return;
        if (!currency.TrySpend(attackCost)) return;

        for (int i = Enemy.All.Count - 1; i >= 0; i--) // aplicar daño a enemigos dentro del radio
        {
            var e = Enemy.All[i];
            if (Vector3.Distance(transform.position, e.transform.position) <= attackRadius)
                e.TakeDamage(attackDamage);
        }
        cd = attackCooldown;
    }
    

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.25f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
#endif
}
