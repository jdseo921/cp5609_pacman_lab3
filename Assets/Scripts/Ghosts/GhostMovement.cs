using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class GhostMovement : MonoBehaviour
{
    [Header("Chase Settings")]
    public float speed = 2.0f;
    public LayerMask wallLayer;
    public float decisionInterval = 0.2f;     // how often to rethink direction

    [Header("Random Behaviour")]
    public bool useRandomBehaviour = false;   // tick this in Inspector for "silly" ghosts
    [Range(0f, 1f)]
    public float randomTurnChance = 0.3f;     // chance to ignore best move and do something random

    [Header("Target")]
    public Transform pacman;                  // auto-found if left null

    [Header("Stuck Detection")]
    public float stuckMoveThreshold = 0.01f;  // how little movement counts as "stuck"
    public float stuckTime = 0.3f;            // how long before we force a new direction

    private Rigidbody2D rb;
    private Vector2 currentDirection = Vector2.left;
    private float decisionTimer;

    private Vector2 lastPosition;
    private float stuckTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // We drive movement ourselves
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Start()
    {
        if (pacman == null)
        {
            GameObject pacObj = GameObject.FindGameObjectWithTag("Player");
            if (pacObj != null)
            {
                pacman = pacObj.transform;
            }
        }

        lastPosition = rb.position;
        decisionTimer = decisionInterval;
    }

    private void FixedUpdate()
    {
        if (pacman == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Periodically pick a direction
        decisionTimer -= Time.fixedDeltaTime;
        if (decisionTimer <= 0f)
        {
            PickBestDirection();
            decisionTimer = decisionInterval;
        }

        // Move in current direction
        Vector2 newPos = rb.position + currentDirection * (speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        // Stuck detection
        float moved = Vector2.Distance(rb.position, lastPosition);
        if (moved < stuckMoveThreshold)
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer >= stuckTime)
            {
                ForceRandomDirection();
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }

        lastPosition = rb.position;
    }

    /// <summary>
    /// Choose a direction that moves us closer to Pacman, with optional randomness.
    /// </summary>
    private void PickBestDirection()
    {
        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        List<Vector2> options = new List<Vector2>();

        // Collect all unblocked directions
        foreach (Vector2 dir in dirs)
        {
            if (!IsBlocked(dir))
            {
                options.Add(dir);
            }
        }

        if (options.Count == 0)
        {
            // No options? Try reversing or just stop
            currentDirection = -currentDirection;
            return;
        }

        // Find the "smart" best direction toward Pacman
        Vector2 bestDir = options[0];
        float bestDist = float.MaxValue;

        foreach (Vector2 dir in options)
        {
            Vector2 candidatePos = rb.position + dir;
            float dist = (candidatePos - (Vector2)pacman.position).sqrMagnitude;

            // Slight penalty if reversing to avoid jitter
            if (dir == -currentDirection)
            {
                dist += 0.1f;
            }

            if (dist < bestDist)
            {
                bestDist = dist;
                bestDir = dir;
            }
        }

        Vector2 chosenDir = bestDir;

        // If this ghost is "silly", sometimes override with a random legal direction
        if (useRandomBehaviour && options.Count > 1)
        {
            if (Random.value < randomTurnChance)
            {
                int idx = Random.Range(0, options.Count);
                chosenDir = options[idx];
            }
        }

        currentDirection = chosenDir;
    }

    private void ForceRandomDirection()
    {
        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        List<Vector2> options = new List<Vector2>();

        foreach (Vector2 dir in dirs)
        {
            if (!IsBlocked(dir))
            {
                options.Add(dir);
            }
        }

        if (options.Count > 0)
        {
            int idx = Random.Range(0, options.Count);
            currentDirection = options[idx];
        }
        else
        {
            currentDirection = -currentDirection;
        }
    }

    private bool IsBlocked(Vector2 dir)
    {
        if (dir == Vector2.zero) return true;

        float distance = 0.6f; // a bit more than half a tile
        Vector2 origin = rb.position;

        RaycastHit2D hit = Physics2D.Raycast(origin, dir, distance, wallLayer);

        #if UNITY_EDITOR
                Debug.DrawRay(origin, dir * distance, hit.collider ? Color.red : Color.green);
        #endif

        return hit.collider != null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPacmanCaught();
        }
    }
}
