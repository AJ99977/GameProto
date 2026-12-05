using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AbilityUnlock : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            BlockPickup playerScript = other.GetComponent<BlockPickup>();
            if (playerScript != null)
            {
                // 1. Get the current scene name
                string sceneName = SceneManager.GetActiveScene().name;

                // 2. Logic for Scene 2 (Unlock first ability)
                if (sceneName == "Level2")
                {
                    playerScript.hasAbility = true;
                    PlayerPrefs.SetInt("Unlocked_Ability1", 1); // Save to disk
                    Debug.Log("Ability 1 Unlocked and Saved!");
                }
                // 3. Logic for Scene 3 (Unlock second ability)
                else if (sceneName == "Level3")
                {
                    playerScript.hasAbility2 = true;
                    PlayerPrefs.SetInt("Unlocked_Ability2", 1); // Save to disk
                    Debug.Log("Ability 2 Unlocked and Saved!");
                }
                // 4. Logic for Scene 4 (Unlock third ability)
                else if (sceneName == "Level4")
                {
                    playerScript.hasAbility3 = true;
                    PlayerPrefs.SetInt("Unlocked_Ability3", 1); // Save to disk
                    Debug.Log("Ability 3 Unlocked and Saved!");
                }
				
				 else if (sceneName == "Level5")
                {
                    playerScript.hasAbility4 = true;
                    PlayerPrefs.SetInt("Unlocked_Ability4", 1); // Save to disk
                    Debug.Log("Ability 4 Unlocked and Saved!");
                }
            }

            // Make it disappear and save the state!
            CollectAndHide();
        }
    }

    private void CollectAndHide()
    {
        // 1. Turn off the visual sprite and physical collision
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Collider2D col = GetComponent<Collider2D>();

        if (sprite != null) sprite.enabled = false;
        if (col != null) col.enabled = false;

        // 2. Turn off any active child objects (like particles or glow lights)
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }

        // 3. Force the LevelSave script to save this "hidden" state instantly
        LevelSave levelSave = GetComponent<LevelSave>();
        if (levelSave != null)
        {
            levelSave.SaveState();
        }
        else
        {
            Debug.LogWarning("Missing LevelSave component on " + gameObject.name + "! It won't stay collected.");
        }

        // Commit all PlayerPrefs data to disk
        PlayerPrefs.Save();
    }
}