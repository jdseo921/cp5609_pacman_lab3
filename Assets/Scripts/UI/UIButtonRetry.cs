using UnityEngine;

public class UIButtonRetry : MonoBehaviour
{
    // Called by the Button's OnClick event
    public void RetryLevel()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartCurrentLevel();
        }
        else
        {
            Debug.LogWarning("UIButtonRetry.RetryLevel called but no GameManager.Instance found.");
        }
    }
}
