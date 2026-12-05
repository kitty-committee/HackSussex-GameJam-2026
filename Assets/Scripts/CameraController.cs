using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    [SerializeField]
    private GameObject MainCamera;
    private Vector3 originalPosition;

    [SerializeField]
    private float shakeIntensity = 1.0f;
    public float shakeTime;

    // Object for the Camera to track
    public GameObject objectToTrack;
    // Allow/Disallow Camera to follow certain Axis
    public bool canFollowX;
    public bool canFollowY;
    // Allow/Disallow Camera to follow certain Axis
    public float minX = 0;
    public float maxX = 10;
    public float minY = 0;
    public float maxY = 10;

    // Camera Movement Speed
    public float dampTime = 0.15f;

    // 
    private Vector3 target;
    //
    private Vector3 tempPosition;
    // Current Velocity
    private Vector3 velocity = Vector3.zero;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (objectToTrack != null)
        {
            float x = transform.position.x;
            float y = transform.position.y;

            if (canFollowX)
            {
                x = objectToTrack.transform.position.x;
                x = Mathf.Clamp(x, minX, maxX);
            }
            if (canFollowY)
            {
                y = objectToTrack.transform.position.y;
                y = Mathf.Clamp(y, minY, maxY);
            }

            target.Set(x, y, -10);

            transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, dampTime);
            //if (Vector2.Distance(target, transform.position) < 1) transform.position = target;
            //else transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, dampTime);

        }
        if (shakeTime > 0)
        {
            shakeTime -= Time.deltaTime;
            transform.position += Random.insideUnitSphere * shakeIntensity;

        }
    }
}

