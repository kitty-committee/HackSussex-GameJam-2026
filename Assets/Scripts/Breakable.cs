using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Breakable : MonoBehaviour
{
    [SerializeField] private ParticleSystem breakEffect;
    [SerializeField] private GameObject main;
    [SerializeField] private List<AudioClip> breakSoundEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (breakEffect != null)
        {
            breakEffect.startColor = GetComponent<SpriteRenderer>().color;
        }
    }

    // Update is called once per frame
    public void Break()
    {
        if (breakEffect != null)
        {
            breakEffect.Play();
            Camera.main.GetComponent<CameraController>().shakeTime = 0.25f;
        }
        int randomIndex = Random.Range(0, breakSoundEffect.Count);
        AudioClip randomSoundEffect = breakSoundEffect[randomIndex];
        AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
        Destroy(gameObject);
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<PlayerController>().isStone == true)
            {
                Break();
            }
        }
    }
}
