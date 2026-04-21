using UnityEngine;
using DG.Tweening;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    private int currentHealth;

    [HideInInspector] public int incomingDamage = 0;

    [Header("Components")]
    private Enemy enemyScript;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    // private Material spriteMat; // <-- BUNU SİLDİK
    // private Color originalColor; // <-- BUNU SİLDİK (Gerek kalmadı, beyaz döneceğiz)

    [Header("Prefabs")]
    public GameObject xpOrbPrefab;
    public GameObject damagePopupPrefab;

    [Header("Damage Visuals")]
    public float flashDuration = 0.1f;
    public Color flashColor = Color.red;
    public float punchScale = 0.2f;
    public float punchDuration = 0.2f;

    [Header("Hit Stop Settings")]
    public float hitStopDuration = 0.05f;

    void Awake()
    {
        enemyScript = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Material cachelemeye gerek kalmadı!
    }

    void OnEnable()
    {
        currentHealth = maxHealth;
        incomingDamage = 0;

        transform.DOKill();

        // SPRITE RENGİNİ SIFIRLA
        if (spriteRenderer != null)
        {
            spriteRenderer.DOKill();
            spriteRenderer.color = Color.white; // Orijinal rengi her zaman beyazdır (Sprite'ın kendi rengi)
        }

        transform.localScale = Vector3.one;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = false;
        }

        if (enemyScript != null) enemyScript.enabled = true;
    }

    public bool IsMarkedForDeath()
    {
        return (currentHealth - incomingDamage) <= 0;
    }

    public void RegisterIncomingDamage(int amount)
    {
        incomingDamage += amount;
    }

    public void TakeDamage(int dmg)
    {
        if (!gameObject.activeInHierarchy) return;

        incomingDamage -= dmg;
        if (incomingDamage < 0) incomingDamage = 0;

        currentHealth -= dmg;

        if (ComboManager.Instance != null)
            ComboManager.Instance.AddCombo();

        if (hitStopDuration > 0)
        {
            StopCoroutine("DoLocalHitStop");
            StartCoroutine("DoLocalHitStop");
        }

        if (damagePopupPrefab != null)
        {
            GameObject popup = PoolManager.Instance.SpawnFromPool(damagePopupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            DamagePopup popupScript = popup.GetComponent<DamagePopup>();
            if (popupScript != null) popupScript.Setup(dmg);
        }

        // *** DÜZELTİLEN KISIM: MATERIAL DEĞİL SPRITE RENGİ ***
        if (spriteRenderer != null)
        {
            spriteRenderer.DOKill();
            // Material.DOColor yerine spriteRenderer.DOColor kullanıyoruz
            spriteRenderer.DOColor(flashColor, flashDuration).OnComplete(() =>
            {
                spriteRenderer.DOColor(Color.white, flashDuration);
            });
        }

        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * punchScale, punchDuration, 10, 1);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator DoLocalHitStop()
    {
        if (enemyScript != null) enemyScript.enabled = false;

        Vector2 savedVelocity = Vector2.zero;
        if (rb != null)
        {
            savedVelocity = rb.velocity;
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }

        yield return new WaitForSeconds(hitStopDuration);

        if (gameObject.activeInHierarchy)
        {
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.velocity = savedVelocity;
            }

            if (enemyScript != null) enemyScript.enabled = true;
        }
    }

    void Die()
    {
        if (xpOrbPrefab != null)
        {
            PoolManager.Instance.SpawnFromPool(xpOrbPrefab, transform.position, Quaternion.identity);
        }

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
            spawner.OnEnemyKilled();

        PoolManager.Instance.ReturnToPool(gameObject);
    }
}