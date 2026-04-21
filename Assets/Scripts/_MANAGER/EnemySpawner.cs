using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

// Enum dışarıda (Hata vermemesi için)
public enum EnemyType
{
    Normal, Fast, Tank, Ranged, Boss
}

// WaveConfig ve EnemyInfo classlarını sildim (Senin projende zaten varmış)

public class EnemySpawner : MonoBehaviour
{
    [Header("WAVE AYARLARI")]
    public List<WaveConfig> waves;
    public float timeBetweenWaves = 3f;

    [Header("UI")]
    public TextMeshProUGUI waveText;

    private int waveNumber = 0;
    private int enemiesAlive = 0;

    // Cache
    private Camera mainCam;
    private Transform playerTransform;

    void Start()
    {
        mainCam = Camera.main;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        while (true)
        {
            // 1. Wave Bitiş Kontrolü
            if (waveNumber >= waves.Count)
            {
                Debug.Log("TÜM WAVELER BİTTİ!");
                if (waveText != null) waveText.text = "VICTORY!";
                yield break;
            }

            // 2. Hazırlık Süresi ve UI
            if (waveText != null)
            {
                waveText.text = $"Wave {waveNumber + 1} Başlıyor!";
                waveText.gameObject.SetActive(true);
            }

            yield return new WaitForSeconds(timeBetweenWaves);

            if (waveText != null)
                waveText.gameObject.SetActive(false);

            WaveConfig currentWave = waves[waveNumber];

            // 3. Toplam düşman sayısını hesapla
            enemiesAlive = 0;
            foreach (var info in currentWave.enemies)
            {
                enemiesAlive += info.count;
            }

            // 4. Spawn İşlemi (EKRANIN İÇİNDEN)
            foreach (var info in currentWave.enemies)
            {
                for (int i = 0; i < info.count; i++)
                {
                    SpawnEnemyInsideScreen(info.prefab);
                    // Düşmanlar üst üste binmesin diye minik gecikme
                    yield return new WaitForSeconds(Random.Range(0.1f, 0.3f));
                }
            }

            // 5. Düşmanların bitmesini bekle
            while (enemiesAlive > 0)
            {
                yield return null;
            }

            // 6. Wave Bitti: XP Toplama
            Debug.Log("Wave Bitti! XP'ler toplanıyor...");
            AutoCollectAllXp();

            waveNumber++;
        }
    }

    // --- EKRAN İÇİNDEN SPAWN ETME (GERİ DÖNDÜK) ---
    void SpawnEnemyInsideScreen(GameObject enemyPrefab)
    {
        if (mainCam == null) return;

        // 0.0 ile 1.0 arası ekranın tam içidir.
        // Tam kenarlara yapışmasın diye 0.1 ile 0.9 arası yapabilirsin istersen.
        float randomX = Random.Range(0f, 1f);
        float randomY = Random.Range(0f, 1f);

        Vector3 spawnViewportPos = new Vector3(randomX, randomY, 10f);
        Vector3 spawnWorldPos = mainCam.ViewportToWorldPoint(spawnViewportPos);
        spawnWorldPos.z = 0f;

        // PoolManager varsa onu kullan
        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.SpawnFromPool(enemyPrefab, spawnWorldPos, Quaternion.identity);
        }
        else
        {
            Instantiate(enemyPrefab, spawnWorldPos, Quaternion.identity);
        }
    }

    // Wave sonunda tüm XP'leri toplama
    void AutoCollectAllXp()
    {
        if (playerTransform == null) return;

        XpOrb[] allOrbs = FindObjectsOfType<XpOrb>();
        foreach (var orb in allOrbs)
        {
            orb.StartAutoCollect(playerTransform);
        }
    }

    public void OnEnemyKilled()
    {
        enemiesAlive--;
        if (enemiesAlive < 0) enemiesAlive = 0;
    }
}