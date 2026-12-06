using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

//public class ChunkLoader : MonoBehaviour
//{
//    [SerializeField] private GameObject[] chunks;
//    [SerializeField] private float unloadDistance;
//    private Vector2[]  centers;

//    private void Start()
//    {
//        foreach (GameObject chunk in chunks)
//        {
//            List<Vector2> vectors = new List<Vector2>();
//            foreach (var collider in chunk.GetComponentsInChildren<TilemapCollider2D>()) vectors.Add(collider.bounds.center);

//            Vector2 average = Vector2.zero;
//            foreach (var vector in vectors) average += vector;
//            average /= vectors.Count;
//        }
//    }

//    void Update()
//    {
//        for
//        {
//            float distance = Vector2.Distance(chunk.transform., transform.position);
//            if (chunk.activeSelf && distance > unloadDistance) chunk.SetActive(false);
//            else if (!chunk.activeSelf && distance < unloadDistance) chunk.SetActive(true);
//        }
//    }
//}
