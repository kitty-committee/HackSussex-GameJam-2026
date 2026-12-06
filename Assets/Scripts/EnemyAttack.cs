using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private GameObject bullett;
    [SerializeField] private bool ableToAttack = true;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private List<AudioClip> soundEffects;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ableToAttack)
        {
    
            GameObject player = PlayerController.instance.gameObject;
            if (Vector2.Distance(transform.position, player.transform.position) <= attackRange)
            {   
                    StartCoroutine(FireProjectile(player.transform));
            }
        }

    }

    IEnumerator FireProjectile(Transform target)
    {
        ableToAttack = false;
        int randomIndex = Random.Range(0, soundEffects.Count);
        AudioClip randomSoundEffect = soundEffects[randomIndex];
        AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
        Debug.Log("played sound: " + randomSoundEffect.name);
        GameObject projectile = Instantiate(bullett, transform.position, Quaternion.identity);
        projectile.GetComponent<ProjectileAttack>().target = target.position;
        projectile.GetComponent<ProjectileAttack>().damage = damage;
        projectile.GetComponent<ProjectileAttack>().speed = attackSpeed;
        yield return new WaitForSeconds(cooldown);
        ableToAttack = true;
    }

}
