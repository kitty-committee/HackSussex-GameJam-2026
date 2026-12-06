using UnityEngine;

public class ChunkLoader : MonoBehaviour
{
    [SerializeField] private GameObject[] chunks;
    [SerializeField] private float unloadDistance;

    void Update()
    {
        foreach (GameObject chunk in chunks)
        {
            float distance = Vector2.Distance(chunk.transform.position, transform.position);
            if (chunk.activeSelf && distance > unloadDistance) chunk.SetActive(false);
            else if (!chunk.activeSelf && distance < unloadDistance) chunk.SetActive(true);
        }
    }
}
