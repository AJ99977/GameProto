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

    [Header("Ability 2: Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform spawnPoint; // Create an empty GameObject in front of player as a child
    public float projectileSpeed = 10f;
    public float fireRate = 0.3f; // The delay time between shots
    private float nextFireTime = 0f; // Tracks when the player can shoot next

    [Header("UI")]
    public TextMeshProUGUI statusText;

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
        // FIXED: Removed '!isHolding' check so you can trigger multiple pickups!
        if (Input.GetKeyDown(KeyCode.E) && hasAbility)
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
        if (projectilePrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("Please assign the Projectile Prefab and Spawn Point in the Inspector!");
            return;
        }

        nextFireTime = Time.time + fireRate;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0f;

        Vector2 shootDirection = ((Vector2)mouseWorldPosition - (Vector2)spawnPoint.position).normalized;
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.Euler(new Vector3(0, 0, angle));

        GameObject projectile = Instantiate(projectilePrefab, spawnPoint.position, bulletRotation);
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
            Rigidbody2D rb = hitRight.collider.GetComponent<Rigidbody2D>();
            // FIXED: Only pick up if gravityScale != 0 (meaning it's not already frozen/floating)
            if (rb != null && rb.gravityScale != 0)
            {
                Pickup(hitRight.collider.gameObject, rb);
            }
        }
        // 4. Then check Left Side
        else if (hitLeft.collider != null && hitLeft.collider.CompareTag("Block"))
        {
            Rigidbody2D rb = hitLeft.collider.GetComponent<Rigidbody2D>();
            // FIXED: Only pick up if gravityScale != 0 (meaning it's not already frozen/floating)
            if (rb != null && rb.gravityScale != 0)
            {
                Pickup(hitLeft.collider.gameObject, rb);
            }
        }
    }

    // FIXED: Now takes the specific block and its Rigidbody directly as arguments
    void Pickup(GameObject block, Rigidbody2D blockRb)
    {
        StartCoroutine(PickupAndFreezeRoutine(block, blockRb));
    }

    // FIXED: The variables are localized so each block handles its own 5-second countdown safely
    IEnumerator PickupAndFreezeRoutine(GameObject targetBlock, Rigidbody2D targetRb)
    {
        targetBlock.transform.position = holdPosition.position;
        targetRb.simulated = true;
        targetRb.gravityScale = 0; // Wiping gravity lets other rays know this block is busy
        targetRb.constraints = RigidbodyConstraints2D.FreezeAll;

        yield return new WaitForSeconds(5f);

        // Check if the block wasn't destroyed or dropped down a pit during those 5 seconds
        if (targetBlock != null && targetRb != null)
        {
            targetRb.constraints = RigidbodyConstraints2D.None;
            targetRb.gravityScale = 10;
        }
    }
}
