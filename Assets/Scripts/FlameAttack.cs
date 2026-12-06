using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlameAttack : MonoBehaviour
{
    [SerializeField]
    private float damage = 10f;

    [SerializeField]
    private Collider2D flameCollider;

    [SerializeField]
    private Transform FUCKYOU;

    [SerializeField]
    private float radius;

    [SerializeField]
    private List<AudioClip> flameaudio;

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(FUCKYOU.position, radius);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gameObject.SetActive(true);
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(FUCKYOU.position, radius);
        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i].CompareTag("Enemy"))
            {
                Debug.Log("Hit Enemy: " + hitColliders[i].name);
                EnemyHandler handler = hitColliders[i].transform.parent.GetComponent<EnemyHandler>();
                if (handler != null && handler.isDamaged == false)
                {
                    int randomIndex = Random.Range(0, flameaudio.Count);
                    AudioClip randomSoundEffect = flameaudio[randomIndex];
                    AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
                    StartCoroutine(handler.TakeDamage(damage));
                }
            }
        }
    }
}
