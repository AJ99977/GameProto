using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecretCollection : MonoBehaviour
{
      [Header("Secret Configuration")]
    [Tooltip("A unique identifier for this specific secret item so it doesn't respawn.")]
    public string secretID;

    private void Start()
    {
        // Check if this specific secret was already collected in the past
        if (PlayerPrefs.GetInt("Secret_" + secretID, 0) == 1)
        {
            // If already collected, remove it from the scene immediately
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object touching the item is the Player
        if (other.CompareTag("Player"))
        {
            CollectSecret();
        }
    }

    private void CollectSecret()
    {
        // 1. Increment the permanent secret counter
        int currentSecrets = PlayerPrefs.GetInt("TotalSecretsCount", 0);
        currentSecrets++;
        PlayerPrefs.SetInt("TotalSecretsCount", currentSecrets);

        // 2. Mark this specific item as collected so it stays gone
        PlayerPrefs.SetInt("Secret_" + secretID, 1);

        // 3. Save the data to disk
        PlayerPrefs.Save();

        // Optional: Play a sound effect or spawn particles here before destroying
        Debug.Log("Secret found! Total secrets: " + currentSecrets);

        // 4. Destroy the secret item object
        Destroy(gameObject);
    }
}