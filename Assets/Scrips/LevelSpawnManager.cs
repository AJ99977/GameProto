using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSpawnManager : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform defaultStartPoint; // The level's regular start position
    public Transform backDoorPoint;     // The door position where the player enters from a LATER level

    // CHANGED TO START: Lets LevelSave finish loading old states in Awake first!
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        // Check PlayerPrefs to see which door the player just exited
        string spawnTarget = PlayerPrefs.GetString("LastSpawnPoint", "Default");

        if (spawnTarget == "BackDoor" && backDoorPoint != null)
        {
            player.transform.position = backDoorPoint.position;
            
            // Sync up the Rigidbody2D position directly if physics interpolation is on
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = backDoorPoint.position;
                rb.velocity = Vector2.zero;
            }
        }
        else if (defaultStartPoint != null)
        {
            player.transform.position = defaultStartPoint.position;
            
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = defaultStartPoint.position;
                rb.velocity = Vector2.zero;
            }
        }

        // Reset the key so if they die, they restart at this level's checkpoints normally
        PlayerPrefs.SetString("LastSpawnPoint", "Default");
        PlayerPrefs.Save();
    }
}
