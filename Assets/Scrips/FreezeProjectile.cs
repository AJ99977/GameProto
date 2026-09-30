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
            return; // Exit early so it doesn't try to run checks below
        }

        // Destroy projectile if it hits the floor layer
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor")) 
        {
            Destroy(gameObject);
        }
    }

    private void Start() 
    {
        // Safety feature: Destroy the projectile after 5 seconds if it misses everything
        Destroy(gameObject, 5f);
    }
}
