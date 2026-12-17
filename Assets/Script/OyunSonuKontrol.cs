using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class OyunSonuKontrol : MonoBehaviour
{
    [Header("Ayarlar")]
    public float kararmaHizi = 4f;
    public float baslangicBeklemeSuresi = 1.5f;
    public string anaMenuSahneAdi = "MainMenu";

    [Header("UI Referanslarý")]
    public Image siyahEkran;
    public Image oyunLogosu;
    public TextMeshProUGUI sonYazisi;
    public Button donusButonu;
    public GameObject gecButonu;

    [Header("Ses Ayarlarý")]
    public AudioSource sonMuzik;

    private CanvasGroup butonGrup;
    private float baslangicSesSeviyesi;
    private bool gecisBasladiMi = false;

    void Start()
    {
        // Geç butonunu baþlangýçta gizle ki siyah ekranýn üstünde görünmesin
        if (gecButonu != null)
        {
            gecButonu.SetActive(false);
        }

        siyahEkran.gameObject.SetActive(true);
        SetAlpha(siyahEkran, 1f);

        SetAlpha(oyunLogosu, 0f);
        SetAlpha(sonYazisi, 0f);

        if (donusButonu.gameObject.GetComponent<CanvasGroup>() == null)
            butonGrup = donusButonu.gameObject.AddComponent<CanvasGroup>();
        else
            butonGrup = donusButonu.gameObject.GetComponent<CanvasGroup>();

        butonGrup.alpha = 0f;
        donusButonu.interactable = false;

        if (sonMuzik != null)
        {
            baslangicSesSeviyesi = sonMuzik.volume;
            sonMuzik.Play();
        }

        StartCoroutine(SahneAcilisSekansi());
    }

    IEnumerator SahneAcilisSekansi()
    {
        // 1. Siyah ekranda bekle
        yield return new WaitForSeconds(baslangicBeklemeSuresi);

        // 2. Ekraný aydýnlat (Çizgi romaný göster)
        yield return StartCoroutine(FadeOut(siyahEkran));

        // 3. Ekran tamamen aydýnlandýktan sonra Geç butonunu görünür yap
        if (gecButonu != null)
        {
            gecButonu.SetActive(true);
        }
    }

    public void AfterCreditsGecis()
    {
        if (gecisBasladiMi) return;
        gecisBasladiMi = true;

        // Geç butonuna basýlýnca hemen gizle
        if (gecButonu != null)
        {
            gecButonu.SetActive(false);
        }

        StartCoroutine(SonSahneSekansi());
    }

    IEnumerator SonSahneSekansi()
    {
        yield return StartCoroutine(FadeIn(siyahEkran));

        StartCoroutine(FadeIn(oyunLogosu));
        yield return new WaitForSeconds(0.4f);

        StartCoroutine(FadeInText(sonYazisi));
        yield return new WaitForSeconds(0.4f);

        StartCoroutine(FadeInCanvasGroup(butonGrup));
        donusButonu.interactable = true;
    }

    public void AnaMenuyeDon()
    {
        StartCoroutine(MuzikVeSahneKapat());
    }

    IEnumerator MuzikVeSahneKapat()
    {
        float gecenSure = 0f;
        float kapanisHizi = 2f;

        while (gecenSure < 1f)
        {
            gecenSure += Time.deltaTime * kapanisHizi;

            if (sonMuzik != null)
            {
                sonMuzik.volume = Mathf.Lerp(baslangicSesSeviyesi, 0f, gecenSure);
            }
            yield return null;
        }

        SceneManager.LoadScene(anaMenuSahneAdi);
    }

    IEnumerator FadeIn(Graphic graphic)
    {
        float alpha = graphic.color.a;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * kararmaHizi;
            SetAlpha(graphic, alpha);
            yield return null;
        }
    }

    IEnumerator FadeOut(Graphic graphic)
    {
        float alpha = graphic.color.a;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * kararmaHizi;
            SetAlpha(graphic, alpha);
            yield return null;
        }
    }

    IEnumerator FadeInText(TextMeshProUGUI text)
    {
        float alpha = text.color.a;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * kararmaHizi;
            Color c = text.color;
            c.a = alpha;
            text.color = c;
            yield return null;
        }
    }

    IEnumerator FadeInCanvasGroup(CanvasGroup cg)
    {
        float alpha = cg.alpha;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * kararmaHizi;
            cg.alpha = alpha;
            yield return null;
        }
    }

    private void SetAlpha(Graphic graphic, float alpha)
    {
        Color c = graphic.color;
        c.a = alpha;
        graphic.color = c;
    }
}