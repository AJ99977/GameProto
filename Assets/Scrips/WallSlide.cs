using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallSlide : MonoBehaviour
{
	[Header("References")]
    private Rigidbody2D rb;
    private PlayerMove movementScript; 
    private BlockPickup abilitySystem;

    [Header("Wall Slide Settings")]
    public float wallSlideSpeed = 2f;
    public LayerMask wallLayer;
    public Transform wallCheck;
    public float wallCheckRadius = 0.2f;

    [Header("Wall Jump Settings")]
    public Vector2 wallJumpForce = new Vector2(10f, 15f);
    public float wallJumpDuration = 0.2f;
	
	[Header("Cooldown Settings")]
    public float slideCooldownTime = 1.0f; // 1 second cooldown
    private float slideCooldownTimer;

    private bool isTouchingWall;

    void Start() 
    {
        rb = GetComponent<Rigidbody2D>();
        // This looks for the OTHER script (the one below)
        movementScript = GetComponent<PlayerMove>(); 
        abilitySystem = GetComponent<BlockPickup>();
    }

    void Update() 
    {
        if (abilitySystem == null || !abilitySystem.hasAbility3) return;
		
		 if (slideCooldownTimer > 0)
        {
            slideCooldownTimer -= Time.deltaTime;
        }

        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, wallLayer);

       if (slideCooldownTimer <= 0)
        {
            // SLIDING: Only if falling against a wall
            if (isTouchingWall && rb.velocity.y < 0) 
            {
                rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue));
            }

            // JUMPING: If you press jump while touching the wall
            if (Input.GetButtonDown("Jump") && isTouchingWall) 
            {
                WallJump();
                // Start the cooldown so you don't re-stick for 1 second
                slideCooldownTimer = slideCooldownTime; 
            }
        }
    }

void WallJump() 
    {
      
        // 2. Apply the initial burst
        // This gives them the "kick" off the wall, but they can fight it immediately
        float jumpDirection = transform.localScale.x > 0 ? -1 : 1;
        rb.velocity = new Vector2(wallJumpForce.x * jumpDirection, wallJumpForce.y);

    }
}