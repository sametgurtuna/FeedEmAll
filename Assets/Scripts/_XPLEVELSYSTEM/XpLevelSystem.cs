using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XpLevelSystem : MonoBehaviour
{
    [Header("XP - Level Ayarları")]
    [SerializeField] private int level = 1;
    [SerializeField] private float currentXp = 0;
    [SerializeField] private float requiredXp = 100;
    public float xpIncreaseMultiplier = 1.2f;

    [Header("Upgrade Panel")]
    public GameObject upgradePanel;   // Inspector’dan verilecek

    void Start()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);
    }

    public void AddXp(float amount)
    {
        currentXp += amount;
        Debug.Log("Gained " + amount + " XP. Current XP: " + currentXp + "/" + requiredXp);

        while (currentXp >= requiredXp)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        currentXp -= requiredXp;
        requiredXp *= xpIncreaseMultiplier;

        Debug.Log("Leveled up to " + level + "! Next level requires " + requiredXp + " XP.");

        // --- LEVEL UP OLUNCA UPGRADE PANELİ AÇ ---
        OpenUpgradePanel();
    }

    void OpenUpgradePanel()
    {
        Time.timeScale = 0f;                     // oyun durdur
        if (upgradePanel != null)
            UpgradeManager.Instance.OpenPanel();
    }

    public void CloseUpgradePanel()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Time.timeScale = 1f;                     // oyun devam
    }
}
