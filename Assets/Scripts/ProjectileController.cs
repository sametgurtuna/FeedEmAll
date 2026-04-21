using UnityEngine;
using System.Collections;

public class ProjectileController : MonoBehaviour
{
    private Vector2 moveDirection;
    private float speed;
    private int damage;
    private string targetTag;
    private float lifetime = 5f;
    private bool hasHit = false;
    private TrailRenderer trail;

    // PERFORMANCE: Kamerayı sürekli aramayalım, hafızaya atalım.
    private Camera mainCam;

    void Awake()
    {
        trail = GetComponent<TrailRenderer>();
        mainCam = Camera.main; // Kamerayı bul ve sakla
    }

    void OnEnable()
    {
        hasHit = false;
        if (trail != null) trail.Clear();
    }

    public void Initialize(Vector2 dir, float spd, int dmg, string tagToHit)
    {
        moveDirection = dir;
        speed = spd;
        damage = dmg;
        targetTag = tagToHit;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        StopAllCoroutines();
        StartCoroutine(ReturnToPoolAfterLifeTime());
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // *** YENİ EKLENEN KISIM: EKRAN SINIRI KONTROLÜ ***
        CheckIfOffScreen();
    }

    void CheckIfOffScreen()
    {
        if (mainCam == null) return;

        // Merminin ekrandaki konumu (0 ile 1 arası değer verir)
        // 0.5, 0.5 tam ortadır. 
        // 0'dan küçük veya 1'den büyükse ekran dışıdır.
        Vector3 viewPos = mainCam.WorldToViewportPoint(transform.position);

        // Biraz pay bırakıyoruz (-0.1f ve 1.1f) ki mermi tam sınırdayken "pıt" diye yok olmasın,
        // tamamen çıktıktan sonra yok olsun.
        if (viewPos.x < -0.1f || viewPos.x > 1.1f || viewPos.y < -0.1f || viewPos.y > 1.1f)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }

    IEnumerator ReturnToPoolAfterLifeTime()
    {
        yield return new WaitForSeconds(lifetime);
        if (gameObject.activeSelf)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        bool hitSomething = false;

        if (collision.CompareTag(targetTag))
        {
            // ... (Buralar senin eski kodunla aynı) ...
            if (targetTag == "Enemy")
            {
                var enemyHealth = collision.GetComponent<EnemyHealth>();
                if (enemyHealth != null) { enemyHealth.TakeDamage(damage); hitSomething = true; }
            }
            else if (targetTag == "Player")
            {
                var playerHealth = collision.GetComponent<PlayerHealth>();
                if (playerHealth != null) { playerHealth.TakeDamage(damage); hitSomething = true; }
            }
        }
        else if (collision.CompareTag("Wall"))
        {
            hitSomething = true;
        }

        if (hitSomething)
        {
            hasHit = true;
            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }
}