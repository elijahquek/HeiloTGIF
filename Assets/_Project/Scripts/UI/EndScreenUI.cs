using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenUI : MonoBehaviour
{
    [Header("Time Display")]
    [SerializeField] private TMP_Text timeTakenText;

    [Header("Name Entry")]
    [SerializeField] private GameObject inputPanel;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private UnityEngine.UI.Button submitButton;

    [Header("Leaderboard")]
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private LeaderboardUI leaderboardUI;

    private float totalTime;

    private void Start()
    {
        totalTime = CalculateTotalTime();

        if (timeTakenText != null)
            timeTakenText.text = $"Your Time: {totalTime:F2}s";

        inputPanel.SetActive(true);
        leaderboardPanel.SetActive(false);

        nameInputField.text = "";
        nameInputField.ActivateInputField();

        submitButton.onClick.AddListener(OnSubmit);
    }

    private float CalculateTotalTime()
    {
        float total = 0f;
        var data = GameManager.GetCombinedRecipeTimeByScene();
        foreach (var recipeEntry in data.Values)
            foreach (var sceneTime in recipeEntry.Values)
                total += sceneTime;
        return total;
    }

    private void OnSubmit()
    {
        string username = nameInputField.text.Trim();
        if (string.IsNullOrEmpty(username)) return;

        LocalLeaderboard.Instance.SaveScore(username, totalTime);

        inputPanel.SetActive(false);
        leaderboardPanel.SetActive(true);
        leaderboardUI.Refresh();

        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

        var label = submitButton.GetComponentInChildren<TMP_Text>();
        if (label != null) label.text = "Return to Main Menu";
    }
}
