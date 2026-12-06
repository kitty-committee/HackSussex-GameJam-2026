using System;
using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    // New Camera Position
    [SerializeField]
    private GameObject newLocation;
    // Allow/Disallow Camera to follow certain Axis
    [SerializeField]
    private bool canFollowX;
    [SerializeField]
    private bool canFollowY;
    // Camera Minimum and Maximum position
    [SerializeField]
    private float minX;
    [SerializeField]
    private float minY;
    [SerializeField]
    private float maxX;
    [SerializeField]
    private float maxY;
    // Track player
    [SerializeField]
    private bool trackPlayer = false;
    // Camera Controller
    private CameraController cameraController;
    private new Collider2D collider;

    private void OnValidate()
    {
        collider = GetComponent<Collider2D>();
        cameraController = Camera.main.GetComponent<CameraController>();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
        Gizmos.DrawCube(collider.bounds.center, collider.bounds.size);
        if (newLocation == null)
        {
            if (!trackPlayer) Gizmos.DrawIcon(transform.position, "warning");
        } else
        {
            Gizmos.color = Color.darkRed;
            Rect rect = Camera.main.GetScreenRect();
            Gizmos.DrawWireCube(newLocation.transform.position, rect.size);
        }
    }

    // When the player enters the trigger, we move the camera to follow
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (trackPlayer)
            {
                cameraController.objectToTrack = collision.gameObject;
            }
            else
            {
                cameraController.objectToTrack = newLocation;
            }

            // Setup cameraController settings
            cameraController.canFollowX = canFollowX;
            cameraController.canFollowY = canFollowY;

            cameraController.minX = minX;
            cameraController.maxX = maxX;
            cameraController.minY = minY;
            cameraController.maxY = maxY;
        }
    }
}
