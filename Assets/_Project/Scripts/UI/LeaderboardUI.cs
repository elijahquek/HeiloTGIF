using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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

    [Header("Secret Dev — Wipe Leaderboard")]
    [Tooltip("Assign the title Image GameObject here. Hold it for holdDuration seconds to trigger the wipe flow.")]
    [SerializeField] private GameObject titleHoldTarget;
    [SerializeField] private float holdDuration = 10f;
    [Tooltip("How long (seconds) held progress is preserved after the pointer briefly lifts before it resets to zero. " +
             "Some touchscreens (e.g. Android TV touch overlays) intermittently drop a stationary touch for a frame or two " +
             "even though the finger never actually left the screen — this grace period stops that from cancelling the hold.")]
    [SerializeField] private float holdGracePeriod = 0.5f;
    [SerializeField] private GameObject wipeConfirmPanel;
    [SerializeField] private TMP_InputField wipePasswordInput;
    [SerializeField] private Button wipeConfirmButton;
    [SerializeField] private Button wipeCancelButton;
    [SerializeField] private string wipePassword = "heilo2026";

    private readonly List<LeaderboardRow> spawnedRows = new();
    private bool isTitlePointerDown;
    private float holdElapsed;
    private float releaseGraceRemaining;

    private void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(Close);

        SetupTitleHold();

        if (wipeConfirmButton != null)
            wipeConfirmButton.onClick.AddListener(OnWipeConfirm);
        if (wipeCancelButton != null)
            wipeCancelButton.onClick.AddListener(OnWipeCancel);

        if (wipeConfirmPanel != null)
            wipeConfirmPanel.SetActive(false);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void OnDisable()
    {
        isTitlePointerDown = false;
        holdElapsed = 0f;
        releaseGraceRemaining = 0f;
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

    // ── Secret wipe flow ──────────────────────────────────────────────────────

    private void SetupTitleHold()
    {
        if (titleHoldTarget == null) return;

        // EventTrigger requires the object to be a raycast target — force it on.
        var graphic = titleHoldTarget.GetComponent<UnityEngine.UI.Graphic>();
        if (graphic != null)
            graphic.raycastTarget = true;

        EventTrigger trigger = titleHoldTarget.GetComponent<EventTrigger>()
                            ?? titleHoldTarget.AddComponent<EventTrigger>();

        // Guard against duplicate registration (e.g. domain reload in editor).
        trigger.triggers.RemoveAll(e => e.eventID == EventTriggerType.PointerDown
                                     || e.eventID == EventTriggerType.PointerUp);

        var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        down.callback.AddListener(_ => OnTitlePointerDown());
        trigger.triggers.Add(down);

        var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        up.callback.AddListener(_ => OnTitlePointerUp());
        trigger.triggers.Add(up);
    }

    private void OnTitlePointerDown()
    {
        isTitlePointerDown = true;
        releaseGraceRemaining = holdGracePeriod;
    }

    private void OnTitlePointerUp()
    {
        isTitlePointerDown = false;
    }

    private void Update()
    {
        if (wipeConfirmPanel != null && wipeConfirmPanel.activeSelf)
            return;

        if (isTitlePointerDown)
        {
            // Keep progress topped up while the finger is genuinely down.
            releaseGraceRemaining = holdGracePeriod;
            holdElapsed += Time.unscaledDeltaTime;

            if (holdElapsed >= holdDuration)
            {
                holdElapsed = 0f;
                ShowWipePasswordPanel();
            }
        }
        else if (holdElapsed > 0f)
        {
            // Pointer briefly lifted (e.g. a dropped touch frame on some touchscreens) —
            // don't wipe out progress immediately, only after the grace period expires.
            releaseGraceRemaining -= Time.unscaledDeltaTime;
            if (releaseGraceRemaining <= 0f)
                holdElapsed = 0f;
        }
    }

    private void ShowWipePasswordPanel()
    {
        if (wipeConfirmPanel == null) return;
        if (wipePasswordInput != null) wipePasswordInput.text = string.Empty;
        wipeConfirmPanel.SetActive(true);
    }

    private void OnWipeConfirm()
    {
        string entered = wipePasswordInput != null ? wipePasswordInput.text : string.Empty;
        if (entered == wipePassword)
        {
            LocalLeaderboard.Instance.WipeAll();
            wipeConfirmPanel.SetActive(false);
            Refresh();
        }
        else
        {
            // Wrong password — clear field and let them try again
            if (wipePasswordInput != null) wipePasswordInput.text = string.Empty;
        }
    }

    private void OnWipeCancel()
    {
        if (wipeConfirmPanel != null) wipeConfirmPanel.SetActive(false);
    }
}
