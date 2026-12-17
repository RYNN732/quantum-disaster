using System.Collections;
using UnityEngine;

// Unity'nin bu objeye otomatik olarak bir AudioSource (Hoparlör) eklemesini saðlýyoruz
[RequireComponent(typeof(SpriteRenderer), typeof(AudioSource))]
public class SpawnPortal : MonoBehaviour
{
    [Header("Ayarlar")]
    public GameObject player;
    public float dropDelay = 0.5f;
    public float fadeOutDuration = 1.5f;

    [Header("Ses Ayarlarý")]
    public AudioClip portalSound; // Çalmasýný istediðimiz ses dosyasý (Kaset)

    private SpriteRenderer portalSr;
    private AudioSource audioSource; // Sesi çalacak bileþen (Hoparlör)

    void Awake()
    {
        portalSr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        StartCoroutine(PortalSequence());
    }

    IEnumerator PortalSequence()
    {
        // 0. PORTAL SESÝNÝ ÇAL! (Eðer Inspector'dan bir ses atandýysa)
        if (portalSound != null)
        {
            audioSource.PlayOneShot(portalSound);
        }

        // 1. Karakteri portalýn merkezine ýþýnla
        player.transform.position = transform.position;

        // 2. Karakter düþmesin diye fiziði dondur
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        PlayerMovement pm = player.GetComponent<PlayerMovement>();

        if (rb != null) rb.simulated = false;
        if (pm != null) pm.enabled = false;

        // 3. Portal açýlýrken bekle...
        yield return new WaitForSeconds(dropDelay);

        // 4. Karakteri serbest býrak!
        if (rb != null) rb.simulated = true;
        if (pm != null) pm.enabled = true;

        // 5. Sönerek kapanma...
        yield return StartCoroutine(FadeOutPortal());

        // 6. Portalý tamamen kapat
        gameObject.SetActive(false);
    }

    IEnumerator FadeOutPortal()
    {
        float startAlpha = portalSr.color.a;
        float elapsedTime = 0f;

        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, 0f, elapsedTime / fadeOutDuration);
            portalSr.color = new Color(portalSr.color.r, portalSr.color.g, portalSr.color.b, newAlpha);
            yield return null;
        }
    }
}