using System.Text;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text table; // Un TMP_Text grande dentro del panel
    [SerializeField] private TMP_Text title; // opcional

    private void OnEnable() { Refresh(); }

    public void Refresh()
    {
        List<LeaderboardEntry> list = LeaderboardService.Load();
        if (title) title.text = "Leaderboard (Top 10)";
        if (!table) return;
        var sb = new StringBuilder();
        for (int i = 0; i < list.Count; i++)
        {
            var e = list[i];
            sb.AppendLine($"{i+1,2}. {e.name} — {e.score}");
        }
        if (list.Count == 0) sb.AppendLine("Sin registros");
        table.text = sb.ToString();
    }
}
