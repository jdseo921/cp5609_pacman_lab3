using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;

    private void Start()
    {
        if (finalScoreText != null && GameManager.Instance != null)
        {
            finalScoreText.text = "Final Score: " + GameManager.Instance.score;
        }
        else
        {
            Debug.LogWarning("GameOverUI: Missing reference (finalScoreText or GameManager).");
        }
    }
}
