using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Damage : MonoBehaviour
{
    public static int hearts = 3;

    private Vector3 startPosition;
    private Rigidbody2D rb;
    private LevelSave levelSave;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        levelSave = GetComponent<LevelSave>();

        // Start a delayed routine to capture position after LevelSpawnManager works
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object we touched has the "Obstacle" tag
        if (collision.CompareTag("Obstacle"))
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        hearts--;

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
            // Teleport back to safe starting zone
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