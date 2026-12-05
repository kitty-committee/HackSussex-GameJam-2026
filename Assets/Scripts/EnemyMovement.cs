using UnityEngine;

public class EnemyMovement : MonoBehaviour
{

    [SerializeField] private float speed = 2f;
    [SerializeField] private GameObject Point1;
    [SerializeField] private GameObject Point2;
    [SerializeField] private GameObject TargetPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.transform.position = Point1.transform.position;
        TargetPoint = Point2;

    }

    // Update is called once per frame
    void Update()
    {
     this.transform.position = Vector2.MoveTowards(this.transform.position, TargetPoint.transform.position, speed * Time.deltaTime);
        if (this.transform.position == Point1.transform.position)
        {
            TargetPoint = Point2;
        }
        else if (this.transform.position == Point2.transform.position)
        {
            TargetPoint = Point1;
        }
    }
}
