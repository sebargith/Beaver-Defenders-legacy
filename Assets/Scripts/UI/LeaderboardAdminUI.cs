using UnityEngine;

[RequireComponent(typeof(LeaderboardUI))]
public class LeaderboardAdminUI : MonoBehaviour
{
    [SerializeField] private LeaderboardUI leaderboardUI;

    private void Reset() { leaderboardUI = GetComponent<LeaderboardUI>(); }
    private void Awake() { if (!leaderboardUI) leaderboardUI = GetComponent<LeaderboardUI>(); }

    public void ClearLeaderboard()
    {
        LeaderboardService.ClearAll();
        leaderboardUI?.Refresh();
    }
}
