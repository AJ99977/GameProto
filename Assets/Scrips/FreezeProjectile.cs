using UnityEngine;

public class FreezeProjectile : MonoBehaviour 
{
    private void OnTriggerEnter2D(Collider2D collision) 
    {
        // Check if the object we hit has the ClickFreeze script
        ClickFreeze block = collision.GetComponent<ClickFreeze>();

        if (block != null) 
        {
            // Freeze the block!
            block.TriggerFreeze();

            // Destroy the projectile after hitting the block
            Destroy(gameObject);
        }

        // Optional: Destroy projectile if it hits a wall/ground layer
        // if (collision.gameObject.layer == LayerMask.NameToLayer("Ground")) { Destroy(gameObject); }
    }

    private void Start() 
    {
        // Safety feature: Destroy the projectile after 5 seconds if it misses everything
        Destroy(gameObject, 5f);
    }
}
