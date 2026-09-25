using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public GameObject heartPrefab; // Assign your heart prefab here
    
    [Tooltip("Distance between each heart icon.")]
    public float spacing = 1f;

    [Header("Top-Left Screen Offsets")]
    [Tooltip("How far right from the left screen edge.")]
    public float paddingX = 1f;
    [Tooltip("How far down from the top screen edge.")]
    public float paddingY = 1f;

    private List<GameObject> spawnedHearts = new List<GameObject>();

    void Start()
    {
        StartCoroutine(InitialHeartDisplayRoutine());
    }

    IEnumerator InitialHeartDisplayRoutine()
    {
        yield return new WaitForEndOfFrame();
        UpdateHearts();
    }

    public void UpdateHearts()
    {
        // 1. Clear old hearts
        foreach (GameObject heart in spawnedHearts)
        {
            if (heart != null) Destroy(heart);
        }
        spawnedHearts.Clear();

        // 2. Find the active 2D camera
        Camera cam = Camera.main;
        if (cam == null) return;

        // 3. Dynamically calculate the top-left boundary of the 2D screen view
        float cameraHeight = 2f * cam.orthographicSize;
        float cameraWidth = cameraHeight * cam.aspect;

        // Find the absolute local top-left point relative to the camera center
        float localLeftEdge = -cameraWidth / 2f;
        float localTopEdge = cameraHeight / 2f;

        // 4. Spawn and align each heart sprite
        for (int i = 0; i < Damage.hearts; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, transform);

            // Apply the edge boundaries plus your custom padding offsets
            float finalLocalX = localLeftEdge + paddingX + (i * spacing);
            float finalLocalY = localTopEdge - paddingY;

            // Secure the position relative to the camera parent
            newHeart.transform.localPosition = new Vector3(finalLocalX, finalLocalY, 1f);
            newHeart.transform.localScale = Vector3.one;
            
            spawnedHearts.Add(newHeart);
        }
    }
}
