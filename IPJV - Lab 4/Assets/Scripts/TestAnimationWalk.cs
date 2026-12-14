using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class TestAnimationWalk : MonoBehaviour
{
    [SerializeField] 
    float transitionTime = 3.0f;

    Animator animator;
    static readonly int IsWalking = Animator.StringToHash("IsWalking"); // eficienta la animator

    void Start()
    {
        animator = GetComponent<Animator>();

        StartCoroutine(StartWalkingCoroutine());
    }

    IEnumerator StartWalkingCoroutine()
    {
        yield return new WaitForSeconds(transitionTime);
        animator.SetBool("IsWalking", true);
        yield return new WaitForSeconds(transitionTime);
        animator.SetBool(IsWalking, false);
        yield return null;
    }
}
