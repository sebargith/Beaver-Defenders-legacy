using UnityEngine;
using TMPro;

public class AddScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text scoreLabel;
    [SerializeField] private GameManager gm; // para volver/abrir leaderboard

    private int pendingScore;

    private void OnEnable(){
        pendingScore = ScoreSystem.I ? ScoreSystem.I.Score : 0;
        if (scoreLabel) scoreLabel.text = "Puntaje: " + pendingScore;
        if (nameInput) nameInput.text = "";
    }

    public void SaveScore()
    {
        var name = nameInput ? nameInput.text : "Player";
        LeaderboardService.Add(name, pendingScore);
        if (gm) gm.OpenLeaderboard();
    }
}
