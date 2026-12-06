using UnityEngine;

public class SineAnimate : MonoBehaviour
{
    [SerializeField] float speed;
    private Vector3 initial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(initial.x, initial.y + Mathf.Sin(Time.realtimeSinceStartup * speed), initial.z);
    }
}
