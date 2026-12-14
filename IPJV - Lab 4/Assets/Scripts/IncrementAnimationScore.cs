using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class IncrementAnimationScore : MonoBehaviour
{
    [SerializeField]
    float timeToIncrement = 1.0f;

    Animator animator;
    int score = 0; // e 0 si by default

    void Start()
    {
        animator = GetComponent<Animator>();

        StartCoroutine(IncrementScoreCoroutine());
    }

    IEnumerator IncrementScoreCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(timeToIncrement);
            score++;
            animator.SetInteger("Score", score);
        }

        // yield return null;
    }
}
