using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{

    [SerializeField]
    private GameObject MainCamera;
    private Vector3 originalPosition;

    [SerializeField]
    private float shakeIntensity = 1.0f;
    public bool isShaking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = MainCamera.transform.position;
    }


    void Update()
    {
        if (isShaking)
        {
            StartCoroutine(Shake());
        }
    }
    // Update is called once per frame
    IEnumerator Shake()
    {

        MainCamera.transform.position = originalPosition + Random.insideUnitSphere * shakeIntensity;
        yield return new WaitForSeconds(0.25f);
        MainCamera.transform.position = originalPosition;
        isShaking = false;

    }
}
