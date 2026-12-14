using UnityEngine;

public class LinearCube : IMovingCube
{
    [SerializeField]
    float distance = 10.0f;

    [SerializeField]
    float speedMultiplier = 1.0f;

    protected override Vector3 EvaluatePosition(float time)
    {
        var multipliedTime = time * speedMultiplier;
        var distAlong = Mathf.Repeat(multipliedTime, distance);
        var iteration = Mathf.FloorToInt(multipliedTime / distance);
        if (iteration % 2 == 1)
        {
            distAlong = distance - distAlong;
        }
        return Vector3.right * (distAlong - distance / 2);
    }
}
