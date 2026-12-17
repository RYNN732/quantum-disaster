using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menü Panelleri")]
    public GameObject anaMenuPaneli;
    public GameObject ayarlarPaneli;

    [Header("Ses Ayarları")]
    public Slider sesSlider;
    public AudioSource sfxHoparlor;
    public AudioClip butonSesi;
    public AudioClip uzerineGelmeSesi;

    [Header("Geçiş Ayarları")]
    public float gecisSuresi = 0.2f;

    void Start()
    {
        // --- BURASI YENİ EKLENEN KISIM (FPS VE VSYNC AYARI) ---
        QualitySettings.vSyncCount = 0; // VSync kapat (FPS'i serbest bırak)
        Application.targetFrameRate = 60; // Oyunu 60 FPS'e sabitle
        // -----------------------------------------------------

        if (sesSlider != null) sesSlider.value = AudioListener.volume;

        anaMenuPaneli.SetActive(true);
        ayarlarPaneli.SetActive(false);

        CanvasGroup cg = anaMenuPaneli.GetComponent<CanvasGroup>();
        if (cg != null) { cg.alpha = 1; cg.interactable = true; cg.blocksRaycasts = true; }
    }

    public void ButonSesiCal()
    {
        if (sfxHoparlor != null && butonSesi != null) sfxHoparlor.PlayOneShot(butonSesi);
    }

    public void UzerineGelmeSesiCal()
    {
        if (sfxHoparlor != null && uzerineGelmeSesi != null) sfxHoparlor.PlayOneShot(uzerineGelmeSesi);
    }

    public void AyarlariAc()
    {
        ButonSesiCal();
        StartCoroutine(PanelGecisiYAP(anaMenuPaneli, ayarlarPaneli));
    }

    public void AyarlariKapat()
    {
        ButonSesiCal();
        StartCoroutine(PanelGecisiYAP(ayarlarPaneli, anaMenuPaneli));
    }

    // =======================================================
    // --- GENEL AYARLAR (SES, EKRAN, GRAFİK) ---
    // =======================================================

    public void SesSeviyesiniAyarla(float sesDegeri)
    {
        AudioListener.volume = sesDegeri;
    }

    public void TamEkranYap(bool tamEkranMi)
    {
        Screen.fullScreen = tamEkranMi;
    }

    public void GrafikKalitesiAyarla(int kaliteIndeksi)
    {
        QualitySettings.SetQualityLevel(kaliteIndeksi);
        Debug.Log("Sistem Grafik Kalitesi: " + QualitySettings.GetQualityLevel() + " olarak ayarlandı.");
    }

    // =======================================================
    // --- GECİKMELİ SAHNE GEÇİŞLERİ ---
    // =======================================================

    public void OyunuBaslat()
    {
        ButonSesiCal();
        StartCoroutine(GecikmeliSahneYukle(1));
    }

    public void OyundanCik()
    {
        ButonSesiCal();
        StartCoroutine(GecikmeliCikisYap());
    }

    IEnumerator GecikmeliSahneYukle(int sahneIndex)
    {
        yield return new WaitForSeconds(0.4f);
        SceneManager.LoadScene(sahneIndex);
    }

    IEnumerator GecikmeliCikisYap()
    {
        yield return new WaitForSeconds(0.4f);
        Application.Quit();
        Debug.Log("Oyundan Çıkış Yapıldı!");
    }

    // =======================================================

    IEnumerator PanelGecisiYAP(GameObject kapanan, GameObject acilan)
    {
        CanvasGroup kapananCG = kapanan.GetComponent<CanvasGroup>();
        CanvasGroup acilanCG = acilan.GetComponent<CanvasGroup>();

        if (kapananCG != null)
        {
            kapananCG.interactable = false;
            kapananCG.blocksRaycasts = false;
            while (kapananCG.alpha > 0)
            {
                kapananCG.alpha -= Time.deltaTime / gecisSuresi;
                yield return null;
            }
        }
        kapanan.SetActive(false);

        acilan.SetActive(true);
        if (acilanCG != null)
        {
            acilanCG.alpha = 0;
            while (acilanCG.alpha < 1)
            {
                acilanCG.alpha += Time.deltaTime / gecisSuresi;
                yield return null;
            }
            acilanCG.interactable = true;
            acilanCG.blocksRaycasts = true;
        }
    }
}