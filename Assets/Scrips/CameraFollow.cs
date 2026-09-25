using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
   public Transform player;
    public float minX, maxX, minY, maxY; // Set these in the Inspector

    void LateUpdate() { // LateUpdate prevents camera jitter
        float clampedX = Mathf.Clamp(player.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(player.position.y, minY, maxY);
        
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
