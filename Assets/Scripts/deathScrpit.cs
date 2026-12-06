using UnityEngine;

public class deathScrpit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController x = other.GetComponent<PlayerController>();

            Debug.Log("Hit Player: " + other.name);
            StartCoroutine(x.respawn());

        }
    }
}
