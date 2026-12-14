using System.Collections.Generic;
using UnityEngine;

class Playground : MonoBehaviour
{
    [SerializeField]
    GameObject cubeObject;

    [SerializeField, Range(1f, 60f)]
    float timeToDestroyCube = 10.0f;

    [SerializeField]
    float timeToFlickerSpheres = 5.0f;

    bool activated = true;
    float accumulatedSpheresTime = 0.0f;

    void Update()
    {
        UpdateCube();
        UpdateSpheres();
    }

    private void UpdateSpheres()
    {
        accumulatedSpheresTime += Time.deltaTime;

        if (accumulatedSpheresTime >= timeToFlickerSpheres)
        {
            activated = !activated;
            accumulatedSpheresTime -= timeToFlickerSpheres;

            ScoreManager.Instance.IncrementScore();
        }

        var spheresList = new List<GameObject>();
        GameObject.FindGameObjectsWithTag("Evil Sphere", spheresList);
    
        foreach (var sphere in spheresList)
        {
            sphere.GetComponent<MeshRenderer>().enabled = activated;
        }
    }

    void UpdateCube()
    {
        if (cubeObject == null)
        {
            return;
        }

        if (Time.time >= timeToDestroyCube)
        {
            Destroy(cubeObject);
            cubeObject = null;
            return;
        }
    }

    // void OnValidate()
    // {
    //     Debug.Log("OnValidate");
    // }
}