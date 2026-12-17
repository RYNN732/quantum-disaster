using System.Collections; // Coroutine (zamanlayýcý) için gerekli
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // YENÝ: UI (Arayüz) elementlerini kullanmak için kütüphane

public class LevelExit : MonoBehaviour
{
    [Header("Ayarlar")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float fadeDuration = 2f; // Ekranýn kararma süresi

    [Header("UI (Arayüz) Ayarlarý")]
    [SerializeField] private Image fadeImage; // Kararacak olan siyah resim

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isTransitioning)
        {
            isTransitioning = true;

            // 1. Karakteri dondur
            collision.GetComponent<PlayerMovement>().enabled = false;
            collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            // 2. Siyah ekrana geçiþi ve sahne yüklemeyi baþlatan zamanlayýcýyý (Coroutine) tetikle
            StartCoroutine(FadeToBlackAndLoad());
        }
    }

    private IEnumerator FadeToBlackAndLoad()
    {
        // Eðer Inspector'dan siyah ekraný koyduysak yavaþça karartma iþlemini yap
        if (fadeImage != null)
        {
            float elapsedTime = 0f;
            Color c = fadeImage.color;

            // fadeDuration (örneðin 1.5 saniye) boyunca döngüyü çalýþtýr
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;

                // Resmin þeffaflýðýný (Alpha) 0'dan 1'e (tam siyah) doðru matematiksel olarak artýr
                c.a = Mathf.Clamp01(elapsedTime / fadeDuration);
                fadeImage.color = c;

                yield return null; // Bir sonraki kareyi bekle
            }
        }
        else
        {
            // Eðer UI eklemeyi unutursan hata vermesin, normal þekilde beklesin
            yield return new WaitForSeconds(fadeDuration);
        }

        // 3. Kararma iþlemi tamamen bitince yeni sahneyi yükle!
        SceneManager.LoadScene(nextSceneName);
    }
}