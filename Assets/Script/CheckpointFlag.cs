using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CheckpointFlag : MonoBehaviour
{
    [Header("Görsel Ayarlarý")]
    [SerializeField] private SpriteRenderer flagSprite;
    [SerializeField] private float inactiveAlpha = 0.35f;
    [SerializeField] private float activeAlpha = 1f;

    [Header("Aktiflik")]
    [SerializeField] private bool isActive = false;

    private Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();

        if (flagSprite == null)
            flagSprite = GetComponent<SpriteRenderer>();

        SetInactiveVisual();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Activate();
    }

    public void Activate()
    {
        if (isActive) return;

        isActive = true;
        SetActiveVisual();

        // PlayerMovement içindeki OnTriggerEnter zaten checkpoint konumunu alýyor.
        // Bu script sadece bayraðýn görünüþünü deðiþtiriyor.

        Debug.Log("Checkpoint bayraðý aktif oldu!");
    }

    private void SetInactiveVisual()
    {
        if (flagSprite == null) return;

        Color c = flagSprite.color;
        c.a = inactiveAlpha;
        flagSprite.color = c;
    }

    private void SetActiveVisual()
    {
        if (flagSprite == null) return;

        Color c = flagSprite.color;
        c.a = activeAlpha;
        flagSprite.color = c;
    }
}