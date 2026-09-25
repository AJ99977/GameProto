using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecretShow : MonoBehaviour
{
   private SpriteRenderer spriteRenderer; // Use MeshRenderer for 3D
    private Color originalColor;

    void Start()
    {
        // For 2D use SpriteRenderer; for 3D use MeshRenderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Set Alpha to 0
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Set Alpha back to original (max)
            spriteRenderer.color = originalColor;
        }
    }
}
