using UnityEngine;
using UnityEngine.SceneManagement;

public class OyunIciKontrol : MonoBehaviour
{
    // Diğer scriptlerin buraya kolayca ulaşması için Instance (Kopya) oluşturduk
    public static OyunIciKontrol Instance;

    // Menünün durumunu kontrol eden değişken
    public bool pauseAcikMi = false;

    void Awake()
    {
        Instance = this; // Kopya ataması
    }

    void Start()
    {
        // Oyun başlarken zamanın aktığından (%100) emin ol
        Time.timeScale = 1f;
        pauseAcikMi = false;
    }

    void Update()
    {
        // ESC tuşu artık bir "Aç/Kapat" (Toggle) düğmesi gibi çalışacak
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseAcikMi)
            {
                DevamEt(); // Menü açıksa Kapat
            }
            else
            {
                Durdur(); // Menü kapalıysa Aç
            }
        }
    }

    public void Durdur()
    {
        pauseAcikMi = true;

        // 1. Oyunun zamanını durdur (Fizikler ve hareketler donar)
        Time.timeScale = 0f;

        // 2. Pause sahnesini "Additive" (Üst üste) modda yükle
        SceneManager.LoadScene("PauseMenuScene", LoadSceneMode.Additive);

        Debug.Log("Pause Menüsü katman olarak yüklendi.");
    }

    public void DevamEt()
    {
        pauseAcikMi = false;

        // Zamanı tekrar akışına bırak
        Time.timeScale = 1f;

        // Üstteki Pause katmanını kaldır, oyun devam etsin
        SceneManager.UnloadSceneAsync("PauseMenuScene");

        Debug.Log("Pause Menüsü kapatıldı, oyuna devam ediliyor.");
    }
}