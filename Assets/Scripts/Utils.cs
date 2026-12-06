using System.Collections;
using UnityEngine;

public static class Utils
{
    public static Rect GetScreenRect(this Camera value)
    {
        return (new Rect(0f, 0f, 2f * value.orthographicSize * value.aspect, value.orthographicSize * 2f));
    }

        public static void RunAfter(this MonoBehaviour behviour, float delay, System.Action action)
    {
        IEnumerator Delay()
        {
            yield return new WaitForSeconds(delay);
            action();
        }

        behviour.StartCoroutine(Delay());
    }

    public static void PlayAt(this AudioClip clip, Vector3 position)
    {
        AudioSource.PlayClipAtPoint(clip, position);
    }
}
