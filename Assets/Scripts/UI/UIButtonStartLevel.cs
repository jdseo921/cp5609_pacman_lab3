using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButtonStartLevel : MonoBehaviour
{
    public int levelNumber = 1;

    public void StartLevel()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartLevel(levelNumber);
        }
        else
        {
            // Fallback: start level directly
            SceneManager.LoadScene("Level" + levelNumber);
        }
    }
}
