using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollowPlayer : MonoBehaviour
{
    //Set this reference in the inspector
    public GameObject player;
    public float lookAhead = 2f;

    public float minX, maxX;
    public float minY, maxY;
    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        float targetX = player.transform.position.x;
        float targetY = player.transform.position.y;

        // Clamp values so camera stays inside bounds
        float clampedX = Mathf.Clamp(targetX, minX, maxX);
        float clampedY = Mathf.Clamp(targetY, minY, maxY);

        transform.position = new Vector3(
            clampedX,
            clampedY,
            transform.position.z
        );
    }

}
