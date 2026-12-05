using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private GameObject bullett;
    [SerializeField] private bool ableToAttack = true;
    [SerializeField] private float attackRange = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ableToAttack)
        {
    
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(this.transform.position, attackRange);
            for (int i = 0; i < hitColliders.Length; i++)
            {
                if (hitColliders[i].CompareTag("Player"))
                {
                    StartCoroutine(FireProjectile(hitColliders[i].gameObject.transform));
                }
            }
        }

    }

    IEnumerator FireProjectile(Transform target)
    {
        ableToAttack = false;
        GameObject projectile = Instantiate(bullett, transform.position, Quaternion.identity);
        projectile.GetComponent<ProjectileAttack>().target = target.position;
        projectile.GetComponent<ProjectileAttack>().damage = damage;
        projectile.GetComponent<ProjectileAttack>().speed = attackSpeed;
        yield return new WaitForSeconds(cooldown);
        ableToAttack = true;
    }

}
