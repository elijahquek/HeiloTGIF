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
    [Tooltip("Chef hat icon shown on the player's row — pulses in/out.")]
    [SerializeField] private Image inputPromptImage;

    [Header("Player Row Animations")]
    [SerializeField] private float pulseDuration = 1.2f;
    [SerializeField] private float pulseMinScale = 0.85f;
    [SerializeField] private float pulseMaxScale = 1.15f;
    [SerializeField] private float rotationSpeed = 60f;   // degrees per second

    private bool _animating;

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
        if (inputPromptImage != null) inputPromptImage.gameObject.SetActive(true);
        _animating = true;
    }

    private void Update()
    {
        if (!_animating) return;

        // Pulse the chef hat icon
        if (inputPromptImage != null)
        {
            float t = (Mathf.Sin(Time.time * Mathf.PI / (pulseDuration * 0.5f)) + 1f) * 0.5f;
            float s = Mathf.Lerp(pulseMinScale, pulseMaxScale, t);
            inputPromptImage.transform.localScale = new Vector3(s, s, 1f);
        }

        // Spin the avatar (dashed circle) until a character is chosen
        if (avatarImage != null)
        {
            avatarImage.transform.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);
        }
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

    /// <summary>Sets the initial avatar (e.g. dashed circle) without interrupting animations.</summary>
    public void SetDefaultAvatar(Sprite sprite)
    {
        if (avatarImage == null) return;
        avatarImage.sprite = sprite;
        avatarImage.gameObject.SetActive(sprite != null);
    }

    /// <summary>Updates the avatar sprite after the row has been created.</summary>
    public void SetAvatar(Sprite sprite)
    {
        if (avatarImage == null) return;
        avatarImage.sprite = sprite;
        avatarImage.gameObject.SetActive(sprite != null);
        // Reset rotation and stop spinning once a real character sprite is assigned
        if (sprite != null)
        {
            _animating = false;
            avatarImage.transform.localRotation = Quaternion.identity;
        }
    }
}
