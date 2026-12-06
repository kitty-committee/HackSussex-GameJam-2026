using UnityEngine;

public class FollowPlayerAxis : MonoBehaviour
{
    //
    [SerializeField]
    private GameObject player;
    //
    [SerializeField]
    private bool followX;

    private Vector3 target;
    // Update is called once per frame
    void Update()
    {
        if (followX)
        {
            target.Set(player.transform.position.x, transform.position.y, transform.position.z);
        } else
        {
            target.Set(transform.position.x, player.transform.position.y, transform.position.z);
        }
        transform.position = target;
    }
}
