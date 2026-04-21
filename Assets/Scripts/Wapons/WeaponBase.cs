using UnityEngine;
using System.Collections.Generic;

public class WeaponBase : MonoBehaviour
{
    public WeaponItem weaponData;

    [Header("Runtime Stats")]
    public int damage;
    public float range;
    public float radius;
    public float projectileSpeed;
    public float attackCooldown;
    public int weaponLevel = 1;

    // --- YENİ DEĞİŞKENLER ---
    public int projectileCount;
    public float spreadAngle;

    private Transform firePoint;
    private Transform handPos;
    private SpriteRenderer sr;

    void Awake()
    {
        ApplyItemStats();
        firePoint = transform.Find("FirePoint");
        if (firePoint == null) firePoint = transform;

        sr = GetComponent<SpriteRenderer>();

        GameObject hp = GameObject.Find("HandPos");
        if (hp != null) handPos = hp.transform;
    }

    public void ApplyItemStats()
    {
        if (weaponData == null) return;
        damage = weaponData.damage;
        range = weaponData.range;
        radius = weaponData.radius;
        projectileSpeed = weaponData.projectileSpeed;
        attackCooldown = weaponData.attackCooldown;
        weaponLevel = weaponData.weaponLevel;

        // --- YENİ VERİLERİ ÇEKİYORUZ ---
        projectileCount = weaponData.projectileCount;
        spreadAngle = weaponData.spreadAngle;
    }

    void Update()
    {
        if (handPos != null) transform.position = handPos.position;

        if (weaponData.weaponType == WeaponType.Area ||
            weaponData.weaponType == WeaponType.Special)
        {
            UpdateAreaVisual();
        }
    }

    public void Fire()
    {
        switch (weaponData.weaponType)
        {
            case WeaponType.Ranged:
                FireProjectile(); // Artık burası Shotgun destekliyor
                break;
            case WeaponType.Melee:
                DoMelee();
                break;
            case WeaponType.Area:
            case WeaponType.Special:
                DoAreaDamage();
                break;
        }
    }

    // ... (DoMelee ve DoAreaDamage aynı kalacak, onları elleme) ...
    public void DoMelee()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        HashSet<GameObject> hitEnemies = new HashSet<GameObject>();
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    if (hitEnemies.Contains(enemy.gameObject)) continue;
                    hitEnemies.Add(enemy.gameObject);
                    enemy.TakeDamage(damage);
                }
            }
        }
    }

    public void DoAreaDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        HashSet<GameObject> hitEnemies = new HashSet<GameObject>();
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    if (hitEnemies.Contains(enemy.gameObject)) continue;
                    hitEnemies.Add(enemy.gameObject);
                    enemy.TakeDamage(damage);
                }
            }
        }
    }

    // -----------------------------------------------------------
    // SHOTGUN MANTIĞI EKLENMİŞ FIRE PROJECTILE
    // -----------------------------------------------------------
    public void FireProjectile()
    {
        // En yakın düşmanı hedef al
        EnemyHealth targetEnemy = GetSmartNearestEnemy();
        if (targetEnemy == null) return;

        if (weaponData.projectilePrefab != null)
        {
            // Hedefe giden ana yönü bul
            Vector2 baseDirection = (targetEnemy.transform.position - transform.position).normalized;

            // --- TEK MERMİ (PISTOL/SNIPER) ---
            if (projectileCount <= 1)
            {
                SpawnBullet(baseDirection, targetEnemy, projectileSpeed);
            }
            // --- ÇOKLU MERMİ (SHOTGUN) ---
            else
            {
                // Açıyı hesapla (-15 ile +15 arası gibi)
                float startAngle = -spreadAngle / 2f;

                // Sıfıra bölünme hatasını önlemek için kontrol
                float angleStep = spreadAngle / (projectileCount - 1);

                for (int i = 0; i < projectileCount; i++)
                {
                    // 1. Temel Açı: Matematiksel olarak eşit dağıt
                    float baseAngle = startAngle + (angleStep * i);

                    // 2. "Juice" (Rastgelelik): Her mermiye ufak bir sapma ekle (-5 ile +5 derece arası)
                    // Bu sayede mermiler robot gibi dümdüz gitmez, daha doğal saçılır.
                    float randomVariance = Random.Range(-5f, 5f);
                    float finalAngle = baseAngle + randomVariance;

                    // 3. Yönü Hesapla
                    Vector2 spreadDirection = Quaternion.Euler(0, 0, finalAngle) * baseDirection;

                    // 4. Hız Değişimi: Mermilerin hepsi aynı hızda gitmesin
                    // %85 ile %115 arasında rastgele bir hız veriyoruz.
                    float randomSpeed = projectileSpeed * Random.Range(0.85f, 1.15f);

                    SpawnBullet(spreadDirection, targetEnemy, randomSpeed);
                }
            }
        }
    }

    // Kod tekrarını önlemek için mermi oluşturmayı fonksiyona aldım
    void SpawnBullet(Vector2 dir, EnemyHealth target, float speed)
    {
        GameObject proj = Instantiate(weaponData.projectilePrefab, firePoint.position, Quaternion.identity);
        ProjectileController pc = proj.GetComponent<ProjectileController>();

        if (pc != null)
        {
            // Smart Targeting: Hasarı rezerve et
            if (target != null) target.RegisterIncomingDamage(damage);

            // Burada senin "projectileSpeed" yerine gönderdiğimiz "speed"i kullanıyoruz
            pc.Initialize(dir, speed, damage, "Enemy");
        }
    }
    // -----------------------------------------------------------

    public void UpdateAreaVisual()
    {
        if (sr == null) return;
        float diameter = radius * 2f;
        transform.localScale = new Vector3(diameter, diameter, 1f);
    }

    // ... (GetSmartNearestEnemy fonksiyonu aynı kalacak) ...
    private EnemyHealth GetSmartNearestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        EnemyHealth bestTarget = null;
        float closestDist = Mathf.Infinity;
        EnemyHealth fallbackTarget = null;
        float fallbackDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                if (enemy == null) continue;

                float dist = Vector2.Distance(transform.position, enemy.transform.position);

                if (enemy.IsMarkedForDeath())
                {
                    if (dist < fallbackDist)
                    {
                        fallbackDist = dist;
                        fallbackTarget = enemy;
                    }
                    continue;
                }

                if (dist < closestDist)
                {
                    closestDist = dist;
                    bestTarget = enemy;
                }
            }
        }
        return bestTarget != null ? bestTarget : fallbackTarget;
    }

    // ... (OnDrawGizmos ve ApplyItemStats zaten yukarıda var) ...
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (weaponData == null) return;
        if (weaponData.weaponType == WeaponType.Melee || weaponData.weaponType == WeaponType.Ranged)
            Gizmos.DrawWireSphere(transform.position, range);
        if (weaponData.weaponType == WeaponType.Area || weaponData.weaponType == WeaponType.Special)
            Gizmos.DrawWireSphere(transform.position, radius);
    }
}