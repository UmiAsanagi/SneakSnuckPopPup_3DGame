using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public static int savedHealth = -1; // persists across scene reloads
    public int currentHealth;

    [Header("UI")]
    public Slider healthBar;

    void Start()
    {
        // If no saved health yet, start at half
        if (savedHealth == -1)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth = savedHealth;
        }
        UpdateHealthUI();
    }

    public void TakeDamage(int amount)
{
    // Subtract damage
    currentHealth -= amount;
    currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

    // ✅ Save the reduced health for respawn
    savedHealth = currentHealth;

    // Update UI
    UpdateHealthUI();

    if (currentHealth <= 0)
    {
        Debug.Log("Player Dead!");
        // Add death logic later
    }
}


    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        savedHealth = currentHealth; // save for respawn
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.value = (float)currentHealth / maxHealth;
        }
    }
}


