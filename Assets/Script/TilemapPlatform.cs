using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapPlatform : MonoBehaviour
{
    public enum PlatformType
    {
        Yellow,
        Red
    }

    public PlatformType type;

    private Tilemap tilemap;
    private TilemapCollider2D col;

    public float transparentAlpha = 0.3f;
    public float solidAlpha = 1f;

    void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        col = GetComponent<TilemapCollider2D>();
    }

    void Start()
    {
        SetTransparent();
    }

    public void UpdateState(VisionManager.VisionMode mode)
    {
        bool active =
            (mode == VisionManager.VisionMode.Yellow && type == PlatformType.Yellow) ||
            (mode == VisionManager.VisionMode.Red && type == PlatformType.Red);

        if (active)
            SetSolid();
        else
            SetTransparent();
    }

    void SetSolid()
    {
        tilemap.color = new Color(1f, 1f, 1f, solidAlpha);

        if (col != null)
            col.enabled = true;
    }

    void SetTransparent()
    {
        tilemap.color = new Color(1f, 1f, 1f, transparentAlpha);

        if (col != null)
            col.enabled = false;
    }
}