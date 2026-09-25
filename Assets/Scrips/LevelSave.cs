using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSave : MonoBehaviour
{
    public string uniqueID; // e.g., "Block_A"

    private string GetFullID()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        return sceneName + "_" + uniqueID;
    }

    // CHANGED TO AWAKE: Loads data before any Spawner script can capture positions
    void Awake()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (PlayerPrefs.GetInt("LevelInitialized_" + sceneName, 0) == 1)
        {
            LoadState();
        }
    }

    public void SaveState()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetInt("LevelInitialized_" + sceneName, 1);

        string fullID = GetFullID();
        PlayerPrefs.SetFloat(fullID + "_PosX", transform.position.x);
        PlayerPrefs.SetFloat(fullID + "_PosY", transform.position.y);
        PlayerPrefs.SetInt(fullID + "_Active", gameObject.activeSelf ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void LoadState()
    {
        string fullID = GetFullID();
        if (PlayerPrefs.HasKey(fullID + "_PosX"))
        {
            float x = PlayerPrefs.GetFloat(fullID + "_PosX");
            float y = PlayerPrefs.GetFloat(fullID + "_PosY");
            transform.position = new Vector3(x, y, transform.position.z);
            
            bool isActive = PlayerPrefs.GetInt(fullID + "_Active") == 1;
            gameObject.SetActive(isActive);
        }
    }
}