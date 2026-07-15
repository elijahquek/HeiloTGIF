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

            instance = FindFirstObjectByType<LocalLeaderboard>();
            if (instance == null)
            {
                GameObject go = new GameObject("LocalLeaderboard");
                instance = go.AddComponent<LocalLeaderboard>();
            }

            return instance;
        }
    }

    private const int MaxEntries = 30;
    private const int TopCount = 10;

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

    // ── Data classes ──────────────────────────────────────────────────────────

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
        public int characterIndex;
    }

    public class LeaderboardEntry
    {
        public int rank;
        public string username;
        public float time;
        public bool isPlayerRow; public int characterIndex;
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>Returns true if <paramref name="time"/> would place in the top 10.</summary>
    public bool WouldQualify(float time)
    {
        SaveData data = Load();
        var sorted = data.scores.OrderBy(p => p.time).ToList();
        return sorted.Count < TopCount || time < sorted[TopCount - 1].time;
    }

    /// <summary>
    /// Returns a preview of the top-10 list with the player's unsaved entry inserted at their rank.
    /// The player entry has isPlayerRow = true and an empty username.
    /// </summary>
    public List<LeaderboardEntry> GetPreviewWithPlayer(float playerTime)
    {
        SaveData data = Load();
        var existing = data.scores.OrderBy(p => p.time).ToList();

        var preview = new List<LeaderboardEntry>();
        int existingIdx = 0;
        bool playerPlaced = false;

        for (int rank = 1; rank <= TopCount; rank++)
        {
            bool placePlayerHere = !playerPlaced &&
                (existingIdx >= existing.Count || playerTime < existing[existingIdx].time);

            if (placePlayerHere)
            {
                preview.Add(new LeaderboardEntry { rank = rank, username = "", time = playerTime, isPlayerRow = true });
                playerPlaced = true;
            }
            else if (existingIdx < existing.Count)
            {
                var e = existing[existingIdx++];
                preview.Add(new LeaderboardEntry { rank = rank, username = e.username, time = e.time, characterIndex = e.characterIndex });
            }
            else
            {
                break;
            }
        }

        return preview;
    }

    public void SaveScore(string username, float time, int characterIndex)
    {
        SaveData data = Load();
        data.scores.Add(new PlayerData { username = username, time = time, characterIndex = characterIndex });
        data.scores = data.scores.OrderBy(p => p.time).Take(MaxEntries).ToList();
        File.WriteAllText(SavePath, JsonUtility.ToJson(data));
    }

    public void FetchLeaderboard(Action<List<LeaderboardEntry>> onComplete = null)
    {
        SaveData data = Load();

        var entries = data.scores
            .OrderBy(p => p.time)
            .Take(TopCount)
            .Select((p, i) => new LeaderboardEntry
            {
                rank = i + 1,
                username = p.username,
                time = p.time,
                characterIndex = p.characterIndex
            })
            .ToList();

        onComplete?.Invoke(entries);
    }

    /// <summary>Deletes all saved leaderboard data.</summary>
    public void WipeAll()
    {
        if (File.Exists(SavePath))
            File.Delete(SavePath);
    }

    // ── Private helpers ───────────────────────────────────────────────────────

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