using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    private Vector2 defaultEditorPosition; // Absolute layout position from the Unity Editor
    private Vector2 currentSavePosition;   // The spot loaded cleanly by LevelSave

    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private Collider2D col;
    private bool hasInitialized = false; // Prevents premature collisions on level load

    void Start()
    {
        // 1. Capture the exact editor placement BEFORE any save logic modifies it
        defaultEditorPosition = transform.position;

        // Cache components for efficiency
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // Wait a frame before saving the active runtime start position
        StartCoroutine(SyncStartPositionWithSaveSystem());
    }

    IEnumerator SyncStartPositionWithSaveSystem()
    {
        // Wait until the end of the frame so LevelSave has time to load any persistent positions
        yield return new WaitForEndOfFrame();
        
        // Save the actual correct spot where the block settled after scene load
        currentSavePosition = transform.position;
        
        // Safe to check collisions now!
        hasInitialized = true; 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Safety Check: If we haven't locked down our coordinates yet, ignore the floor!
        if (!hasInitialized) return;

        // Checks if the block touched anything tagged "Floor" or "Invis"
        if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Invis"))
        {
            StartCoroutine(RespawnSequence(currentSavePosition));
        }
    }

    // Public method called by your Damage script when the player hits a spike/hazard
    public void ResetToLevelStart()
    {
        StopAllCoroutines();
        
        // Unfreeze mouse abilities so physics can process the teleport correctly
        ClickFreeze freezeScript = GetComponent<ClickFreeze>();
        if (freezeScript != null)
        {
            freezeScript.ResetFreezeState();
        }

        // If the player dies completely (0 hearts), reset to original Editor position.
        // Otherwise, snap back to the position the block had when entering the room.
        Vector2 targetResetSpot = (Damage.hearts <= 0) ? defaultEditorPosition : currentSavePosition;
        
        StartCoroutine(RespawnSequence(targetResetSpot));
    }

    IEnumerator RespawnSequence(Vector2 spawnCoordinates)
    {
        // 1. "Hide" the block instead of deleting it
        sprite.enabled = false;
        col.enabled = false;
        rb.simulated = false; // Stop physics so it doesn't keep falling

        // Safety check to clear the ClickFreeze ability state before it moves
        ClickFreeze freezeScript = GetComponent<ClickFreeze>();
        if (freezeScript != null)
        {
            freezeScript.ResetFreezeState();
        }

        // 2. Wait for 2 seconds (change as needed)
        yield return new WaitForSeconds(2f);

        // 3. Teleport back to the synchronized spot and reset physics variables
        transform.position = spawnCoordinates;
        
        if (rb != null)
        {
            rb.velocity = Vector2.zero;     // Stop any lingering movement
            rb.angularVelocity = 0f;        // Stop any lingering rotational spin
        }

        // 4. Show the block again
        sprite.enabled = true;
        col.enabled = true;
        rb.simulated = true;
    }
}