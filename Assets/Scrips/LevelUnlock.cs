using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class LevelUnlock : MonoBehaviour
{
    public string sceneToLoad;

    [Header("Spawn Direction")]
    [Tooltip("Match this EXACTLY with one of the IDs configured in the next level's LevelSpawnManager list (e.g., 'Default', 'BackDoor', 'SecretDoor').")]
    public string spawnPointID = "Default";

    [Header("Progression Settings")]
    [Tooltip("Uncheck this if the door goes backwards or to a secret side room, so it doesn't accidentally skip levels in the main save.")]
    public bool advancesMainStoryLevel = true;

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
        if (advancesMainStoryLevel)
        {
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            PlayerPrefs.SetInt("SavedLevel", nextSceneIndex);
        }
        
        PlayerPrefs.Save();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerIsNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerIsNear = false;
    }
}
