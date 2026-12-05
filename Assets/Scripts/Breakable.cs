using UnityEngine;

public class Breakable : MonoBehaviour
{
    [SerializeField] private ParticleSystem breakEffect;
    [SerializeField] private GameObject main;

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
            main.gameObject.GetComponent<ScreenShake>().isShaking = true;
        }
        this.gameObject.SetActive(false);
    }
}
