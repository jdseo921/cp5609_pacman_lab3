using UnityEngine;

public class Pellet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PelletEaten();
        }
        else
        {
            Debug.LogWarning("Pellet eaten but no GameManager.Instance found.");
        }

        Destroy(gameObject);
    }
}
