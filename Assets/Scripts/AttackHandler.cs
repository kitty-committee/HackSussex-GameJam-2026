using System.Collections;
using UnityEngine;

public class AttackHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject AttackEffect;

    public float attackDuration = 0.5f;

    public void Attack(bool left)
    {
        if (AttackEffect != null)
        {
            GameObject attackEffectInstance = UnityEngine.Object.Instantiate(
                AttackEffect,
                transform.position + new Vector3(2f * (left ? -1f : 1f), 0f, 0f),
                Quaternion.identity * Quaternion.Euler(0, 0, 90f * (left ? -1f : 1f))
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
