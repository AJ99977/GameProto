using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase }

    [Header("Movement Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3f;
    private bool movingRight = true;

    [Header("Detection Settings")]
    public Transform player;
    public float targetDetectionRange = 3f; 
    public LayerMask obstacleLayer; 

    [Header("Damage Settings")]
    public int contactDamage = 1;
    public float headBounceForce = 6f; // Pushes enemy off if it lands on the player's head

    [Header("Current State")]
    [SerializeField] private AIState currentState = AIState.Patrol;

    private bool isPickedUp = false;
    private float directionLockTimer = 0f; // Protects against rapid frame-flip locks
    private Rigidbody2D rb;
    private Collider2D enemyCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();

        if (rb != null)
        {
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

            PhysicsMaterial2D frictionlessMat = new PhysicsMaterial2D("FrictionlessEnemyMat");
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
    }

    void FixedUpdate()
    {
        if (isPickedUp || player == null) return;

        // Count down our protection timer safely over physics steps
        if (directionLockTimer > 0f)
        {
            directionLockTimer -= Time.fixedDeltaTime;
        }

        // Evaluate State Machine Logic using strictly horizontal X distance
        float horizontalDistanceToPlayer = Mathf.Abs(transform.position.x - player.position.x);

        if (horizontalDistanceToPlayer <= targetDetectionRange)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Patrol;
        }

        // Execute active movement rules
        if (currentState == AIState.Chase)
        {
            ExecuteChaseMovement();
        }
        else
        {
            ExecutePatrolMovement();
        }
    }

    void ExecutePatrolMovement()
    {
        float horizontalVelocity = movingRight ? patrolSpeed : -patrolSpeed;
        rb.velocity = new Vector2(horizontalVelocity, rb.velocity.y);
    }

    void ExecuteChaseMovement()
    {
        if (directionLockTimer > 0f) return; // Skip turning if we just bounced off a surface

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
        // 0. Pass through other enemies without changing tags or layers
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (enemyCollider != null && collision.collider != null)
            {
                Physics2D.IgnoreCollision(enemyCollider, collision.collider, true);
            }
            return;
        }

        if (isPickedUp) return;

        // 1. Verify player contact first to deal damage and separate
        if (collision.gameObject.CompareTag("Player"))
        {
            Damage playerHealth = collision.gameObject.GetComponent<Damage>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamageFromEnemy(contactDamage, transform.position);
                Debug.Log("Enemy damaged the player!");
            }

            // Always knock the enemy off the player's head so it never rides on top
            BounceOffPlayer(collision.transform);
            return; 
        }

        // Ignore dynamic items completely
        if (collision.gameObject.CompareTag("Block") || collision.gameObject.CompareTag("Projectile"))
        {
            return; 
        }

        // 2. Fallback check for structural layer layouts
        if (((1 << collision.gameObject.layer) & obstacleLayer) != 0)
        {
            if (collision.collider.isTrigger) return;

            if (directionLockTimer <= 0f)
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

        // Failsafe: if the enemy is still touching/resting on the player after invincibility ends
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

        // Pick a clear horizontal direction away from the player's center (defaults to current facing if dead-center)
        float diffX = transform.position.x - playerTransform.position.x;
        float pushDir = Mathf.Abs(diffX) > 0.05f ? Mathf.Sign(diffX) : (movingRight ? 1f : -1f);

        movingRight = pushDir > 0f;
        FlipSprite();

        // Lock direction briefly so Chase mode doesn't immediately steer back onto the player's head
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
