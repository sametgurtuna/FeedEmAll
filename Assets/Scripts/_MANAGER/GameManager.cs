using System;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Sahne yüklemek için şart!
using UnityEngine.UI; // UI işlemleri için

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Diğer scriptlerden kolay erişim için

    [Header("UI Bağlantıları")]
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel; // Game Over UI Panelini buraya atacağız

    private float gameTime;
    private bool isRunning = true;

    void Awake()
    {
        // Singleton yapısı: Her yerden GameManager.Instance diyerek ulaşabilirsin
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        gameTime = 0f;

        // Oyun yeniden başladığında zamanın aktığından emin ol
        Time.timeScale = 1f;

        // Başlangıçta Game Over ekranı kapalı olsun
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isRunning)
        {
            gameTime += Time.deltaTime;
            UpdateTimerText();
        }
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60F);
            int seconds = Mathf.FloorToInt(gameTime % 60F);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    // --- GAME OVER FONKSİYONLARI ---

    public void GameOver()
    {
        if (!isRunning) return; // Zaten oyun bittiyse tekrar çalıştırma

        isRunning = false;
        Debug.Log("Game Over!");

        // 1. Game Over panelini aç
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // 2. Oyunu dondur (Arka planda düşmanlar hareket etmesin)
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        // Zamanı tekrar normal hıza al (Yoksa oyun donuk başlar)
        Time.timeScale = 1f;

        // Mevcut sahneyi baştan yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkılıyor...");
        Application.Quit();
    }
}