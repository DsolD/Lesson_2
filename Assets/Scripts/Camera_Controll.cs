using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Controll : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerBody; // Assign the main character object here
    public float distanceFromPlayer = 3f;

    private float xAxisRotation = 0f;
    private float yAxisRotation = 0f;

    void Start()
    {
        // Lock cursor to the center of the screen and hide it
        //Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate() // Use LateUpdate for smooth camera following after character moves
    {
        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotate the pivot based on horizontal mouse movement (around the Y axis of the player)
        playerBody.Rotate(Vector3.up * mouseX);

        // Calculate vertical rotation (looking up and down)
        xAxisRotation -= mouseY;
        xAxisRotation = Mathf.Clamp(xAxisRotation, -90f, 90f); // Clamp rotation to prevent flipping upside down

        // Apply rotations to the camera pivot object
        transform.localRotation = Quaternion.Euler(xAxisRotation, 0f, 0f);

        // Position the camera behind the pivot at a fixed distance
        // The actual camera should be a child of this pivot, positioned at (0, 0, -distanceFromPlayer)
    }
}