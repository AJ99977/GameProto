using UnityEngine;

public class JumpingEnemyAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase }

    [Header("Movement Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3f;
    private bool movingRight = true;

    [Header("Jump Settings")]
    public float jumpForce = 7f;
    public float minJumpInterval = 1.5f;
    public float maxJumpInterval = 3.5f;
    public LayerMask groundLayer; // Assign your Floor layer in the Inspector
    public float groundCheckDistance = 0.6f; // Adjust based on enemy collider height
    private float nextJumpTimer = 0f;

    [Header("Detection Settings")]
    public Transform player;
    public float targetDetectionRange = 3f; 
    public LayerMask obstacleLayer; 

    [Header("Damage Settings")]
    public int contactDamage = 1;
    public float headBounceForce = 6f;

    [Header("Current State")]
    [SerializeField] private AIState currentState = AIState.Patrol;

    private bool isPickedUp = false;
    private float directionLockTimer = 0f;
    private Rigidbody2D rb;
    private Collider2D enemyCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();

        if (rb != null)
        {
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

            PhysicsMaterial2D frictionlessMat = new PhysicsMaterial2D("FrictionlessJumpingEnemyMat");
            frictionlessMat.friction = 0f;
            frictionlessMat.bounciness = 0f;
            rb.sharedMaterial = frictionlessMat;
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        ScheduleNextJump();
    }

    void FixedUpdate()
    {
        if (isPickedUp || player == null) return;

        if (directionLockTimer > 0f)
        {
            directionLockTimer -= Time.fixedDeltaTime;
        }

        // Handle random jump countdown
        HandleRandomJump();

        // Evaluate State Machine Logic using horizontal X distance
        float horizontalDistanceToPlayer = Mathf.Abs(transform.position.x - player.position.x);

        if (horizontalDistanceToPlayer <= targetDetectionRange)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Patrol;
        }

        if (currentState == AIState.Chase)
        {
            ExecuteChaseMovement();
        }
        else
        {
            ExecutePatrolMovement();
        }
    }

    void HandleRandomJump()
    {
        nextJumpTimer -= Time.fixedDeltaTime;

        if (nextJumpTimer <= 0f)
        {
            if (IsGrounded())
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                ScheduleNextJump();
            }
            else
            {
                // Retry shortly once it lands
                nextJumpTimer = 0.2f;
            }
        }
    }

    void ScheduleNextJump()
    {
        nextJumpTimer = Random.Range(minJumpInterval, maxJumpInterval);
    }

    bool IsGrounded()
    {
        // Cast a short ray straight down from the bottom of the collider
        Vector2 origin = enemyCollider != null 
            ? new Vector2(enemyCollider.bounds.center.x, enemyCollider.bounds.min.y) 
            : (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.15f, groundLayer);
        return hit.collider != null;
    }

    void ExecutePatrolMovement()
    {
        float horizontalVelocity = movingRight ? patrolSpeed : -patrolSpeed;
        rb.velocity = new Vector2(horizontalVelocity, rb.velocity.y);
    }

    void ExecuteChaseMovement()
    {
        if (directionLockTimer > 0f) return;

        float directionToPlayer = player.position.x - transform.position.x;

        if (directionToPlayer > 0.2f && !movingRight)
        {
            movingRight = true;
            FlipSprite();
        }
        else if (directionToPlayer < -0.2f && movingRight)
        {
            movingRight = false;
            FlipSprite();
        }

        float chaseVelocity = movingRight ? chaseSpeed : -chaseSpeed;
        rb.velocity = new Vector2(chaseVelocity, rb.velocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isPickedUp) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Damage playerHealth = collision.gameObject.GetComponent<Damage>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamageFromEnemy(contactDamage, transform.position);
            }

            BounceOffPlayer(collision.transform);
            return; 
        }

        if (collision.gameObject.CompareTag("Block") || collision.gameObject.CompareTag("Projectile"))
        {
            return; 
        }

        // Only reverse direction if hitting a side wall (ignore landing on top of the floor!)
        if (((1 << collision.gameObject.layer) & obstacleLayer) != 0)
        {
            if (collision.collider.isTrigger) return;

            bool hitSideWall = false;
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Side walls have a horizontal normal (x close to 1 or -1), whereas floors have normal.y > 0.7
                if (Mathf.Abs(contact.normal.x) > 0.7f)
                {
                    hitSideWall = true;
                    break;
                }
            }

            if (hitSideWall && directionLockTimer <= 0f)
            {
                movingRight = !movingRight;
                FlipSprite();
                
                directionLockTimer = 0.3f;

                float activeSpeed = (currentState == AIState.Chase) ? chaseSpeed : patrolSpeed;
                float horizontalVelocity = movingRight ? activeSpeed : -activeSpeed;
                rb.velocity = new Vector2(horizontalVelocity, rb.velocity.y);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isPickedUp) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Damage playerHealth = collision.gameObject.GetComponent<Damage>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamageFromEnemy(contactDamage, transform.position);
            }

            BounceOffPlayer(collision.transform);
        }
    }

    private void BounceOffPlayer(Transform playerTransform)
    {
        if (rb == null) return;

        float diffX = transform.position.x - playerTransform.position.x;
        float pushDir = Mathf.Abs(diffX) > 0.05f ? Mathf.Sign(diffX) : (movingRight ? 1f : -1f);

        movingRight = pushDir > 0f;
        FlipSprite();

        directionLockTimer = 0.4f;
        rb.velocity = new Vector2(pushDir * headBounceForce, headBounceForce * 0.6f);
    }

    void FlipSprite()
    {
        if (isPickedUp) return;

        Vector3 localScale = transform.localScale;
        localScale.x = movingRight ? Mathf.Abs(localScale.x) : -Mathf.Abs(localScale.x);
        transform.localScale = localScale;
    }

    public void SetPickedUpState(bool state)
    {
        isPickedUp = state;
        if (rb != null)
        {
            rb.velocity = Vector2.zero; 
        }
    }
}