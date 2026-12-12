using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Damage : MonoBehaviour
{
    public static int hearts = 3; 

    [Header("Damage & Knockback Settings")]
    [SerializeField] private float invincibilityDuration = 1.0f;
    [SerializeField] private float defaultKnockbackForce = 10f;
    [SerializeField] private string enemyLayerName = "Enemy"; // Matches your Enemy layer if used
    private bool isInvincible = false;

    // This will now dynamically track the last safe floor stepped on
    private Vector3 startPosition;
    private Rigidbody2D rb;
    private LevelSave levelSave;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        levelSave = GetComponent<LevelSave>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Start a delayed routine to capture initial position after LevelSpawnManager works
        StartCoroutine(CaptureSpawnPointRoutine());

        // Check if the name DOES NOT have ".5" to reset hearts to full
        string currentSceneName = SceneManager.GetActiveScene().name;
        if (!currentSceneName.Contains(".5"))
        {
            hearts = 3;
            Debug.Log("Solid level detected: Hearts reset to full.");
        }
        else
        {
            Debug.Log("Decimal level detected: Carrying over " + hearts + " hearts.");
        }
    }

    System.Collections.IEnumerator CaptureSpawnPointRoutine()
    {
        // Wait one frame so LevelSpawnManager handles door layouts before we lock spawn coordinates
        yield return new WaitForEndOfFrame();
        startPosition = transform.position;
    }

    // Allows LevelSpawnManager to update the checkpoint instantly upon changing scenes
    public void UpdateCheckpoint(Vector3 newCheckpointPosition)
    {
        startPosition = newCheckpointPosition;
        Debug.Log("Safe checkpoint updated via LevelSpawnManager to: " + newCheckpointPosition);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object we touched has the "Obstacle" tag
        if (collision.CompareTag("Obstacle"))
        {
            TakeDamage(); // Default to 1 damage from environmental hazards
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Ignore disappearing platforms so they are never saved as safe respawn points
        if (collision.gameObject.GetComponentInParent<DisappearingPlatform>() != null)
        {
            return;
        }

        // Only evaluate if the object is tagged as Floor
        if (collision.gameObject.CompareTag("Floor"))
        {
            // Loop through all points of physical contact between the player and the floor
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // A normal.y of 1 means the surface points straight up (flat ground).
                // Checking for > 0.7f allows for sloped surfaces but safely ignores side walls (y ≈ 0).
                if (contact.normal.y > 0.7f)
                {
                    // Update the respawn position since the player is landing on top
                    startPosition = transform.position;
                    break; // Exit loop early once a valid top-surface contact is confirmed
                }
            }
        }
    }

    // Call this from EnemyAI / JumpingEnemyAI when an enemy hits the player
    public void TakeDamageFromEnemy(int damageAmount, Vector2 enemyPosition, float knockbackForce = -1f)
    {
        if (isInvincible) return;

        hearts -= damageAmount;
        StartCoroutine(InvincibilityRoutine());

        Health healthUI = Object.FindFirstObjectByType<Health>();
        if (healthUI != null)
        {
            healthUI.UpdateHearts();
        }

        if (hearts <= 0)
        {
            ProcessDamageOutcome(); // Triggers death and scene reload
        }
        else if (rb != null)
        {
            float forceToUse = (knockbackForce > 0f) ? knockbackForce : defaultKnockbackForce;
            float pushDirection = (transform.position.x < enemyPosition.x) ? -1f : 1f;

            rb.velocity = Vector2.zero;
            rb.AddForce(new Vector2(pushDirection * forceToUse, forceToUse * 0.5f), ForceMode2D.Impulse);
        }
    }

    // OVERLOAD: Allows external scripts to pass a custom damage value (teleports to startPosition)
    public void TakeDamage(int damageAmount)
    {
        if (isInvincible) return;

        hearts -= damageAmount;
        StartCoroutine(InvincibilityRoutine());
        ProcessDamageOutcome();
    }

    // Original method signature so obstacles and older code references don't break
    public void TakeDamage()
    {
        if (isInvincible) return;

        hearts--;
        StartCoroutine(InvincibilityRoutine());
        ProcessDamageOutcome();
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;

        int playerLayer = gameObject.layer;
        int enemyLayer = LayerMask.NameToLayer(enemyLayerName);
        if (enemyLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);
        }

        // Flash sprite visibility so invincibility frames are clearly visible
        float elapsed = 0f;
        float flashInterval = 0.1f;
        while (elapsed < invincibilityDuration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        if (enemyLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
        }

        isInvincible = false;
    }

    // Isolated health evaluation logic to keep code clean and maintainable
    private void ProcessDamageOutcome()
    {
        // Find the UI script and tell it to update visually right away
        Health healthUI = Object.FindFirstObjectByType<Health>();
        if (healthUI != null)
        {
            healthUI.UpdateHearts();
        }

        if (hearts <= 0)
        {
            // 1. Wipe player position data from PlayerPrefs so they don't get stuck in a save loop
            if (levelSave != null)
            {
                string currentSceneName = SceneManager.GetActiveScene().name;
                string playerFullID = currentSceneName + "_" + levelSave.uniqueID;
                PlayerPrefs.DeleteKey(playerFullID + "_PosX");
                PlayerPrefs.DeleteKey(playerFullID + "_PosY");
                PlayerPrefs.DeleteKey(playerFullID + "_Active");

                // Clear level layout initialization so items reset upon complete death
                PlayerPrefs.DeleteKey("LevelInitialized_" + currentSceneName);
                PlayerPrefs.Save();
            }

            // 2. Reset hearts for the upcoming reload
            hearts = 3;
            string currentScene = SceneManager.GetActiveScene().name;
            if (currentScene.Contains(".5"))
            {
                // Go back to the preceding solid level index
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
            }
            else
            {
                // Restart current solid level from scratch
                SceneManager.LoadScene(currentScene);
            }
        }
        else
        {
            // Teleport back to the last recorded floor position
            transform.position = startPosition;
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }

            // RESET FALLING BLOCKS: Find and reset all active blocks in the current scene
            BlockSpawner[] activeBlocks = Object.FindObjectsByType<BlockSpawner>(FindObjectsSortMode.None);
            foreach (BlockSpawner block in activeBlocks)
            {
                block.ResetToLevelStart();
            }

            // Immediately save this placement state so old files don't override it
            if (levelSave != null)
            {
                levelSave.SaveState();
            }
        }
    }
}
