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
                    Debug.Log("Ability 1 Unlocked!");
                }
                // 3. Logic for Scene 3 (Unlock second ability)
                else if (sceneName == "Level3")
                {
                    playerScript.hasAbility2 = true;
                    Debug.Log("Ability 2 Unlocked!");
                }
				// 3. Logic for Scene 4 (Unlock third ability)
				else if (sceneName == "Level4")
                {
                    playerScript.hasAbility3 = true;
                    Debug.Log("Ability 3 Unlocked!");
                }
            }

            Destroy(gameObject);
        }
    }
}