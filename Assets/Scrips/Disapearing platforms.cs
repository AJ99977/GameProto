using System.Collections;
using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    [Header("Timing Settings")]
    [SerializeField] private float disappearDelay = 1.5f;
    [SerializeField] private float reappearDelay = 3.0f;

    private SpriteRenderer spriteRenderer;
    private Collider2D platformCollider;
    private bool isTriggered = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only trigger if the Player touches it and the timer isn't already running
        if (!isTriggered && collision.gameObject.CompareTag("Player"))
        {
            // Optional: Ensure the player landed on top of the platform rather than hitting the bottom/sides
            if (collision.contacts[0].normal.y < -0.5f)
            {
                StartCoroutine(DisappearRoutine());
            }
        }
    }

    private IEnumerator DisappearRoutine()
    {
        isTriggered = true;

        // 1. Wait before disappearing
        yield return new WaitForSeconds(disappearDelay);

        // 2. Hide the platform and turn off collision (do not use SetActive(false) or the coroutine stops)
        spriteRenderer.enabled = false;
        platformCollider.enabled = false;

        // 3. Wait before reappearing
        yield return new WaitForSeconds(reappearDelay);

        // 4. Restore the platform
        spriteRenderer.enabled = true;
        platformCollider.enabled = true;
        isTriggered = false;
    }
}
