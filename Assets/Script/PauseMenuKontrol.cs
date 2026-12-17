using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuKontrol : MonoBehaviour
{
    [Header("UI Elemanları")]
    public Slider sesSlider;

    void Start()
    {
        // Menü açıldığında, slider'ın konumu oyunun o anki ses seviyesine gelsin
        if (sesSlider != null)
        {
            sesSlider.value = AudioListener.volume;
        }

        // Oyunun durduğundan %100 emin olmak için zamanı burada da donduruyoruz
        Time.timeScale = 0f;
    }

    // ==========================================
    // --- BUTON FONKSİYONLARI ---
    // ==========================================

    public void OyunaDevamEt()
    {
        // --- YENİ GÜNCELLEME ---
        // Sadece menüyü kapatmak yerine asıl yöneticiye haber veriyoruz.
        // Böylece ESC tuşunun kontrolcü mantığı bozulmuyor.
        if (OyunIciKontrol.Instance != null)
        {
            OyunIciKontrol.Instance.DevamEt();
        }
        else
        {
            // Güvenlik önlemi: Eğer sahnede OyunIciKontrol yoksa eski yöntemle kapat
            Time.timeScale = 1f;
            SceneManager.UnloadSceneAsync("PauseMenuScene");
        }
    }

    public void AnaMenuyeDon()
    {
        Time.timeScale = 1f; // Zamanı normale döndür ki ana menü donuk başlamasın
        SceneManager.LoadScene(0); // 0. indeks Build Settings'teki Ana Menü sahnendir
    }

    public void YenidenBaslat()
    {
        Time.timeScale = 1f; // Zamanı normale döndür

        // Additive (üst üste) yükleme yaptığımız için aktif sahne hala alttaki oyun sahnesidir.
        // Bu kod, alttaki oyunu bulur ve baştan yükler.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ==========================================
    // --- AYAR FONKSİYONLARI ---
    // ==========================================

    public void SesSeviyesiniAyarla(float deger)
    {
        AudioListener.volume = deger;
    }

    public void GrafikKalitesiAyarla(int indeks)
    {
        QualitySettings.SetQualityLevel(indeks);
    }

    public void TamEkranYap(bool tamEkranMi)
    {
        Screen.fullScreen = tamEkranMi;
    }
}