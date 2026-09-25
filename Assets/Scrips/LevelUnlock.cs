using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class LevelUnlock : MonoBehaviour
{
    public string sceneToLoad;

    [Header("Spawn Direction")]
    [Tooltip("Set to 'BackDoor' if this door leads back to a previous level. Set to 'Default' if going forward.")]
    public string spawnPointID = "Default";

    private bool playerIsNear = false;

    void Update()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.F))
        {
            SaveProgress();
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    void SaveProgress()
    {
        // 1. Tell the next scene which door we are arriving from
        PlayerPrefs.SetString("LastSpawnPoint", spawnPointID);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            LevelSave playerSave = player.GetComponent<LevelSave>();
            if (playerSave != null)
            {
                // Clear old positions so the LevelSpawnManager can place the player cleanly
                PlayerPrefs.DeleteKey(playerSave.uniqueID + "_PosX");
                PlayerPrefs.DeleteKey(playerSave.uniqueID + "_PosY");
            }
        }

        // 2. Save all persistent world objects (chests, enemies, doors)
        LevelSave[] allObjects = FindObjectsOfType<LevelSave>();
        foreach (LevelSave obj in allObjects)
        {
            if (obj.gameObject != player)
            {
                obj.SaveState();
            }
        }

        // 3. Keep main progression index tracking intact
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        PlayerPrefs.SetInt("SavedLevel", nextSceneIndex);
        PlayerPrefs.Save();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerIsNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerIsNear = false;
    }
}
