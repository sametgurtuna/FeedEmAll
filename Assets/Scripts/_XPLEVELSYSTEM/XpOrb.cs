using UnityEngine;
using DG.Tweening;

public class XpOrb : MonoBehaviour
{
    public float xpAmount = 25f;
    private bool isAutoCollecting = false; // Toplanma süreci başladı mı?
    private bool startHoming = false;      // Takip hareketi başladı mı?
    private Transform targetPlayer;

    [Header("Visual Settings")]
    public float fixedScale = 0.4f;
    
    [Header("Movement Settings")]
    public float initialSpeed = 5f;
    public float acceleration = 25f; // Her saniye ne kadar hızlansın
    private float currentSpeed;

    // --- POOL RESETLEME ---
    private void OnEnable()
    {
        isAutoCollecting = false;
        startHoming = false; // Takibi kapat
        targetPlayer = null;
        currentSpeed = initialSpeed;

        transform.DOKill();
        transform.localScale = Vector3.one * fixedScale;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }

    private void Update()
    {
        // Eğer takip modu açıldıysa ve oyuncu hala varsa
        if (startHoming && targetPlayer != null)
        {
            // 1. Hızı arttır (Acceleration) - Mermi gibi hızlansın
            currentSpeed += acceleration * Time.deltaTime;

            // 2. Oyuncunun ŞU ANKİ konumuna doğru hareket et
            transform.position = Vector3.MoveTowards(transform.position, targetPlayer.position, currentSpeed * Time.deltaTime);

            // 3. Oyuncuya çok yaklaştıysa XP'yi ver
            float distance = Vector3.Distance(transform.position, targetPlayer.position);
            if (distance < 0.5f)
            {
                GiveXpAndReturn();
            }
        }
        // Eğer oyuncu bir şekilde yok olduysa veya öldüyse orbu yok et
        else if (startHoming && targetPlayer == null)
        {
            GiveXpAndReturn(); 
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isAutoCollecting) return;

        if (other.CompareTag("Player"))
        {
            Collect(other.transform, 0f);
        }
    }

    public void StartAutoCollect(Transform player)
    {
        if (isAutoCollecting) return;

        float randomDelay = Random.Range(0f, 0.25f);
        Collect(player, randomDelay);
    }

    void Collect(Transform player, float delay)
    {
        isAutoCollecting = true;
        targetPlayer = player;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // --- DOTWEEN SADECE GÖRSEL EFEKT İÇİN KALIYOR ---
        Sequence seq = DOTween.Sequence();

        // 1. Rastgele bekleme
        if (delay > 0) seq.PrependInterval(delay);

        // 2. "Anticipation" (Gerilme) Efekti
        // Orb hafifçe büyüyüp yukarı kalksın "Ben geliyorum!" desin.
        seq.Append(transform.DOScale(fixedScale * 1.3f, 0.3f).SetEase(Ease.OutBack));
        
        // 3. Animasyon bitince TAKİBİ BAŞLAT (Update devralır)
        seq.OnComplete(() =>
        {
            startHoming = true; // Artık Update fonksiyonu çalışacak
        });

        // 4. Takip sırasında küçülme efekti (Giderken yavaşça yok olsun istersen)
        // startHoming başladığı an buna da başla
        seq.InsertCallback(delay + 0.3f, () => 
        {
            transform.DOScale(0.2f, 0.5f); // Giderken biraz küçülsün ama yok olmasın
        });
    }

    void GiveXpAndReturn()
    {
        // Orb işini bitirdi, takibi durdur
        startHoming = false; 

        if (targetPlayer != null && targetPlayer.gameObject.activeInHierarchy)
        {
            XpLevelSystem xp = targetPlayer.GetComponent<XpLevelSystem>();
            if (xp != null) xp.AddXp(xpAmount);
        }

        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}