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
            avatarImage.enabled = avatar != null;
        }
    }
}
