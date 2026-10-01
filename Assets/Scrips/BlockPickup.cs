using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class BlockPickup : MonoBehaviour
{
    [Header("Abilities")]
    public bool hasAbility = false;
    public bool hasAbility2 = false;
    public bool hasAbility3 = false;

    [Header("Ability 1: Pickup Settings")]
    public Transform holdPosition;
    public float interactionDistance = 2f;
    private GameObject heldBlock;
    private Rigidbody2D blockRigidbody;
    private bool isHolding = false;

    [Header("Ability 2: Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform spawnPoint; // Create an empty GameObject in front of player as a child
    public float projectileSpeed = 10f;
    public float fireRate = 0.3f; // The delay time between shots
    private float nextFireTime = 0f; // Tracks when the player can shoot next

    [Header("UI")]
    public TextMeshProUGUI statusText;

    // NEW: Load saved abilities immediately when the level/player initializes
    void Start()
    {
        // If the PlayerPrefs key equals 1, the player has unlocked it. Otherwise, default to false.
        hasAbility = PlayerPrefs.GetInt("Unlocked_Ability1", 0) == 1;
        hasAbility2 = PlayerPrefs.GetInt("Unlocked_Ability2", 0) == 1;
        hasAbility3 = PlayerPrefs.GetInt("Unlocked_Ability3", 0) == 1;

        Debug.Log($"Abilities Loaded Successfully -> Ability1: {hasAbility}, Ability2: {hasAbility2}, Ability3: {hasAbility3}");
    }

    void Update()
    {
        // Ability 1: Pickup block with 'E'
        if (Input.GetKeyDown(KeyCode.E) && !isHolding && hasAbility)
        {
            TryPickupBlock();
        }

        // Ability 2: Shoot projectile with Left Mouse Click (Checks ability AND cooldown)
        if (Input.GetMouseButtonDown(0))
        {
            if (hasAbility2)
            {
                if (Time.time >= nextFireTime)
                {
                    ShootProjectile();
                }
            }
            else
            {
                Debug.Log("You don't have the Mouse-Click shooting ability yet!");
            }
        }
    }

    void ShootProjectile()
    {
        // Safety check to ensure things are assigned in the inspector
        if (projectilePrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("Please assign the Projectile Prefab and Spawn Point in the Inspector!");
            return;
        }

        // Set the timestamp for when the player can next shoot (Current Time + 0.3 seconds)
        nextFireTime = Time.time + fireRate;

        // 1. Get the mouse position in pixel coordinates and convert it to World coordinates
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        
        // Ensure the Z coordinate matches the game plane (0 for 2D) so it doesn't aim into the background
        mouseWorldPosition.z = 0f;

        // 2. Calculate the direction vector from the spawn point to the mouse position
        Vector2 shootDirection = ((Vector2)mouseWorldPosition - (Vector2)spawnPoint.position).normalized;

        // 3. Calculate the angle so the bullet visually rotates to face where it's flying
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.Euler(new Vector3(0, 0, angle));

        // 4. Spawn the projectile with the correct position and calculated rotation
        GameObject projectile = Instantiate(projectilePrefab, spawnPoint.position, bulletRotation);

        // 5. Push it forward using the exact direction vector
        Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
        if (projRb != null)
        {
            projRb.velocity = shootDirection * projectileSpeed;
        }
    }

    void TryPickupBlock()
    {
        float offset = 0.5f;

        // 1. Define Right Ray
        Vector2 rightStart = (Vector2)transform.position + (Vector2.right * offset);
        RaycastHit2D hitRight = Physics2D.Raycast(rightStart, Vector2.right, interactionDistance);
        Debug.DrawRay(rightStart, Vector2.right * interactionDistance, Color.red, 1f);

        // 2. Define Left Ray
        Vector2 leftStart = (Vector2)transform.position + (Vector2.left * offset);
        RaycastHit2D hitLeft = Physics2D.Raycast(leftStart, Vector2.left, interactionDistance);
        Debug.DrawRay(leftStart, Vector2.left * interactionDistance, Color.blue, 1f);

        // 3. Check Right Side first
        if (hitRight.collider != null && hitRight.collider.CompareTag("Block"))
        {
            Pickup(hitRight.collider.gameObject);
        }
        // 4. Then check Left Side
        else if (hitLeft.collider != null && hitLeft.collider.CompareTag("Block"))
        {
            Pickup(hitLeft.collider.gameObject);
        }
    }

    void Pickup(GameObject block)
    {
        heldBlock = block;
        blockRigidbody = heldBlock.GetComponent<Rigidbody2D>();
        if (blockRigidbody != null)
        {
            StartCoroutine(PickupAndFreeze());
        }
    }

    IEnumerator PickupAndFreeze()
    {
        isHolding = true;
        heldBlock.transform.position = holdPosition.position;
        blockRigidbody.simulated = true;
        blockRigidbody.gravityScale = 0;
        blockRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;

        yield return new WaitForSeconds(5f);

        if (heldBlock != null)
        {
            blockRigidbody.constraints = RigidbodyConstraints2D.None;
            blockRigidbody.gravityScale = 10;
        }
        isHolding = false;
        heldBlock = null;
    }
}