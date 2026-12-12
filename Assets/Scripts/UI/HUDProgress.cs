using UnityEngine;
using UnityEngine.UI;

public class HUDProgress : MonoBehaviour
{
    [SerializeField] private WaveController wave; // arrástralo desde la escena
    [SerializeField] private Image fill;          // arrastra el hijo "Fill"

    private void Update()
    {
        // Solo actualiza durante el juego para evitar parpadeos en menú
        if (!wave || GameManager.I.State != GameState.Playing) return;

        // 0..1 directo al fill; sin allocs ni LINQ
        fill.fillAmount = wave.LevelProgress01;
    }
}
