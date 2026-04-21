using UnityEngine;
using TMPro;
using DG.Tweening;

public class ComboManager : MonoBehaviour
{
    public static ComboManager Instance;

    [Header("UI Ayarları")]
    public TextMeshProUGUI comboText; // Ekranda görünecek "x15 COMBO" yazısı
    public float punchScale = 0.5f;   // Zıplama şiddeti
    public float shakeStrength = 0.5f; // Titreme şiddeti

    [Header("Logic Ayarları")]
    public float comboTimeout = 3.0f; // Kaç saniye vurmazsa combo silinsin?

    private int currentCombo = 0;
    private float comboTimer;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        // Başlangıçta combo yazısını gizle
        if (comboText != null)
            comboText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (currentCombo > 0)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0)
            {
                EndCombo();
            }
        }
    }

    public void AddCombo()
    {
        // İlk vuruşta yazıyı aç
        if (currentCombo == 0)
        {
            if (comboText != null)
            {
                comboText.gameObject.SetActive(true);
                comboText.alpha = 1f; // Görünür yap
            }
        }

        currentCombo++;
        comboTimer = comboTimeout; // Süreyi resetle (süreyi başa sar)

        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        if (comboText == null) return;

        // Yazıyı güncelle
        comboText.text = "x" + currentCombo + " COMBO!";

        // --- JUICE KISMI (DOTWEEN) ---

        // 1. Önceki animasyonları temizle ki üst üste binip saçmalamasın
        comboText.transform.DOKill(true);

        // 2. Punch Scale: Yazı anlık büyüp küçülsün (Zıplama efekti)
        // Vector3.one (Normal boyut) üzerine ekleme yapar.
        comboText.transform.DOPunchScale(Vector3.one * punchScale, 0.2f, 10, 1);

        // 3. Hafif bir rotasyon titreşimi (Darbe hissi)
        comboText.transform.DOPunchRotation(Vector3.forward * 15f * shakeStrength, 0.2f);

        // 4. Renk değişimi (Opsiyonel): Combo arttıkça renk kızarabilir
        // Basit tutmak için her vuruşta beyazdan sarıya parlasın
        comboText.color = Color.white;
        comboText.DOColor(Color.yellow, 0.1f).From();
    }

    void EndCombo()
    {
        currentCombo = 0;

        if (comboText != null)
        {
            // Yazıyı aniden kapatmak yerine yavaşça sönerek kapat (Fade Out)
            comboText.DOFade(0f, 0.5f).OnComplete(() =>
            {
                comboText.gameObject.SetActive(false);
            });
        }
    }
}