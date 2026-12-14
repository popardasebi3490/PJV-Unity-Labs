using UnityEngine;
using TMPro;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;
using UnityEngine.UI;

[RequireComponent(typeof(Character))]
public class Character : MonoBehaviour
{
    [SerializeField] private TMP_Text closeLabel;
    [SerializeField] private int initialHealth = 100;
    [SerializeField] private int maxHealth = 200;
    [SerializeField] Slider healthSlider;

    int health;

    public TMP_Text CloseLabel => closeLabel;

    public int Health
    {
        get => health;
        set
        {
            int newValue = Mathf.Clamp(value, 0, maxHealth);
            Debug.Log(gameObject.name + " previous health : " + health + " new health : " + newValue);
            health = newValue;

            if (healthSlider != null)
            {
                healthSlider.value = (float) health / maxHealth;
            }
        }
    }

    public bool Dead => Health <= 0;

    void OnValidate()
    {
        initialHealth = Mathf.Clamp(initialHealth, 0, maxHealth);
    }

    void Start()
    {
        Health = initialHealth;
    }   
}
