using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHandler : MonoBehaviour
{
    [SerializeField] private GameObject enemySprite;
    [SerializeField] public float health = 10f;
    [SerializeField] private float maxHealth = 10f;
    [SerializeField] public bool isDamaged = false;
    [SerializeField] private Color color;
    [SerializeField] private RawImage healthBar;
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField]private float HealthBarMaxWidth = 5.0f;
    [SerializeField] private float egments;
    [SerializeField] private float egmentsWidth;
    [SerializeField] private float paddingWidth;
    [SerializeField] private float startingPosition;
    [SerializeField] private bool isHealthBarVisible = true;
    [SerializeField] private bool respawns = true;

    [SerializeField] private List<AudioClip> deathSoundEffect;
    [SerializeField] private List<AudioClip> damageSoundEffect;

    [SerializeField] private GameObject deathParticle;

    private List<RawImage> list = new List<RawImage>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemySprite.SetActive(true);
        color = enemySprite.GetComponent<SpriteRenderer>().color;
        if (isHealthBarVisible)
        {
            healthBarPrefab.SetActive(true);
        }
        else
        {
            healthBarPrefab.SetActive(false);
        }
        HealthBarMaxWidth = 5.0f; // Maximum width of the health bar
        egments = maxHealth;
        egmentsWidth = HealthBarMaxWidth / (egments + 1);
        paddingWidth = egmentsWidth / egments;
        startingPosition = (-2.5f) + egmentsWidth / 2 + paddingWidth / 2;
        UpdateHealthBar();
    }

    public IEnumerator TakeDamage(float damage)
    {
        if (!isDamaged)
        {
            isDamaged = true;
            health -= damage;

            if (health <= 0)
            {
                AudioSource.PlayClipAtPoint(deathSoundEffect[Random.Range(0, deathSoundEffect.Count)], transform.position);
                Instantiate(deathParticle, transform.position, Quaternion.identity, null);
                if (respawns)
                {
                    gameObject.SetActive(false);
                    PlayerController.instance.RunAfter(3, () => Respawn());
                }
                else Destroy(this.gameObject);
            } else
            {
                AudioSource.PlayClipAtPoint(damageSoundEffect[Random.Range(0, damageSoundEffect.Count)], transform.position);
                enemySprite.GetComponent<SpriteRenderer>().color = Color.red;
                UpdateHealthBar();
                yield return new WaitForSeconds(0.2f);
                enemySprite.GetComponent<SpriteRenderer>().color = color;
                isDamaged = false;
            }
        }
    }

    void Respawn()
    {
        Instantiate(deathParticle, transform.position, Quaternion.identity, null);
        gameObject.SetActive(true);
        health = maxHealth;
        isDamaged = false;
        UpdateHealthBar();
    }

    public void takeDamage()
    {
        float damage = 1f;
        StartCoroutine(TakeDamage(damage));
    }

    private void UpdateHealthBar()
    {
        for (int i = 0; i < list.Count; i++)
        {
            Destroy(list[i].gameObject);
        }
        list.Clear();
        float healthPercentage = health;
        for (int i = 0; i < egments; i++)
        {
            float segmentPosition = startingPosition + (i * (egmentsWidth + paddingWidth));

            if (healthPercentage > i)
            {
                RawImage segment = Instantiate(healthBar, healthBarPrefab.transform.position, Quaternion.identity, healthBarPrefab.transform);
                segment.transform.localPosition = new Vector3(segmentPosition, 0, 0);
                segment.transform.localScale = new Vector3(egmentsWidth, 1, 1);
                list.Add(segment);
            }

        }

    }
}
