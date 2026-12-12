using UnityEngine;
using UnityEngine.Events;

public class CurrencySystem : MonoBehaviour
{
    // recursos iniciales al empezar la partida
    [SerializeField] private int startResources = 50;

    // cantidad actual de recursos 
    public int Resources { get; private set; }

    // evento para notificar cambios de recursos a la UI
    public UnityEvent<int> onChanged;

    // restablece los recursos al valor inicial y notifica
    public void ResetAll()
    {
        Resources = startResources;
        onChanged?.Invoke(Resources);
    }

    // intenta gastar una cantidad; devuelve false si no alcanza
    public bool TrySpend(int amount)
    {
        if (Resources < amount) return false;
        Resources -= amount;
        onChanged?.Invoke(Resources);
        return true;
    }

    // añade recursos y notifica el nuevo valor
    public void Add(int amount)
    {
        Resources += amount;
        onChanged?.Invoke(Resources);
    }
}
