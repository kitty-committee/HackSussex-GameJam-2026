using UnityEngine;

public class AttackHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject AttackEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }

    public void Attack(Quaternion rotation, Vector3 offset)
    {
        if (AttackEffect != null)
        {
            GameObject attackEffectInstance = UnityEngine.Object.Instantiate(
                AttackEffect,
                transform.position + offset,
                Quaternion.identity * rotation
            );
            attackEffectInstance.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
