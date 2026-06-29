using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardRow : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text usernameText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Visuals")]
    [SerializeField] private Image rowBackground;
    [SerializeField] private Image avatarImage;

    [Header("Player Row (optional)")]
    [Tooltip("Assign a TMP_InputField child that sits over usernameText. Hidden by default.")]
    [SerializeField] private TMP_InputField playerNameInput;
    [Tooltip("Image shown only on the player's row to indicate they can type their name.")]
    [SerializeField] private Image inputPromptImage;

    public void SetData(int rank, string username, float time, Sprite rowBg, Sprite avatar = null)
    {
        rankText.text = rank.ToString();
        usernameText.text = username.ToUpper();
        scoreText.text = $"{time:F2}";

        if (rowBackground != null)
        {
            rowBackground.sprite = rowBg;
            rowBackground.color = Color.white;  // don't tint the sprite
        }

        if (avatarImage != null)
        {
            avatarImage.sprite = avatar;
            avatarImage.gameObject.SetActive(avatar != null);
        }

        if (playerNameInput != null)
            playerNameInput.gameObject.SetActive(false);

        if (inputPromptImage != null)
            inputPromptImage.gameObject.SetActive(false);
    }

    /// <summary>Switches this row into player-input mode: hides the static name label, shows the input field.</summary>
    public void SetAsPlayerRow()
    {
        if (usernameText != null) usernameText.gameObject.SetActive(false);
        if (playerNameInput != null) playerNameInput.gameObject.SetActive(true);
        if (inputPromptImage != null) inputPromptImage.enabled = true;
    }

    /// <summary>Returns the name the player typed, or empty string if not a player row.</summary>
    public string GetPlayerName() =>
        playerNameInput != null ? playerNameInput.text : string.Empty;

    /// <summary>Subscribes to the player name input field's onValueChanged event.</summary>
    public void AddNameChangedListener(UnityEngine.Events.UnityAction<string> callback)
    {
        if (playerNameInput != null)
            playerNameInput.onValueChanged.AddListener(callback);
    }

    /// <summary>Updates the avatar sprite after the row has been created.</summary>
    public void SetAvatar(Sprite sprite)
    {
        if (avatarImage == null) return;
        avatarImage.sprite = sprite;
        avatarImage.gameObject.SetActive(sprite != null);
    }
}
