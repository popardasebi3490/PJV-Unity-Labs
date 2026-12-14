using UnityEngine;

public static class Shapes
{
    public static Vector2 EvaluateCircle(float angle)
    {
        var radians = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }
}
