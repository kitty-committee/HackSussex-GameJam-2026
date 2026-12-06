using UnityEngine;

public class AttackHandler : MonoBehaviour
{
    [SerializeField] private GameObject AttackEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Attack()
    {
        if (AttackEffect != null)
        {
            GameObject attackEffectInstance = UnityEngine.Object.Instantiate(
                AttackEffect,
                transform.position + new Vector3(0.7f, 0, 0),
                Quaternion.identity * Quaternion.Euler(0, 0, 90),
                transform);
            attackEffectInstance.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}

