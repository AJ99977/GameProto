using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSave : MonoBehaviour
{
    public string uniqueID; // e.g., "Ability_Dash"

    private string GetFullID()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        return sceneName + "_" + uniqueID;
    }

    // Loads data before any Spawner script can capture positions
    void Awake()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        string fullID = GetFullID();

        // FIXED: Check if this specific object has a personal save entry, OR if the level is initialized.
        // This ensures items stay hidden even when you die or reload the level!
        if (PlayerPrefs.HasKey(fullID + "_Active") || PlayerPrefs.GetInt("LevelInitialized_" + sceneName, 0) == 1)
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
        
        // FIXED: Check component status instead of gameObject.activeSelf so it saves correctly
        bool isCollected = IsObjectDisabled();
        PlayerPrefs.SetInt(fullID + "_Active", isCollected ? 0 : 1); 
        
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
            
            bool shouldBeActive = PlayerPrefs.GetInt(fullID + "_Active") == 1;
            
            // FIXED: Toggle visuals and collision instead of the whole GameObject
            SetObjectVisibility(shouldBeActive);
        }
    }

    // Helper method to turn off components instead of the entire GameObject
    private void SetObjectVisibility(bool visible)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Collider2D col = GetComponent<Collider2D>();

        if (sprite != null) sprite.enabled = visible;
        if (col != null) col.enabled = visible;

        // Turn off any active child objects (like particles or glow lights)
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(visible);
        }
    }

    // Helper method to check if the object has already been "picked up" or hidden
    private bool IsObjectDisabled()
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) return !sprite.enabled;
        
        return !gameObject.activeSelf;
    }
}
