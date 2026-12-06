using UnityEngine;

public class PointBox : MonoBehaviour
{
    public bool enableWater = false;
    public bool enableWind = false;
    public bool enableFire = false;
    public bool enableStone = false;

    public AudioClip pickupAudio;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            PlayerController con = col.gameObject.GetComponent<PlayerController>();
            if (enableFire)
                con.fire = true;
            if (enableWind)
                con.wind = true;
            if (enableWater)
                con.water = true;
            if (enableStone)
                con.stone = true;

            AudioSource.PlayClipAtPoint(pickupAudio, transform.position);

            Destroy(gameObject);
        }
    }
}
