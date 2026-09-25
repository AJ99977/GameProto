using System.Collections;
using UnityEngine;

public class ClickFreeze : MonoBehaviour 
{
    private Rigidbody2D rb;
    private Coroutine freezeRoutine;
    private float defaultGravityScale;

    void Start() 
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null) 
        {
            defaultGravityScale = rb.gravityScale;
        }
        ResetFreezeState();
    }

    // This is called by the projectile when it impacts this block
    public void TriggerFreeze() 
    {
        if (freezeRoutine != null) 
        {
            StopCoroutine(freezeRoutine);
        }
        freezeRoutine = StartCoroutine(FreezeGravity());
    }

    IEnumerator FreezeGravity() 
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        yield return new WaitForSeconds(3f);

        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = defaultGravityScale;
        freezeRoutine = null;
    }

    public void ResetFreezeState() 
    {
        if (freezeRoutine != null) 
        {
            StopCoroutine(freezeRoutine);
            freezeRoutine = null;
        }
        if (rb != null) 
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = defaultGravityScale;
        }
    }
}
