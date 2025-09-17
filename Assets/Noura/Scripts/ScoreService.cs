using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public int score;
    public string dateTime; // "yyyy/MM/dd HH:mm"
}

[Serializable]
public class LeaderboardData
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public static class ScoreService
{
    const string PP_KEY = "LB_JSON";
    const int MAX_ENTRIES = 10;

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

    static void Save(LeaderboardData data)
    {
        var json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(PP_KEY, json);
        PlayerPrefs.Save();
        _cache = data;
    }

    public static IReadOnlyList<ScoreEntry> GetSorted()
    {
        var data = Load();
        data.entries.Sort((a, b) => b.score.CompareTo(a.score)); 
        return data.entries;
    }

    public static int GetHighScore()
    {
        var list = GetSorted();
        return (list.Count > 0) ? list[0].score : 0;
    }

    public static void AddScore(int score)
    {
        var data = Load();
        data.entries.Add(new ScoreEntry
        {
            score = score,
            dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm")
        });
        data.entries.Sort((a, b) => b.score.CompareTo(a.score));
        if (data.entries.Count > MAX_ENTRIES)
            data.entries.RemoveRange(MAX_ENTRIES, data.entries.Count - MAX_ENTRIES);
        Save(data);
    }

    public static void ClearAll()
    {
        PlayerPrefs.DeleteKey(PP_KEY);
        _cache = null;
    }
}
