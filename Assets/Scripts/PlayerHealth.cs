using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public int maxHealth = 6; // 6 half-heart units = 3 full hearts
    public int startHealth = 3; // 3 = one full, one half, one empty
    public HeartUI[] hearts;  // 3 entries, one per heart icon

    private int currentHealth;
    private Animator animator;
    private PlayerController controller;
    private bool isDead;

    void Start()
    {
        currentHealth = startHealth;
        animator = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();
        UpdateHearts();
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        int reduced = PlayerStats.Instance != null ? PlayerStats.Instance.ApplyDefence(amount) : amount;
        currentHealth = Mathf.Max(0, currentHealth - reduced);
        UpdateHearts();
        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateHearts();
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            int heartValue = currentHealth - i * 2;
            if (heartValue >= 2)
                hearts[i].SetFull();
            else if (heartValue == 1)
                hearts[i].SetHalf();
            else
                hearts[i].SetEmpty();
        }
    }

    void Die()
    {
        isDead = true;
        animator?.SetTrigger("death");
        controller.enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        StartCoroutine(ShowGameOver());
    }

    System.Collections.IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(1.5f);
        GameOver.Instance?.Show();
    }
}

[System.Serializable]
public class HeartUI
{
    public Image image;
    public Sprite full;
    public Sprite half;
    public Sprite empty;

    public void SetFull() => image.sprite = full;
    public void SetHalf() => image.sprite = half;
    public void SetEmpty() => image.sprite = empty;
}
