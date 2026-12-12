using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> All = new(); // lista global de enemigos activos
    [SerializeField] protected float speed = 1.2f;  // velocidad
    [SerializeField] protected int hp = 3;          // vida actual
    [SerializeField] protected int killScore = 10;
    [SerializeField] private Animator anim;         // Animator (caminar/morir)

    // params animación muerte
    [SerializeField] private string dieTrigger = "Die";
    [SerializeField] private float dieCleanupDelay = 0.7f;

    private AudioSource audioSource;              // cache del AudioSource


    [Header("Audio")]
    [SerializeField] private AudioClip hitClip;  

    public int Lane { get; private set; }           // carril por el que avanza
    private bool isDying;                           // evita moverse/dañar dos veces

    private void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();
        if (anim) { anim.Rebind(); anim.Update(0f); anim.ResetTrigger(dieTrigger); }

        audioSource = GetComponent<AudioSource>();  
    }


    // inicializa carril, posición y registra en la lista global
    public void Init(int lane, Vector3 pos)
    {
        Lane = lane;
        transform.position = pos;
        All.Add(this);
    }

    // al destruirse, quitar de la lista global
    private void OnDestroy() { All.Remove(this); }

    protected virtual void Update()
    {
        if (GameManager.I.State != GameState.Playing || isDying) return; // no moverse si está muriendo
        transform.position += Vector3.left * speed * Time.deltaTime;      // avance hacia la izquierda

        if (transform.position.x < -6.5f)                                  // si cruza el borde, Game Over
            GameManager.I.SetGameOver();
    }

    // aplicar daño y comprobar muerte
    public void TakeDamage(int d)
    {
        if (isDying) return;

        // SFX de impacto
        if (hitClip && audioSource)
            audioSource.PlayOneShot(hitClip);

        hp -= d;
        if (hp <= 0) Die();
    }

    // dispara la anim de muerte y destruye tras un delay
    protected virtual void Die()
    {
        if (isDying) return;
        isDying = true;
        speed = 0f;
        
            // sumar puntaje por kill (una sola vez)
        ScoreSystem.I?.Add(killScore);

        // ❯ Desactivar colisión de forma segura (sin ?. en el lado izquierdo)
        if (TryGetComponent<Collider2D>(out var col)) col.enabled = false; // opcional

        if (anim) anim.SetTrigger(dieTrigger);   // Trigger del Animator
        Destroy(gameObject, dieCleanupDelay);    // destruye después de ver la anim
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawCube(transform.position, Vector3.one * 0.8f);
    }
#endif
}
