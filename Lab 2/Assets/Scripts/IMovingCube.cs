using UnityEngine;

public abstract class IMovingCube : MonoBehaviour
{
    protected abstract Vector3 EvaluatePosition(float time);

    void Update()
    {
        transform.position = EvaluatePosition(Time.time);
    }
}
