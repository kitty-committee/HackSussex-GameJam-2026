using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    // TEMPORARY FOR TESTING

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
    [SerializeField]
    private CameraController cameraController;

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
