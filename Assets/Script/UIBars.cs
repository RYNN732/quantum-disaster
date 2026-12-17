using UnityEngine;
using UnityEngine.UI;

public class UIBars : MonoBehaviour
{
    public VisionManager vision;

    public Image yellowBar;
    public Image redBar;

    void Update()
    {
        float y = vision.yellowTime / vision.maxTime;
        float r = vision.redTime / vision.maxTime;

        yellowBar.fillAmount = y;
        redBar.fillAmount = r;
    }
}