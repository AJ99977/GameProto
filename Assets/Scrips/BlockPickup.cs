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
    public bool hasAbility4 = false; 

    [Header("Ability 1: Pickup Settings")] 
    public Transform holdPosition; 
    public float interactionDistance = 2f; 
    // REMOVED: global single heldBlock, blockRigidbody, and isHolding variables!

    [Header("Ability 2: Projectile Settings")] 
    public GameObject projectilePrefab; 
    public Transform spawnPoint; 
    public float projectileSpeed = 10f; 
    public float fireRate = 0.3f; 
    private float nextFireTime = 0f; 

    [Header("UI")] 
    public TextMeshProUGUI statusText; 

    void Start() 
    { 
        hasAbility = PlayerPrefs.GetInt("Unlocked_Ability1", 0) == 1; 
        hasAbility2 = PlayerPrefs.GetInt("Unlocked_Ability2", 0) == 1; 
        hasAbility3 = PlayerPrefs.GetInt("Unlocked_Ability3", 0) == 1; 
        hasAbility4 = PlayerPrefs.GetInt("Unlocked_Ability4", 0) == 1; 
    } 

    void Update() 
    { 
        // REMOVED !isHolding constraint: You can now cast your ray anytime!
        if (Input.GetKeyDown(KeyCode.E)) 
        { 
            TryPickupBlock(); 
        } 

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
        Vector2 rightStart = (Vector2)transform.position + (Vector2.right * offset); 
        RaycastHit2D hitRight = Physics2D.Raycast(rightStart, Vector2.right, interactionDistance); 
        Debug.DrawRay(rightStart, Vector2.right * interactionDistance, Color.red, 1f); 

        Vector2 leftStart = (Vector2)transform.position + (Vector2.left * offset); 
        RaycastHit2D hitLeft = Physics2D.Raycast(leftStart, Vector2.left, interactionDistance); 
        Debug.DrawRay(leftStart, Vector2.left * interactionDistance, Color.blue, 1f); 

        if (hitRight.collider != null) 
        { 
            // Check if the object is ALREADY frozen to prevent double-lifting the same block
            Rigidbody2D rb = hitRight.collider.GetComponent<Rigidbody2D>();
            if (rb != null && rb.constraints != RigidbodyConstraints2D.FreezeAll)
            {
                if (hitRight.collider.CompareTag("Block") && hasAbility) 
                { 
                    Pickup(hitRight.collider.gameObject, rb, false); 
                    return; 
                } 
                else if (hitRight.collider.CompareTag("Enemy") && hasAbility4) 
                { 
                    Pickup(hitRight.collider.gameObject, rb, true); 
                    return; 
                } 
            }
        } 

        if (hitLeft.collider != null) 
        { 
            Rigidbody2D rb = hitLeft.collider.GetComponent<Rigidbody2D>();
            if (rb != null && rb.constraints != RigidbodyConstraints2D.FreezeAll)
            {
                if (hitLeft.collider.CompareTag("Block") && hasAbility) 
                { 
                    Pickup(hitLeft.collider.gameObject, rb, false); 
                    return; 
                } 
                else if (hitLeft.collider.CompareTag("Enemy") && hasAbility4) 
                { 
                    Pickup(hitLeft.collider.gameObject, rb, true); 
                    return; 
                } 
            }
        } 
    } 

    void Pickup(GameObject targetObject, Rigidbody2D targetRb, bool isEnemy) 
    { 
        // Pass the variables into the coroutine so each instance tracks its own target independently!
        StartCoroutine(PickupAndFreezeRoutine(targetObject, targetRb, isEnemy)); 
    } 

    IEnumerator PickupAndFreezeRoutine(GameObject targetObject, Rigidbody2D targetRb, bool isEnemy) 
    { 
        if (targetObject == null || targetRb == null) yield break;

        // 1. Instantly snap this specific object above your head
        targetObject.transform.position = holdPosition.position; 

        EnemyAI enemyScript = null; 
        if (isEnemy) 
        { 
            enemyScript = targetObject.GetComponent<EnemyAI>(); 
            if (enemyScript != null) enemyScript.SetPickedUpState(true); 
        } 

        // 2. Lock its local parameters down completely
        targetRb.simulated = true; 
        targetRb.gravityScale = 0; 
        targetRb.velocity = Vector2.zero; 
        targetRb.angularVelocity = 0f; 
        targetRb.constraints = RigidbodyConstraints2D.FreezeAll; 

        // 3. Suspend it safely in midair for 5 seconds
        yield return new WaitForSeconds(5f); 

        // 4. Safely return this specific object back to regular gravity
        if (targetObject != null && targetRb != null) 
        { 
            targetRb.constraints = RigidbodyConstraints2D.None; 
            targetRb.gravityScale = isEnemy ? 2f : 10f; 

            if (isEnemy && enemyScript != null) 
            { 
                enemyScript.SetPickedUpState(false); 
            } 
        } 
    } 
}
