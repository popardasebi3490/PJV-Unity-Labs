using System.Collections;
using UnityEngine;

public class Canon : MonoBehaviour
{
    [SerializeField] float shootInterval = 1.0f;
    [SerializeField] Rigidbody bombPrefab;
    [SerializeField] float shootImpulse = 10.0f;

    public bool Shooting { get; set; }

    void Start() => StartCoroutine(ShootingCoroutine());

    IEnumerator ShootingCoroutine()
    {
        while(true)
        {
            if (Shooting)
            {
                var bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
                bomb.AddForce(transform.forward * shootImpulse, ForceMode.Impulse);

                yield return new WaitForSeconds(shootInterval);
            }
            else
            {
                yield return new WaitForEndOfFrame();
            }
        }
    }
}
