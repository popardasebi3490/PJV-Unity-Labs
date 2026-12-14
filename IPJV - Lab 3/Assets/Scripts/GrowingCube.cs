using UnityEngine;
using System.Collections;

public class GrowingCube : MonoBehaviour
{
    [SerializeField]
    private float growSpeed = 1.0f;
    [SerializeField]
    private float timeToResetScale = 3.0f;

    private Vector3 initialScale;
    private float scaleFactor = 1.0f;

    void Start()
    {
        initialScale = transform.localScale;
        StartCoroutine(ResetScaleCoroutine(Random.Range(0f, timeToResetScale)));
    }

    void Update()
    {
        scaleFactor += growSpeed * Time.deltaTime;
        transform.localScale = initialScale * scaleFactor;
    }

    IEnumerator ResetScaleCoroutine(float initialWaitTime)
    {
        float timeToWait = initialWaitTime;
        while(true)
        {
            yield return new WaitForSeconds(timeToWait);
            timeToWait = timeToResetScale;
            scaleFactor = 1.0f;
        }  
    }
}
