using UnityEngine;
using UnityEngine.Events;

public class ScoreSystem : MonoBehaviour
{
    public static ScoreSystem I;
    [SerializeField] private int startScore = 0;
    public int Score { get; private set; }
    public UnityEvent<int> onChanged;

    private void Awake(){ I = this; }

    public void ResetAll(){
        Score = startScore;
        onChanged?.Invoke(Score);
    }

    public void Add(int amount){
        Score += amount;
        onChanged?.Invoke(Score);
    }
}
