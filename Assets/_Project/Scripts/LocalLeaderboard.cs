using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class LocalLeaderboard : MonoBehaviour
{
    private static LocalLeaderboard instance;
    public static LocalLeaderboard Instance
    {
        get
        {
            if (instance != null) return instance;

            instance = FindObjectOfType<LocalLeaderboard>();
            if (instance == null)
            {
                GameObject go = new GameObject("LocalLeaderboard");
                instance = go.AddComponent<LocalLeaderboard>();
            }

            return instance;
        }
    }

    private const int MaxEntries = 30;
    private string SavePath => Path.Combine(Application.persistentDataPath, "leaderboard.json");

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    [System.Serializable]
    private class SaveData
    {
        public List<PlayerData> scores = new();
    }

    [System.Serializable]
    public class PlayerData
    {
        public string username;
        public float time;
    }

    public class LeaderboardEntry
    {
        public int rank;
        public string username;
        public float time;
    }

    public void SaveScore(string username, float time)
    {
        SaveData data = Load();
        data.scores.Add(new PlayerData { username = username, time = time });
        data.scores = data.scores.OrderBy(p => p.time).Take(MaxEntries).ToList();
        File.WriteAllText(SavePath, JsonUtility.ToJson(data));
    }

    private const int TopCount = 10;

    /// <summary>Returns true if <paramref name="time"/> would place in the top 10.</summary>
    public bool WouldQualify(float time)
    {
        SaveData data = Load();
        var sorted = data.scores.OrderBy(p => p.time).ToList();
        return sorted.Count < TopCount || time < sorted[TopCount - 1].time;
    }

    public void FetchLeaderboard(Action<List<LeaderboardEntry>> onComplete = null)
    {
        SaveData data = Load();

        var entries = data.scores
            .OrderBy(p => p.time)
            .Select((p, i) => new LeaderboardEntry { rank = i + 1, username = p.username, time = p.time })
            .ToList();

        onComplete?.Invoke(entries);
    }

    private SaveData Load()
    {
        if (!File.Exists(SavePath))
            return new SaveData();

        try
        {
            string json = File.ReadAllText(SavePath);
            return JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
        catch
        {
            return new SaveData();
        }
    }
}