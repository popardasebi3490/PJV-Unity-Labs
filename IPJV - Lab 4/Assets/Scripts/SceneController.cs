using UnityEngine;
using System.Collections;

public class SceneController : MonoBehaviour
{
    [SerializeField]
    GameObject loadingAnimation;
    [SerializeField]
    GameObject sceneObjects;
    [SerializeField]
    float loadingTime = 1.0f;

    void Start()
    {
        StartCoroutine(StartSceneCoroutine());

        // SceneManager.LoadSceneAsync(); sa faci un loading screen properly cu waiting time-ul
    }

    IEnumerator StartSceneCoroutine()
    {
        loadingAnimation.SetActive(true);
        sceneObjects.SetActive(false);
        yield return new WaitForSeconds(loadingTime);
        loadingAnimation.SetActive(false);
        sceneObjects.SetActive(true);

        yield return null;
    }
}
