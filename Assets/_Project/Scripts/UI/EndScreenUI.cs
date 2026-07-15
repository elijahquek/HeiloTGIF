using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreenUI : MonoBehaviour
{
    [Header("Leaderboard Layout")]
    [SerializeField] private Transform leftColumnContainer;    // rows 1-5
    [SerializeField] private Transform rightColumnContainer;   // rows 6-10
    [SerializeField] private LeaderboardRow rowPrefab;
    [SerializeField] private float rowHeight = 87.5f;          // overrides prefab default for this screen

    [Header("Row Backgrounds")]
    [SerializeField] private Sprite rowBgRank1;
    [SerializeField] private Sprite rowBgRank2;
    [SerializeField] private Sprite rowBgRank3;
    [SerializeField] private Sprite rowBgDefault;

    [Header("Character Selection")]
    [Tooltip("The 5 selectable character sprites, matching the order of characterButtons.")]
    [SerializeField] private Sprite[] characterSprites;
    [SerializeField] private Button[] characterButtons;
    [Tooltip("Optional highlight image on each character button — enabled for the selected one.")]
    [SerializeField] private Image[] characterButtonHighlights;
    [Tooltip("Shown in the player row avatar slot before a character is chosen.")]
    [SerializeField] private Sprite defaultAvatarSprite;

    [Header("Confirm Button")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private Image confirmButtonImage;
    [SerializeField] private Sprite confirmDefaultSprite;   // shown before conditions are met
    [SerializeField] private Sprite confirmReadySprite;     // shown when name + character are both set

    [Header("Transition")]
    [SerializeField] private SceneTransition sceneTransition;

    private LeaderboardRow _playerRow;
    private int _selectedCharacterIndex;
    private bool _characterChosen;
    private bool _confirming;

    private void Start()
    {
        float totalTime = GameManager.GetTotalTime();

        // Wire character buttons
        for (int i = 0; i < characterButtons.Length; i++)
        {
            int idx = i;
            if (characterButtons[i] != null)
                characterButtons[i].onClick.AddListener(() => SelectCharacter(idx));
        }

        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirm);

        BuildLeaderboard(totalTime);

        // Initialise confirm button state (nothing chosen yet)
        UpdateConfirmButton();
    }

    private void BuildLeaderboard(float totalTime)
    {
        List<LocalLeaderboard.LeaderboardEntry> entries =
            LocalLeaderboard.Instance.GetPreviewWithPlayer(totalTime);

        foreach (var entry in entries)
        {
            Transform column = entry.rank <= 5 ? leftColumnContainer : rightColumnContainer;
            LeaderboardRow row = Instantiate(rowPrefab, column);

            // Override row height for this screen
            LayoutElement le = row.GetComponent<LayoutElement>();
            if (le == null) le = row.gameObject.AddComponent<LayoutElement>();
            le.minHeight = rowHeight;
            le.preferredHeight = rowHeight;
            le.flexibleHeight = 0f;

            RectTransform rowRT = row.GetComponent<RectTransform>();
            rowRT.sizeDelta = new Vector2(rowRT.sizeDelta.x, rowHeight);

            Sprite bg = entry.rank switch
            {
                1 => rowBgRank1,
                2 => rowBgRank2,
                3 => rowBgRank3,
                _ => rowBgDefault
            };

            if (entry.isPlayerRow)
            {
                row.SetData(entry.rank, "", entry.time, bg);
                row.SetAsPlayerRow();
                row.SetDefaultAvatar(defaultAvatarSprite);
                row.AddNameChangedListener(_ => UpdateConfirmButton());
                _playerRow = row;
            }
            else
            {
                Sprite charSprite = (characterSprites != null && entry.characterIndex < characterSprites.Length)
                    ? characterSprites[entry.characterIndex]
                    : null;
                row.SetData(entry.rank, entry.username, entry.time, bg, charSprite);
            }
        }
    }

    private void SelectCharacter(int index)
    {
        _selectedCharacterIndex = index;
        _characterChosen = true;

        // Update button highlights
        for (int i = 0; i < characterButtonHighlights.Length; i++)
            if (characterButtonHighlights[i] != null)
                characterButtonHighlights[i].gameObject.SetActive(i == index);

        // Update the player row avatar immediately
        _playerRow?.SetAvatar(GetSelectedSprite());
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton()
    {
        bool ready = _characterChosen && !string.IsNullOrWhiteSpace(_playerRow?.GetPlayerName());
        if (confirmButtonImage != null)
            confirmButtonImage.sprite = ready ? confirmReadySprite : confirmDefaultSprite;
    }

    private Sprite GetSelectedSprite()
    {
        if (characterSprites == null || characterSprites.Length == 0) return null;
        return characterSprites[Mathf.Clamp(_selectedCharacterIndex, 0, characterSprites.Length - 1)];
    }

    private void OnConfirm()
    {
        if (_confirming) return;

        string username = _playerRow != null ? _playerRow.GetPlayerName().Trim() : "";
        if (string.IsNullOrEmpty(username)) return;

        _confirming = true;

        LocalLeaderboard.Instance.SaveScore(username, GameManager.GetTotalTime(), _selectedCharacterIndex);
        GameManager.ResetCombinedRecipeTimeData();

        StartCoroutine(ConfirmAndNavigate());
    }

    private IEnumerator ConfirmAndNavigate()
    {
        if (confirmButtonImage != null && confirmReadySprite != null)
            confirmButtonImage.sprite = confirmReadySprite;

        yield return new WaitForSeconds(0.5f);

        if (sceneTransition != null)
            sceneTransition.TransitionToScene("Leaderboard");
        else
            SceneManager.LoadScene("Leaderboard");
    }
}