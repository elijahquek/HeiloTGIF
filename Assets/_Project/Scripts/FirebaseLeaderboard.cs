using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class FirebaseLeaderboard : MonoBehaviour
{
    public static FirebaseLeaderboard Instance { get; private set; }

    // Your actual database URL from your active RTDB instance
    private string databaseURL = "https://heilo-tgif2-default-rtdb.asia-southeast1.firebasedatabase.app";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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

    // Call this to upload a time — generates a unique ID per play session
    public void SaveScore(string username, float time)
    {
        string playerId = Guid.NewGuid().ToString();
        StartCoroutine(SubmitScoreCoroutine(playerId, username, time));
    }

    private IEnumerator SubmitScoreCoroutine(string playerId, string username, float time)
    {
        PlayerData data = new PlayerData { username = username, time = time };
        string jsonPayload = JsonUtility.ToJson(data);
        string url = $"{databaseURL}/scores/{playerId}.json";

        using (UnityWebRequest request = UnityWebRequest.Put(url, jsonPayload))
        {
            request.SetRequestHeader("Content-Type", "application/json");
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Score submitted successfully!");
            }
            else
            {
                Debug.LogError("Error submitting score: " + request.error);
            }
        }
    }

    // Call this to retrieve the top 10 scores.
    // onComplete is called with ranked entries sorted highest-to-lowest.
    public void FetchLeaderboard(Action<List<LeaderboardEntry>> onComplete = null)
    {
        StartCoroutine(GetLeaderboardCoroutine(onComplete));
    }

    private IEnumerator GetLeaderboardCoroutine(Action<List<LeaderboardEntry>> onComplete)
    {
        // Note: orderBy requires an index defined in your Firebase Security Rules
        string url = $"{databaseURL}/scores.json?orderBy=\"time\"&limitToFirst=10";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonResponse = request.downloadHandler.text;

                // Firebase returns a dictionary keyed by player ID — JsonUtility can't parse this,
                // so we use Newtonsoft JSON instead.
                var raw = JsonConvert.DeserializeObject<Dictionary<string, PlayerData>>(jsonResponse);

                if (raw == null || raw.Count == 0)
                {
                    onComplete?.Invoke(new List<LeaderboardEntry>());
                    yield break;
                }

                var entries = raw.Values
                    .OrderBy(p => p.time)
                    .Select((p, i) => new LeaderboardEntry { rank = i + 1, username = p.username, time = p.time })
                    .ToList();

                onComplete?.Invoke(entries);
            }
            else
            {
                Debug.LogError("Error fetching leaderboard: " + request.error);
            }
        }
    }
}
