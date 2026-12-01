using UnityEngine;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    public TextMeshProUGUI fpsText;

    void Update()
    {
        float fps = 1f / Time.unscaledDeltaTime;
        float frameTime = Time.unscaledDeltaTime * 1000f;
        fpsText.text = string.Format(LanguageManager.Text("performance.readout"), fps, frameTime,
            Application.targetFrameRate, Screen.currentResolution.refreshRateRatio.numerator);
    }
}
