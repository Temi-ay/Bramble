using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 5;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        Debug.Log($"Player health: {CurrentHealth}/{maxHealth}");

        if (CurrentHealth <= 0 && GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}