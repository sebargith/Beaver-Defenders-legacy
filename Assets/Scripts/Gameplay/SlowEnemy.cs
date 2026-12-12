using UnityEngine;

public class SlowEnemy : Enemy
{
    // valores por defecto para enemigo lento
    private void Reset()
    {
        speed = 0.9f;
        hp = 5;
    }
}
