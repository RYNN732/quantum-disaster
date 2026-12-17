using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GirisHikayeKontrolx : MonoBehaviour
{
    [Header("Geçiş Ayarları")]
    public float baslangicSiyahBekleme = 0.7f;
    public float kararmaHizi = 1.8f;
    public float butonGecikmeSuresi = 1.5f; // Fotoğraf geldikten sonra bekleme süresi
    public float butonAydinlanmaHizi = 2.5f; // Butonun belirme hızı (Ne kadar yüksek, o kadar hızlı)

    [Header("Sahne Ayarları")]
    public string sonrakiSahneAdi = "firstmap";

    [Header("UI Referansları")]
    public Image siyahPanel;
    public CanvasGroup gecButonuCanvasGroup; // Sahnendeki 'Geç' butonunun CanvasGroup'unu buraya sürükle
    public AudioSource arkaPlanMuzigi;

    private bool geciliyorMu = false;
    private float baslangicSesSeviyesi;

    void Start()
    {
        // Başlangıçta buton tamamen görünmez olsun
        if (gecButonuCanvasGroup != null)
        {
            gecButonuCanvasGroup.alpha = 0f;
            gecButonuCanvasGroup.interactable = false; // Tıklanamasın
            gecButonuCanvasGroup.blocksRaycasts = false; // Tıklamaları engellemesin
        }

        SetAlpha(1f);

        if (arkaPlanMuzigi != null)
        {
            baslangicSesSeviyesi = arkaPlanMuzigi.volume;
        }

        StartCoroutine(SahneAcilisi());
    }

    IEnumerator SahneAcilisi()
    {
        // 1. Siyah ekranda bekleme
        yield return new WaitForSeconds(baslangicSiyahBekleme);

        // 2. Ekranın yavaşça aydınlanması (Siyah panelin silinmesi)
        float alpha = 1f;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * kararmaHizi;
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(0f);

        // 3. Fotoğraf geldi, şimdi buton için bekleme
        yield return new WaitForSeconds(butonGecikmeSuresi);

        // 4. BEKLEME BİTTİ, BUTON YAVAŞÇA BELİRSİN
        if (gecButonuCanvasGroup != null)
        {
            // Tıklanabilir hale getir
            gecButonuCanvasGroup.interactable = true;
            gecButonuCanvasGroup.blocksRaycasts = true;

            // Alpha'yı yavaşça 0'dan 1'e çıkar
            float currentAlpha = 0f;
            while (currentAlpha < 1f)
            {
                currentAlpha += Time.deltaTime * butonAydinlanmaHizi;
                gecButonuCanvasGroup.alpha = currentAlpha;
                yield return null;
            }
            // Garantiye alalım
            gecButonuCanvasGroup.alpha = 1f;
        }
    }

    public void HikayeyiAtla()
    {
        if (geciliyorMu) return;

        // Geç butonuna tıklandığında hemen gizle (Hemen kaybolsun)
        if (gecButonuCanvasGroup != null)
        {
            gecButonuCanvasGroup.alpha = 0f;
            gecButonuCanvasGroup.interactable = false;
            gecButonuCanvasGroup.blocksRaycasts = false;
        }

        StartCoroutine(SonrakiSahneyeGec());
    }

    IEnumerator SonrakiSahneyeGec()
    {
        geciliyorMu = true;
        float alpha = siyahPanel.color.a;

        while (alpha < 1f)
        {
            alpha += Time.deltaTime * (kararmaHizi * 1.5f);
            SetAlpha(alpha);

            if (arkaPlanMuzigi != null)
            {
                arkaPlanMuzigi.volume = Mathf.Lerp(baslangicSesSeviyesi, 0f, alpha);
            }
            yield return null;
        }

        SetAlpha(1f);
        if (arkaPlanMuzigi != null) arkaPlanMuzigi.volume = 0f;

        SceneManager.LoadScene(sonrakiSahneAdi);
    }

    void SetAlpha(float a)
    {
        if (siyahPanel != null)
        {
            Color c = siyahPanel.color;
            c.a = a;
            siyahPanel.color = c;
        }
    }
}