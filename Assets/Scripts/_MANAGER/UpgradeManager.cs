using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using static UpgradeItem;
using Unity.VisualScripting;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("UI")]
    public GameObject upgradePanel;
    public Button button1;
    public Button button2;
    public Button button3;
    public TextMeshProUGUI text1;
    public TextMeshProUGUI text2;
    public TextMeshProUGUI text3;

    [Header("Upgrade Pool")]
    public UpgradeItem[] allUpgrades; // Inspector'dan doldur!

    // Aktif silahların listesi
    private List<WeaponBase> activeWeapons = new List<WeaponBase>();
    private UpgradeItem[] currentOptions = new UpgradeItem[3];

    private void Awake()
    {
        if (Instance == null) Instance = this;
        // Paneli başlangıçta kapat
        if (upgradePanel != null) upgradePanel.SetActive(false);
    }

    private IEnumerator Start()
    {
        // UI eventlerini temizle ve ata
        button1.onClick.RemoveAllListeners();
        button2.onClick.RemoveAllListeners();
        button3.onClick.RemoveAllListeners();

        button1.onClick.AddListener(() => SelectUpgrade(0));
        button2.onClick.AddListener(() => SelectUpgrade(1));
        button3.onClick.AddListener(() => SelectUpgrade(2));

        yield return null;
    }

    private void Update()
    {
        // TEST: U tuşuna basınca panel aç
        if (Input.GetKeyDown(KeyCode.U)) OpenPanel();
    }

    // WeaponHandler her yeni silah oluşturduğunda buraya kaydettirir
    public void RegisterWeapon(WeaponBase w)
    {
        if (!activeWeapons.Contains(w))
        {
            activeWeapons.Add(w);
            // Yeni gelen silahın statlarını da ScriptableObject'ten alıp set edelim ki sıfırdan başlasın
            w.ApplyItemStats();
            Debug.Log("[UpgradeManager] Silah Kaydedildi: " + w.weaponData.weaponName);
        }
    }

    public void OpenPanel()
    {
        Time.timeScale = 0f; // Oyunu durdur
        GenerateUpgradeChoices();
        UpdateUI();
        upgradePanel.SetActive(true);
    }

    private void ClosePanel()
    {
        upgradePanel.SetActive(false);
        Time.timeScale = 1f; // Oyunu devam ettir
    }

    private void GenerateUpgradeChoices()
    {
        for (int i = 0; i < currentOptions.Length; i++) currentOptions[i] = null;

        if (allUpgrades == null || allUpgrades.Length == 0) return;

        List<UpgradeItem> pool = new List<UpgradeItem>(allUpgrades);

        for (int i = 0; i < 3; i++)
        {
            if (pool.Count == 0) break;
            int index = Random.Range(0, pool.Count);
            currentOptions[i] = pool[index];
            pool.RemoveAt(index);
        }
    }

    private void UpdateUI()
    {
        SetupButton(button1, text1, currentOptions[0]);
        SetupButton(button2, text2, currentOptions[1]);
        SetupButton(button3, text3, currentOptions[2]);
    }

    private void SetupButton(Button btn, TextMeshProUGUI txt, UpgradeItem item)
    {
        if (item != null)
        {
            txt.text = $"{item.upgradeName} (Lv.{item.level})";
            btn.interactable = true;
        }
        else
        {
            txt.text = "Boş";
            btn.interactable = false;
        }
    }

    private void SelectUpgrade(int index)
    {
        if (currentOptions[index] == null) return;
        ApplyUpgrade(currentOptions[index]);
        ClosePanel();
    }

    private void ApplyUpgrade(UpgradeItem item)
    {
        // Sahnedeki TÜM silahlara bu upgrade'i uygula
        foreach (WeaponBase weapon in activeWeapons)
        {
            if (weapon == null) continue;

            switch (item.upgradeType)
            {
                case UpgradeType.Damage:
                    weapon.damage *= (int)item.value;
                    break;

                case UpgradeType.Range:
                    weapon.range += item.value;
                    break;

                case UpgradeType.Radius:
                    weapon.radius += item.value;
                    break;

                case UpgradeType.AttackCooldown:
                    // Süreyi kısalt (Daha hızlı ateş) - Min 0.05 sn sınırı
                    weapon.attackCooldown = Mathf.Max(0.05f, weapon.attackCooldown - item.value);
                    break;

                case UpgradeType.WeaponLevel:
                    weapon.weaponLevel++;
                    break;
            }
        }

        item.level++;
        Debug.Log($"[UpgradeManager] Upgrade Yapıldı: {item.upgradeName}");
    }
}