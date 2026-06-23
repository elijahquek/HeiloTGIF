using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LeaderboardUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform rowContainer;       // Content object inside the ScrollRect
    [SerializeField] private LeaderboardRow rowPrefab;     // Prefab with a LeaderboardRow component
    [SerializeField] private GameObject scrollRect;        // The ScrollRect GameObject
    [SerializeField] private GameObject loadingIndicator;  // "Loading..." shown while fetching
    [SerializeField] private TMP_Text emptyMessage;        // "No scores yet!" shown if empty

    private readonly List<LeaderboardRow> spawnedRows = new();

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        ClearRows();

        if (scrollRect != null) scrollRect.SetActive(false);
        if (loadingIndicator != null) loadingIndicator.SetActive(true);
        if (emptyMessage != null) emptyMessage.gameObject.SetActive(false);

        FirebaseLeaderboard.Instance.FetchLeaderboard(OnLeaderboardReceived);
    }

    private void OnLeaderboardReceived(List<FirebaseLeaderboard.LeaderboardEntry> entries)
    {
        if (loadingIndicator != null) loadingIndicator.SetActive(false);

        if (entries == null || entries.Count == 0)
        {
            if (emptyMessage != null) emptyMessage.gameObject.SetActive(true);
            return;
        }

        if (scrollRect != null) scrollRect.SetActive(true);

        foreach (var entry in entries)
        {
            LeaderboardRow row = Instantiate(rowPrefab, rowContainer);
            row.SetData(entry.rank, entry.username, entry.time);
            spawnedRows.Add(row);
        }
    }

    private void ClearRows()
    {
        foreach (var row in spawnedRows)
        {
            if (row != null) Destroy(row.gameObject);
        }
        spawnedRows.Clear();
    }
}
