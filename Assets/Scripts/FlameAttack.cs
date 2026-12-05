using System.Collections;
using UnityEngine;
public class FlameAttack : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private Collider2D flameCollider;
    [SerializeField] private Transform FUCKYOU;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gameObject.SetActive(true);
        StartCoroutine(Lifespan());
    }


    IEnumerator Lifespan()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(FUCKYOU.position, 10.0f);
        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i].CompareTag("Enemy"))
            {
                Debug.Log("Hit Enemy: " + hitColliders[i].name);
                if (hitColliders[i].GetComponent<EnemyHandler>().isDamaged == false)    
                {
                    StartCoroutine(hitColliders[i].GetComponent<EnemyHandler>().TakeDamage(damage));
                }

            }
        }
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }
}
