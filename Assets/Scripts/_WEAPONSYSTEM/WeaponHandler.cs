using UnityEngine;
using System.Collections.Generic;

public class WeaponHandler : MonoBehaviour
{
    public WeaponItem[] equippedWeapons;

    private float[] cooldownTimers;
    private GameObject[] weaponInstances;
    private WeaponBase[] weaponBases;

    void Start()
    {
        // Arrayleri başlat
        cooldownTimers = new float[equippedWeapons.Length];
        weaponInstances = new GameObject[equippedWeapons.Length];
        weaponBases = new WeaponBase[equippedWeapons.Length];

        for (int i = 0; i < equippedWeapons.Length; i++)
        {
            WeaponItem weaponItem = equippedWeapons[i];
            if (weaponItem == null) continue;

            if (weaponItem.visualPrefab != null)
            {
                // Silahı oluştur
                GameObject go = Instantiate(weaponItem.visualPrefab, transform);
                go.transform.localPosition = Vector3.zero;
                go.name = weaponItem.weaponName;

                weaponInstances[i] = go;

                WeaponBase wb = go.GetComponent<WeaponBase>();
                if (wb != null)
                {
                    wb.weaponData = weaponItem;
                    weaponBases[i] = wb;

                    // UpgradeManager'a bu silahı kaydet ki upgrade alabilsin
                    if (UpgradeManager.Instance != null)
                    {
                        UpgradeManager.Instance.RegisterWeapon(wb);
                    }
                }
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < equippedWeapons.Length; i++)
        {
            WeaponBase wb = weaponBases[i];
            if (wb == null) continue;

            cooldownTimers[i] -= Time.deltaTime;

            if (cooldownTimers[i] <= 0f)
            {
                // Ateş et
                wb.Fire();

                // --- KRİTİK DÜZELTME BURASI ---
                // Eskiden: weaponData.attackCooldown (Sabit dosya verisi)
                // Şimdi: wb.attackCooldown (Upgrade edilmiş canlı veri)
                cooldownTimers[i] = wb.attackCooldown;
            }
        }
    }

    // Gizmos çizimi (Menzilleri görmek için)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (equippedWeapons == null) return;

        for (int i = 0; i < equippedWeapons.Length; i++)
        {
            WeaponItem weapon = equippedWeapons[i];
            if (weapon == null) continue;

            // Runtime'da gerçek pozisyonları, editörde merkez pozisyonu göster
            Vector3 center = Application.isPlaying && weaponInstances != null && weaponInstances[i] != null
                ? weaponInstances[i].transform.position
                : transform.position;

            if (weapon.weaponType == WeaponType.Melee || weapon.weaponType == WeaponType.Ranged)
                Gizmos.DrawWireSphere(center, weapon.range);

            if (weapon.weaponType == WeaponType.Area || weapon.weaponType == WeaponType.Special)
                Gizmos.DrawWireSphere(center, weapon.radius);
        }
    }
}