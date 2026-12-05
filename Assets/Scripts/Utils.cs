using UnityEngine;

public static class Utils
{
    public static Rect GetScreenRect(this Camera value)
    {
        return (new Rect(0f, 0f, 2f * value.orthographicSize * value.aspect, value.orthographicSize * 2f));
    }
}
