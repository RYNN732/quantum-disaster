using UnityEngine;

public class VisionManager : MonoBehaviour
{
    float inputCooldown = 0.4f;
    float lastInputTime = -999f;
    public enum VisionMode
    {
        None,
        Yellow,
        Red
    }

    public VisionMode currentMode = VisionMode.None;

    [Header("Time Settings")]
    public float maxTime = 3f;
    public float yellowTime;
    public float redTime;

    private TilemapPlatform[] platforms;

    void Start()
    {
        yellowTime = maxTime;
        redTime = maxTime;

        platforms = FindObjectsOfType<TilemapPlatform>();

        UpdateAll();
    }

    void Update()
    {
        HandleInput();
        HandleTime();
    }

    void HandleInput()
    {
        if (Time.time - lastInputTime < inputCooldown)
            return;

        // SOL TIK
        if (Input.GetMouseButtonDown(0))
        {
            if (currentMode == VisionMode.Yellow)
                currentMode = VisionMode.None;
            else
                currentMode = VisionMode.Yellow;

            lastInputTime = Time.time;
            UpdateAll();
        }

        // SAÐ TIK
        if (Input.GetMouseButtonDown(1))
        {
            if (currentMode == VisionMode.Red)
                currentMode = VisionMode.None;
            else
                currentMode = VisionMode.Red;

            lastInputTime = Time.time;
            UpdateAll();
        }
    }

    void HandleTime()
    {
        float dt = Time.deltaTime;

        if (currentMode == VisionMode.Yellow)
        {
            yellowTime -= dt;
            redTime += dt;

            if (yellowTime <= 0f)
            {
                yellowTime = 0f;
                currentMode = VisionMode.None;
                UpdateAll();
            }
        }
        else if (currentMode == VisionMode.Red)
        {
            redTime -= dt;
            yellowTime += dt;

            if (redTime <= 0f)
            {
                redTime = 0f;
                currentMode = VisionMode.None;
                UpdateAll();
            }
        }
        else
        {
            yellowTime += dt;
            redTime += dt;
        }

        yellowTime = Mathf.Clamp(yellowTime, 0f, maxTime);
        redTime = Mathf.Clamp(redTime, 0f, maxTime);
    }

    void UpdateAll()
    {
        foreach (var p in platforms)
        {
            p.UpdateState(currentMode);
        }
    }
}