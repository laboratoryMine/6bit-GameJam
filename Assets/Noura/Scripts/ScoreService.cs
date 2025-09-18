using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class ScoreEntry { public int score; public string dateTime; }
[Serializable] public class LeaderboardData { public List<ScoreEntry> entries = new(); }

public static class ScoreService
{
    const string PP_KEY = "LB_JSON";
    const int MAX_ENTRIES = 50;
    static LeaderboardData _cache;

    static LeaderboardData Load()
    {
        if (_cache != null) return _cache;
        if (PlayerPrefs.HasKey(PP_KEY))
        {
            var json = PlayerPrefs.GetString(PP_KEY);
            try { _cache = JsonUtility.FromJson<LeaderboardData>(json); }
            catch { _cache = new LeaderboardData(); }
        }
        else _cache = new LeaderboardData();
        if (_cache.entries == null) _cache.entries = new List<ScoreEntry>();
        return _cache;
    }
    static void Save(LeaderboardData d)
    {
        PlayerPrefs.SetString(PP_KEY, JsonUtility.ToJson(d));
        PlayerPrefs.Save(); _cache = d;
    }

    public static void AddScore(int score)
    {
        var d = Load();
        d.entries.Add(new ScoreEntry
        {
            score = score,
            dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
        });
       
    }

    public static int GetHighScore()
    {
        var d = Load();
        int best = 0;
        for (int i = 0; i < d.entries.Count; i++) if (d.entries[i].score > best) best = d.entries[i].score;
        return best;
    }

    public static IReadOnlyList<ScoreEntry> GetByDateAscending()
    {
        var d = Load();
        d.entries.Sort((a, b) => string.Compare(a.dateTime, b.dateTime, StringComparison.Ordinal)); // قديم->حديث
        return d.entries;
    }
}
