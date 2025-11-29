using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 inputDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Read keyboard input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Only allow movement in ONE axis at a time (classic Pacman)
        if (Mathf.Abs(horizontal) > Mathf.Abs(vertical))
        {
            vertical = 0;
        }
        else
        {
            horizontal = 0;
        }

        inputDirection = new Vector2(horizontal, vertical).normalized;
    }

    private void FixedUpdate()
    {
        // Move the player
        Vector2 targetPos = rb.position + inputDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);
    }
}
