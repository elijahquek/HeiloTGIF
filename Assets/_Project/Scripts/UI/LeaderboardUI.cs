using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform rowContainer;       // Parent object the rows are spawned into
    [SerializeField] private LeaderboardRow rowPrefab;     // Prefab with a LeaderboardRow component
    [SerializeField] private GameObject loadingIndicator;  // "Loading..." shown while fetching
    [SerializeField] private TMP_Text emptyMessage;        // "No scores yet!" shown if empty

    [Header("Navigation")]
    [SerializeField] private Button closeButton;           // X button — returns to MainMenu
    [SerializeField] private SceneTransition sceneTransition;

    [Header("Row Backgrounds")]
    [SerializeField] private Sprite rowBgRank1;   // image for 1st place
    [SerializeField] private Sprite rowBgRank2;   // image for 2nd place
    [SerializeField] private Sprite rowBgRank3;   // image for 3rd place
    [SerializeField] private Sprite rowBgDefault; // image for ranks 4-10

    [Header("Characters")]
    [Tooltip("Sprites indexed by characterIndex (matches the order in EndScreenUI.characterSprites).")]
    [SerializeField] private Sprite[] characterSprites;

    private readonly List<LeaderboardRow> spawnedRows = new();

    private void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Close()
    {
        if (sceneTransition != null)
            sceneTransition.TransitionToScene("MainMenu");
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    public void Refresh()
    {
        ClearRows();

        if (loadingIndicator != null) loadingIndicator.SetActive(true);
        if (emptyMessage != null) emptyMessage.gameObject.SetActive(false);

        LocalLeaderboard.Instance.FetchLeaderboard(OnLeaderboardReceived);
    }

    private void OnLeaderboardReceived(List<LocalLeaderboard.LeaderboardEntry> entries)
    {
        if (loadingIndicator != null) loadingIndicator.SetActive(false);

        if (entries == null || entries.Count == 0)
        {
            if (emptyMessage != null) emptyMessage.gameObject.SetActive(true);
            return;
        }

        foreach (var entry in entries)
        {
            LeaderboardRow row = Instantiate(rowPrefab, rowContainer);

            Sprite rowBg = entry.rank switch
            {
                1 => rowBgRank1,
                2 => rowBgRank2,
                3 => rowBgRank3,
                _ => rowBgDefault
            };

            Sprite avatar = (characterSprites != null && entry.characterIndex < characterSprites.Length)
                ? characterSprites[entry.characterIndex]
                : null;

            row.SetData(entry.rank, entry.username, entry.time, rowBg, avatar);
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
