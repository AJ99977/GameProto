using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSpawnManager : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnPointData
    {
        [Tooltip("Match this EXACTLY with the spawnPointID string set on the LevelUnlock door script.")]
        public string spawnPointID;
        public Transform spawnLocation;
    }

    [Header("Dynamic Spawn Configurations")]
    [Tooltip("List all the possible doors/spawn points for this level here.")]
    public List<SpawnPointData> spawnPoints;

    [Tooltip("Fall back to this transform if the saved door ID cannot be found.")]
    public Transform defaultStartPoint;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        // Check PlayerPrefs to see which door ID the player just exited from
        string savedSpawnTarget = PlayerPrefs.GetString("LastSpawnPoint", "Default");
        Transform targetTransform = null;

        // Look through our list to find the matching spawn point ID
        foreach (SpawnPointData point in spawnPoints)
        {
            if (point.spawnPointID == savedSpawnTarget)
            {
                targetTransform = point.spawnLocation;
                break;
            }
        }

        // Fallback option if the specific door ID isn't found or matched
        if (targetTransform == null)
        {
            targetTransform = defaultStartPoint;
        }

        // Apply positioning to the player if we found a valid transform destination
        if (targetTransform != null)
        {
            player.transform.position = targetTransform.position;

            // Sync up the Rigidbody2D position directly if physics interpolation is on
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = targetTransform.position;
                rb.velocity = Vector2.zero;
            }

            // NEW: Update the Damage checkpoint so the player doesn't teleport to an old checkpoint upon taking damage
            Damage damageScript = player.GetComponent<Damage>();
            if (damageScript != null)
            {
                damageScript.UpdateCheckpoint(targetTransform.position);
            }
        }

        // Reset the key so if they die, they restart at this level's checkpoints normally
        PlayerPrefs.SetString("LastSpawnPoint", "Default");
        PlayerPrefs.Save();
    }
}
