using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int currentHealth;

    // Ölüm kontrolü (Üst üste ölme sesi/efekti çıkmasın diye)
    public bool isDead = false;

    [Header("UI Ayarları")]
    public Image healthBarFill;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
        UpdateHealthUI();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return; // Ölüye vurulmaz :)

        currentHealth -= amount;

        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        if (isDead) return; // Zaten öldüysek işlem yapma

        isDead = true;
        Debug.Log("Player died!");

        // GameManager'a oyunun bittiğini haber ver
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }

        // Oyuncuyu yok et (İstersen yok etmek yerine sadece SpriteRenderer'ı kapatabilirsin)
        Destroy(gameObject);
    }
}