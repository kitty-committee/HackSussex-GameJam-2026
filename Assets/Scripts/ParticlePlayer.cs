using UnityEngine;

public class ParticlePlayer : MonoBehaviour
{
    void OnParticleSystemStopped()
    {
        Destroy(gameObject);
    }
}
