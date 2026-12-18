using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [Header("Hold")]
    [Tooltip("Hold duration range at the start of the game, in seconds — the actual value is randomized within the range each time")]
    [SerializeField] private float holdDurationMin = 4f;
    [SerializeField] private float holdDurationMax = 6f;
    [Tooltip("How many seconds the whole hold duration range grows by once difficulty is fully ramped up")]
    [SerializeField] private float holdDurationGrowth = 3f;

    [Header("Score")]
    [Tooltip("Score for holding at the start of the game")]
    [SerializeField] private int baseScoreValue = 10;
    [Tooltip("How many points the reward grows by once difficulty is fully ramped up")]
    [SerializeField] private int scoreGrowth = 5;

    [Header("Erratic Behavior")]
    [Tooltip("Chance an item is erratic (jumps around on its own) at the start of the game")]
    [SerializeField, Range(0f, 1f)] private float jumpyChanceStart = 0.15f;
    [Tooltip("Chance an item is erratic once difficulty is fully ramped up")]
    [SerializeField, Range(0f, 1f)] private float jumpyChanceFinal = 0.45f;
    [Tooltip("Seconds between self-inflicted jumps for an erratic item")]
    [SerializeField] private float jumpIntervalMin = 1.2f;
    [SerializeField] private float jumpIntervalMax = 2.5f;
    [Tooltip("Impulse strength applied to an erratic item's own jump")]
    [SerializeField] private float jumpImpulseMin = 1.5f;
    [SerializeField] private float jumpImpulseMax = 3f;

    [Header("Sliding")]
    [Tooltip("Maximum horizontal sliding speed — keeps items catchable even on a sharp, sudden tilt")]
    [SerializeField] private float maxSlideSpeed = 4f;
    [Tooltip("Friction at the start of the game — higher, so items are easier to hold")]
    [SerializeField] private float frictionStart = 0.05f;
    [Tooltip("Friction once difficulty is fully ramped up — lower, so items slide more")]
    [SerializeField] private float frictionFinal = 0.05f;

    private float currentTimer;
    private int scoreValue;
    private bool isOnBoard;
    private bool isResolved;
    private bool isJumpy;
    private float jumpTimer;
    private Rigidbody rb;
    private BoardTiltController currentBoard;
    private float impactIgnoreUntil;

    private void Awake()
    {
        float progress = GameManager.Instance != null ? GameManager.Instance.DifficultyProgress : 0f;

        float minHold = holdDurationMin + holdDurationGrowth * progress;
        float maxHold = holdDurationMax + holdDurationGrowth * progress;
        currentTimer = Random.Range(minHold, maxHold);

        scoreValue = baseScoreValue + Mathf.RoundToInt(scoreGrowth * progress);

        rb = GetComponent<Rigidbody>();
        rb.maxAngularVelocity = 2f;
        rb.sleepThreshold = 0f;

        float jumpyChance = Mathf.Lerp(jumpyChanceStart, jumpyChanceFinal, progress);
        isJumpy = Random.value < jumpyChance;
        jumpTimer = Random.Range(jumpIntervalMin, jumpIntervalMax);

        Collider itemCollider = GetComponent<Collider>();
        if (itemCollider != null)
        {
            PhysicsMaterial friction = new PhysicsMaterial("ItemFriction")
            {
                dynamicFriction = Mathf.Lerp(frictionStart, frictionFinal, progress),
                staticFriction = Mathf.Lerp(frictionStart, frictionFinal, progress),
                frictionCombine = PhysicsMaterialCombine.Minimum
            };
            itemCollider.material = friction;
        }
    }

    private void Update()
    {
        if (isResolved) return;

        if (isOnBoard)
        {
            currentTimer -= Time.deltaTime;
            if (currentTimer <= 0f)
            {
                SuccessDisappear();
                return;
            }

            if (isJumpy)
            {
                jumpTimer -= Time.deltaTime;
                if (jumpTimer <= 0f)
                {
                    ApplyJumpImpulse();
                    jumpTimer = Random.Range(jumpIntervalMin, jumpIntervalMax);
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (isResolved) return;

        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        if (horizontalVelocity.magnitude > maxSlideSpeed)
        {
            Vector3 clamped = horizontalVelocity.normalized * maxSlideSpeed;
            rb.linearVelocity = new Vector3(clamped.x, velocity.y, clamped.z);
        }
    }

    private void ApplyJumpImpulse()
    {
        Vector3 direction = new Vector3(Random.Range(-1f, 1f), 0.4f, Random.Range(-1f, 1f)).normalized;
        float strength = Random.Range(jumpImpulseMin, jumpImpulseMax);
        rb.AddForce(direction * strength, ForceMode.Impulse);
    }

    public void SnapStop(float hopImpulse, float impactIgnoreDuration)
    {
        if (isResolved) return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(Vector3.up * hopImpulse, ForceMode.Impulse);

        impactIgnoreUntil = Time.time + impactIgnoreDuration;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Board"))
        {
            if (!isOnBoard)
            {
                BoardTiltController board = collision.gameObject.GetComponent<BoardTiltController>();
                if (board != null)
                {
                    if (Time.time >= impactIgnoreUntil)
                    {
                        float strength = Mathf.Clamp01(collision.relativeVelocity.magnitude / 10f);
                        board.RegisterImpact(collision.GetContact(0).point, strength);
                    }

                    currentBoard = board;
                    board.RegisterItem(this);
                }
            }

            isOnBoard = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Board"))
        {
            isOnBoard = false;

            if (currentBoard != null)
            {
                currentBoard.UnregisterItem(this);
                currentBoard = null;
            }
        }
    }

    private void OnDestroy()
    {
        if (currentBoard != null)
        {
            currentBoard.UnregisterItem(this);
        }
    }

    private void SuccessDisappear()
    {
        isResolved = true;
        GameManager.Instance.AddScore(scoreValue);

        GameManager.Instance.SpawnSuccessEffect(transform.position);

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("LoseZone") && !isResolved)
        {
            isResolved = true;
            GameManager.Instance.GameOver();
            Destroy(gameObject);
        }
    }
}
