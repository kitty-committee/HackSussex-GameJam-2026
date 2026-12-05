using UnityEngine;

public static class Utils
{
    public static Rect GetScreenRect(this Camera value)
    {
        Vector3 topRight = value.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
        return (new Rect(0f, 0f, topRight.y * 2f, topRight.x * 2f));
    }
}
