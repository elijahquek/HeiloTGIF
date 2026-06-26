using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private Button playGameButton;

    void Start()
    {
        playGameButton.onClick.AddListener(PlayGame);
    }

    void PlayGame()
    {
        GameManager.ResetCombinedRecipeTimeData();
        SceneManager.LoadScene("1Onigiri");
    }
}
