using System.Collections;
using UnityEngine;

public class AttackHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject AttackEffect;

    public float attackDuration = 0.5f;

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

            StartCoroutine(Kill(attackEffectInstance));
        }
    }

    private IEnumerator Kill(GameObject target)
    {
        yield return new WaitForSeconds(attackDuration);
        Destroy(target);
    }
}
