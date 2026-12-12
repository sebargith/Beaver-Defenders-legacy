using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class LeaderboardEntry { public string name; public int score; }
[Serializable] class LeaderboardData { public List<LeaderboardEntry> entries = new(); }

public static class LeaderboardService
{
    const string KEY = "LEADERBOARD_V1";
    const int MAX_ENTRIES = 10;

    public static List<LeaderboardEntry> Load()
    {
        var json = PlayerPrefs.GetString(KEY, "");
        if (string.IsNullOrEmpty(json)) return new List<LeaderboardEntry>();
        var data = JsonUtility.FromJson<LeaderboardData>(json);
        return data?.entries ?? new List<LeaderboardEntry>();
    }

    public static void Save(List<LeaderboardEntry> list)
    {
        var data = new LeaderboardData{ entries = list };
        var json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(KEY, json);
        PlayerPrefs.Save();
    }

    public static void Add(string name, int score)
    {
        var list = Load();
        list.Add(new LeaderboardEntry{ name = string.IsNullOrWhiteSpace(name) ? "Player" : name.Trim(), score = score });
        list.Sort((a,b) => b.score.CompareTo(a.score));
        if (list.Count > MAX_ENTRIES) list.RemoveRange(MAX_ENTRIES, list.Count - MAX_ENTRIES);
        Save(list);
    }

    public static void ClearAll(){
        PlayerPrefs.DeleteKey(KEY); // KEY = "LEADERBOARD_V1"
        PlayerPrefs.Save();
    }   
}
