using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Stats")]
    public float maxSpeed = 6f;
    public float acceleration = 60f;
    public float decceleration = 40f;
    public bool canMove = true;

    [Header("Visual Settings")]
    public Transform healthCanvas; // Can barını buraya sürükle
    public Vector3 healthBarOffset = new Vector3(0, 1.5f, 0); // Kafanın ne kadar üstünde duracak?
    
    public float bobbingSpeed = 15f;
    public float bobbingAmount = 0.1f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector3 originalScale; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; 
        rb.freezeRotation = true; 
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        originalScale = transform.localScale;

        // --- EN ÖNEMLİ KISIM: EVLATLIKTAN REDDETME ---
        // Can barını karakterin içinden çıkarıp sahneye atıyoruz (Parent = null)
        // Böylece karakter dönünce can barı dönmez.
        if (healthCanvas != null)
        {
            healthCanvas.SetParent(null); 
        }
    }

    void Update()
    {
        if (!canMove) 
        {
            moveInput = Vector2.zero;
            return;
        }

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;

        HandleVisuals(moveX);
    }

    // --- CAN BARI TAKİP SİSTEMİ ---
    // LateUpdate: Karakter hareketini bitirdikten sonra çalışır (Titremeyi önler)
    void LateUpdate()
    {
        if (healthCanvas != null)
        {
            // Can barını karakterin pozisyonu + offset kadar taşı
            healthCanvas.position = transform.position + healthBarOffset;
        }
    }

    void FixedUpdate()
    {
        if (moveInput.magnitude > 0.01f)
        {
            Vector2 targetVelocity = moveInput * maxSpeed;
            rb.velocity = Vector2.MoveTowards(rb.velocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            rb.velocity = Vector2.MoveTowards(rb.velocity, Vector2.zero, decceleration * Time.fixedDeltaTime);
        }
    }

    void HandleVisuals(float moveX)
    {
        // --- 1. FLIP (DÜZELTİLMİŞ VERSİYON) ---
        if (moveX != 0)
        {
            Vector3 newScale = transform.localScale;
            
            // DEĞİŞİKLİK BURADA: Başına EKSİ (-) koyduk.
            // Artık Sağa basınca Sola, Sola basınca Sağa çeviriyorsa bunu tersine çevirecek.
            newScale.x = -Mathf.Sign(moveX) * Mathf.Abs(originalScale.x);
            
            transform.localScale = newScale;
        }

        // --- 2. BOBBING (ZIPLAMA) ---
        if (moveInput.magnitude > 0.1f || rb.velocity.magnitude > 0.5f)
        {
            float wave = Mathf.Sin(Time.time * bobbingSpeed);
            float scaleChange = wave * bobbingAmount;
            
            Vector3 targetScale = new Vector3(
                Mathf.Sign(transform.localScale.x) * (Mathf.Abs(originalScale.x) + (scaleChange * -0.5f)), 
                originalScale.y + scaleChange, 
                originalScale.z
            );

            transform.localScale = targetScale;
        }
        else
        {
            Vector3 targetReset = new Vector3(
                Mathf.Sign(transform.localScale.x) * Mathf.Abs(originalScale.x), 
                originalScale.y, 
                originalScale.z
            );
            transform.localScale = Vector3.Lerp(transform.localScale, targetReset, Time.deltaTime * 10f);
        }
    }

    // --- TEMİZLİK ---
    // Karakter ölürse (Destroy olursa) can barı sahnede kalmasın, onu da sil.
    void OnDestroy()
    {
        if (healthCanvas != null)
        {
            Destroy(healthCanvas.gameObject);
        }
    }
}