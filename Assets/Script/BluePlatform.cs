using UnityEngine;
using UnityEngine.Tilemaps;

public class BlueTilemap : MonoBehaviour
{
    private Tilemap tilemap;
    private TilemapCollider2D col;

    [Header("Zaman Ayarlarý")]
    public float minActiveTime = 1f; // Minimum aktif kalma süresi
    public float maxActiveTime = 3f; // Maksimum aktif kalma süresi
    public float inactiveTime = 1.5f; // Þeffaf (kapalý) kalma süresi

    private float timer;
    private bool isActive;

    public float transparentAlpha = 0.3f;
    public float solidAlpha = 1f;

    void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        col = GetComponent<TilemapCollider2D>();
    }

    void Start()
    {
        isActive = false;
        timer = inactiveTime;
        SetState();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            isActive = !isActive; // Durumu tersine çevir

            // Eðer platform görünür duruma geçiyorsa, 1 ile 3 saniye arasý rastgele bir süre seç
            if (isActive)
            {
                timer = Random.Range(minActiveTime, maxActiveTime);
            }
            // Eðer platform þeffaf duruma geçiyorsa, sabit kapalý kalma süresini kullan
            else
            {
                timer = inactiveTime;
            }

            SetState();
        }
        if (isActive && timer < 0.5f)
        {
            float blink = Mathf.PingPong(Time.time * 10f, 1f);

            float alpha = Mathf.Lerp(0.5f, 1f, blink); // 0.5 ile 1 arasý

            tilemap.color = new Color(1f, 1f, 1f, alpha);
        }
    }

    void SetState()
    {
        tilemap.color = new Color(1f, 1f, 1f, isActive ? solidAlpha : transparentAlpha);

        if (col != null)
            col.enabled = isActive;
    }
}