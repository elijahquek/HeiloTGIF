using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text usernameText;
    [SerializeField] private TMP_Text scoreText;

    public void SetData(int rank, string username, float time)
    {
        rankText.text = $"#{rank}";
        usernameText.text = username;
        scoreText.text = $"{time:F2}s";  // e.g. "12.34s"
    }
}
