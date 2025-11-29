using UnityEngine;

public class UIButtonBack : MonoBehaviour
{
    public void GoBackToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadMainMenu();
        }
        else
        {
            Debug.LogWarning("Back button pressed but no GameManager.Instance found.");
        }
    }
}
