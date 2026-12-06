using System.Collections;
using UnityEngine;

public class ProjectileAttack : MonoBehaviour
{
    [SerializeField] public Vector2 target;
    [SerializeField] public float speed = 5f;
    [SerializeField] public float damage = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            Destroy(this.gameObject);
            return;
        }
        this.transform.position = Vector2.MoveTowards(this.transform.position, target, speed * Time.deltaTime);
        if (Vector2.Distance(this.transform.position, target) == 0.0f)
        {
            Destroy(this.gameObject);
        }
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<PlayerController>().isStone == false)
            {
                
                Debug.Log("Hit Player: " + other.name);
                PlayerController.instance.StartCoroutine(PlayerController.instance.respawn());
                Destroy(this.gameObject);
            }
        }
        else if (other.CompareTag("Enemy"))
        {
            Debug.Log("Hit Enemy: " + other.name);

        }
        else 
        {
            Destroy(this.gameObject);
        }
    }

}
