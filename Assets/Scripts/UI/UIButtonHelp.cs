using UnityEngine;

public class UIButtonHelp : MonoBehaviour
{
    public void LoadHelp()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadHelp();
        }
        else
        {
            Debug.LogWarning("UIButtonHelp: GameManager.Instance is null.");
        }
    }

    public void BackToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadMainMenu();
        }
        else
        {
            Debug.LogWarning("UIButtonHelp: GameManager.Instance is null.");
        }
    }
}
