using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    GameObject[] prefabs;
    [SerializeField]
    float sideLength = 10.0f;
    [SerializeField, Range(0.01f, 1.0f)]
    float scaleFactor = 0.5f;
    [SerializeField, Range(1, 16)]
    int resolution = 5;

    List<GameObject> spawnedObjects;

    void OnValidate()
    {
        if (spawnedObjects != null && spawnedObjects.Count != 0)
        {
            DespawnGrid();
            SpawnGrid();
        }
    }

    void Start() => SpawnGrid();

    void OnDestroy() => DespawnGrid();

    void SpawnGrid()
    {
        if (prefabs == null || prefabs.Length == 0)
            return;

        spawnedObjects = new List<GameObject>();

        for (int v = 0; v < resolution; v++)
        {
            for (int u = 0; u < resolution; u++)
            {
                float tu = (u + 0.5f) / resolution - 0.5f; // 0.5f la final e offset sa centram cuburile pe grid
                float tv = (v + 0.5f) / resolution - 0.5f; // + 0.5f e ca sa fie gridul self contain pe grid, de ex pe 10x10 sa nu stea cuburile exterioare pe colt sa iasa afara

                var prefab = prefabs[Random.Range(0, prefabs.Length)];

                var placedObject = Instantiate(prefab);
                placedObject.transform.parent = transform;

                placedObject.transform.localPosition = new Vector3(tu, 0, tv) * sideLength;
                placedObject.transform.localScale = Vector3.one * (sideLength / resolution) * scaleFactor; // sa fie cuburile unite perfect fara spatii intre ele, iar scaleFactor sa avem o distanta/offset 
            
                spawnedObjects.Add(placedObject);
            }
        }
    }

    void DespawnGrid()
    {
        if (spawnedObjects == null) 
            return;

        foreach (var spawnedObject in spawnedObjects)
            Destroy(spawnedObject);

        spawnedObjects = null;
    }
}
