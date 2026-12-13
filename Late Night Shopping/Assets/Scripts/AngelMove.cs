using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AngelMove : MonoBehaviour
{
    public Transform player;
    public Transform playerCamera;
    public float Speed = 5f;

    [Range(0f, 1f)]
    public float visionThreshold = 0.5f;

    void Update()
    {
        // Get direction from camera to the angel
        Vector3 dirToAngel = (transform.position - playerCamera.position).normalized;
        dirToAngel.y = 0;

        Vector3 camForward = playerCamera.forward;
        camForward.y = 0;

        // Dot checks how aligned the camera's forward direction is with the angel
        // 1 = looking directly at it, 0 = 90 degrees to the side, -1 = completely behind
        float lookAlignment = Vector3.Dot(camForward.normalized, dirToAngel.normalized);

        // If the player is NOT looking in the angel's general direction, move toward them
        if (lookAlignment < visionThreshold)
        {
           
            transform.position = Vector3.MoveTowards(transform.position, player.position, Speed * Time.deltaTime);

            
            Vector3 lookPos = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(lookPos);
        }
    }
}
