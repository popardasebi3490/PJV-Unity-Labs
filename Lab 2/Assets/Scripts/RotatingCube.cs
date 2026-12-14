using UnityEngine;

public class RotatingCube : IMovingCube
{
    [SerializeField, Range(1f, 360f)]
    float rotationSpeed = 180.0f;

    [SerializeField]
    float cubeRotationRadius = 5.0f;

    protected override Vector3 EvaluatePosition(float time)
    {
        return Shapes.EvaluateCircle(Time.time * rotationSpeed) * cubeRotationRadius;
    }
}
