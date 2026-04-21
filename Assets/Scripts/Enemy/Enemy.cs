using UnityEngine;
using System.Collections;
using DG.Tweening; // DOTween kütüphanesini ekledik

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public enum EnemyType { Melee, Ranged, Dash }

    [Header("Enemy Settings")]
    public EnemyType enemyType;
    public float moveSpeed = 2f;
    public int collisionDamage = 1;

    [Header("Ranged Settings")]
    public GameObject projectilePrefab;
    public float stopDistance = 5f;
    public float fireRate = 1.5f;
    public float enemyProjectileSpeed = 5f;

    [Header("Dash Settings (Charger)")]
    public float dashRange = 4f;
    public float chargeTime = 0.5f;
    public float dashSpeed = 10f;
    public float dashDuration = 0.3f;
    public float dashCooldown = 2f;

    [Header("Dash Juice (Hissiyat)")]
    public float shakeStrength = 0.3f; // Titreme şiddeti
    public int shakeVibrato = 20;      // Titreme sıklığı
    public float recoilForce = 3f;     // Saldırı sonu geri tepme gücü

    private float nextFireTime;
    private float nextDashTime;
    private bool isDashingAction = false;

    private Rigidbody2D rb;
    private Transform player;
    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (sr != null) originalColor = sr.color;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    // Pool'dan çıkınca resetlemek için
    void OnEnable()
    {
        isDashingAction = false;
        if (sr != null) sr.color = originalColor;
    }

    // Pool'a girerken veya ölürken animasyonları durdurmak şart
    void OnDisable()
    {
        transform.DOKill();
    }

    void FixedUpdate()
    {
        if (player == null) return;
        if (isDashingAction) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Vector2 direction = (player.position - transform.position).normalized;

        switch (enemyType)
        {
            case EnemyType.Melee:
                Move(direction);
                break;

            case EnemyType.Ranged:
                if (distanceToPlayer > stopDistance)
                    Move(direction);
                else if (distanceToPlayer < stopDistance * 0.5f)
                    Move(-direction);
                else
                    rb.velocity = Vector2.zero;
                break;

            case EnemyType.Dash:
                if (distanceToPlayer > dashRange)
                {
                    Move(direction);
                }
                else if (Time.time >= nextDashTime)
                {
                    rb.velocity = Vector2.zero;
                    StartCoroutine(PerformDashAttack(direction));
                }
                else
                {
                    rb.velocity = Vector2.zero;
                }
                break;
        }
    }

    void Update()
    {
        if (player == null) return;

        if (enemyType == EnemyType.Ranged)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (Time.time >= nextFireTime && distanceToPlayer <= stopDistance + 2f)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    // --- GÜNCELLENMİŞ DASH ATTACK (JUICY) ---
    IEnumerator PerformDashAttack(Vector2 targetDir)
    {
        isDashingAction = true;

        // 1. CHARGE & SHAKE (TİTREME)
        if (sr != null) sr.color = Color.green;

        // Olduğu yerde titret (Süre: chargeTime, Güç: shakeStrength)
        transform.DOShakePosition(chargeTime, shakeStrength, shakeVibrato, 90, false, true);

        // Oyuncunun yönünü kilitle
        Vector2 dashDirection = (player.position - transform.position).normalized;

        yield return new WaitForSeconds(chargeTime);

        // 2. DASH (FIRLAMA)
        if (sr != null) sr.color = originalColor;

        rb.velocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // 3. BİTİŞ & RECOIL (GERİ TEPME)
        rb.velocity = Vector2.zero; // Önce hızı sıfırla

        // Dash yönünün tersine küçük bir güç uygula (Frenleme etkisi)
        rb.AddForce(-dashDirection * recoilForce, ForceMode2D.Impulse);

        // Bir anlık bekleme ekleyebilirsin ki recoil net görünsün
        yield return new WaitForSeconds(0.2f);

        isDashingAction = false;
        nextDashTime = Time.time + dashCooldown;
    }

    void Move(Vector2 direction)
    {
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    void Shoot()
    {
        if (projectilePrefab != null && player != null)
        {
            GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            ProjectileController pc = proj.GetComponent<ProjectileController>();
            if (pc != null)
            {
                Vector2 dir = (player.position - transform.position).normalized;
                pc.Initialize(dir, enemyProjectileSpeed, collisionDamage, "Player");
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if ((enemyType == EnemyType.Melee || enemyType == EnemyType.Dash) && collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(collisionDamage);

                // EĞER DASH SIRASINDA ÇARPARSA HEMEN GERİ SEKSİN (BONUS)
                if (isDashingAction && enemyType == EnemyType.Dash)
                {
                    rb.velocity = Vector2.zero; // Dash'i durdur
                    Vector2 recoilDir = (transform.position - collision.transform.position).normalized;
                    rb.AddForce(recoilDir * recoilForce * 2f, ForceMode2D.Impulse); // Çarpınca daha sert seksin
                }
            }
        }
    }
}