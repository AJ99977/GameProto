using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeDetection : MonoBehaviour 
{
    [Header("Detection Settings")]
	 [SerializeField] private float Gravity = 1.0f;       // Allows the user to set how strong each spikes drop is
    [SerializeField] private float detectionWidth = 1.0f; // How wide the detection beam is left-to-right
    [SerializeField] private float detectionRange = 10f;  // How far down the spike can "see"
    [SerializeField] private LayerMask playerLayer;       // Set this to your Player's physics layer

    private Vector2 defaultEditorPosition; 
    private Vector2 currentSavePosition; 
    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private Collider2D col;
    private bool hasInitialized = false; 
    private bool isFalling = false; // Prevents the detection raycast from running once dropped

    void Start() 
    {
        defaultEditorPosition = transform.position; 
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // IMPORTANT: Start with gravity deactivated so it stays suspended
        if (rb != null)
        {
            rb.gravityScale = 0f;
        }

        StartCoroutine(SyncStartPositionWithSaveSystem());
    }

    void Update()
    {
        // Only look for the player if initialized, not already falling, and physics are simulated
        if (hasInitialized && !isFalling && rb.simulated)
        {
            DetectPlayerBelow();
        }
    }

    private void DetectPlayerBelow()
    {
        // Cast a box or line straight down from the object's position
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, new Vector2(detectionWidth, 0.1f), 0f, Vector2.down, detectionRange, playerLayer);

        // If the raycast hits the player, trigger the drop
        if (hit.collider != null)
        {
            TriggerDrop();
        }
    }

    private void TriggerDrop()
    {
        isFalling = true;
        if (rb != null)
        {
            rb.gravityScale = Gravity; // Turn gravity back on to drop the spike
        }
    }

    IEnumerator SyncStartPositionWithSaveSystem() 
    {
        yield return new WaitForEndOfFrame();
        currentSavePosition = transform.position; 
        hasInitialized = true;
    }

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (!hasInitialized) return;

        if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Invis")) 
        {
            StartCoroutine(RespawnSequence(currentSavePosition));
        }
    }

    public void ResetToLevelStart() 
    {
        StopAllCoroutines();
        
        ClickFreeze freezeScript = GetComponent<ClickFreeze>();
        if (freezeScript != null) 
        {
            freezeScript.ResetFreezeState();
        }

        Vector2 targetResetSpot = (Damage.hearts <= 0) ? defaultEditorPosition : currentSavePosition;
        StartCoroutine(RespawnSequence(targetResetSpot));
    }

    IEnumerator RespawnSequence(Vector2 spawnCoordinates) 
    {
        sprite.enabled = false;
        col.enabled = false;
        rb.simulated = false; 

        ClickFreeze freezeScript = GetComponent<ClickFreeze>();
        if (freezeScript != null) 
        {
            freezeScript.ResetFreezeState();
        }

        yield return new WaitForSeconds(2f);

        transform.position = spawnCoordinates;
        
        // Reset physics and reset gravity/falling states for the trap to hang again
        if (rb != null) 
        {
            rb.velocity = Vector2.zero; 
            rb.angularVelocity = 0f; 
            rb.gravityScale = 0f; // Turn gravity back off for the reset
        }
        
        isFalling = false; // Ready to detect the player again
        sprite.enabled = true;
        col.enabled = true;
        rb.simulated = true;
    }

    // Optional: Draws the detection box in the Unity Scene view for easy debugging
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 boxCenter = transform.position + (Vector3.down * (detectionRange / 2f));
        Gizmos.DrawWireCube(boxCenter, new Vector3(detectionWidth, detectionRange, 1f));
    }
}