using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button tapToStartArea;   // Transparent full-screen button behind everything
    [SerializeField] private Button leaderboardButton; // Top-left button

    [Header("Transition")]
    [SerializeField] private SceneTransition sceneTransition;

    private bool _transitioning;

    void Start()
    {
        if (tapToStartArea != null)
            tapToStartArea.onClick.AddListener(StartGame);

        if (leaderboardButton != null)
            leaderboardButton.onClick.AddListener(GoToLeaderboard);
    }

    void StartGame()
    {
        if (_transitioning) return;
        _transitioning = true;
        sceneTransition.TransitionToScene("1Onigiri",
            onBeforeLoad: GameManager.ResetCombinedRecipeTimeData);
    }

    void GoToLeaderboard()
    {
        if (_transitioning) return;
        _transitioning = true;
        sceneTransition.TransitionToScene("Leaderboard");
    }
}
