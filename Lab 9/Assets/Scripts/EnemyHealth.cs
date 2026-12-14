using UnityEngine;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private int experiencePoints = 10;

    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        UpdateHealth();
        
    }

    private void UpdateHealth()
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {currentHealth}";
        }

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            GetExperiencePoints();
        }

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void TakeHit(int damage)
    {
        currentHealth -= damage;
    }

    private void GetExperiencePoints()
    {
        PlayerController playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            playerController.AddExperience(experiencePoints);
        }   
    }
}
