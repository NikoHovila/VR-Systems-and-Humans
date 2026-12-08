using System.Runtime.InteropServices;
using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public sealed class CardboardRestartOverlay : MonoBehaviour
{
    private const int NativeWidgetCount = 4;
    private const int RestartWidgetIndex = 3;
    private const int ButtonSizeDp = 42;
    private const int ButtonPaddingDp = 9;
    private const int ButtonSpacingDp = 8;
    private const string StartSceneName = "StoryBookStart";

    private static Texture2D restartIcon;
    private static bool restartStarted;

    private RectInt restartTouchRect;
    private RectInt restartRenderRect;
    private Rect cachedSafeArea;
    private bool widgetConfigured;

    public static void Install(GameObject host)
    {
        if (host == null)
        {
            Debug.LogWarning("Cannot install the Cardboard restart widget without a scene manager.");
            return;
        }

        if (host.GetComponent<CardboardRestartOverlay>() != null)
            return;

        restartStarted = false;
        host.AddComponent<CardboardRestartOverlay>();
    }

    private void LateUpdate()
    {
        if (Application.isEditor || !Application.isMobilePlatform || !UnityEngine.XR.XRSettings.isDeviceActive)
            return;

        if (restartIcon == null)
            restartIcon = CreateRestartIcon();

        if (!widgetConfigured || cachedSafeArea != Screen.safeArea)
            ConfigureWidgetRects();

        SetNativeWidgetCount(NativeWidgetCount);
        SetNativeWidgetParams(
            RestartWidgetIndex,
            restartIcon.GetNativeTexturePtr(),
            restartRenderRect.x,
            restartRenderRect.y,
            restartRenderRect.width,
            restartRenderRect.height);

        if (WasRestartWidgetPressed())
            RestartGame();
    }

    private void ConfigureWidgetRects()
    {
        RectInt gearRect = Widget.GearButtonRect;
        Rect safeArea = Screen.safeArea;
        float dpScale = Screen.dpi > 0f ? Screen.dpi / 160f : 1f;
        int size = gearRect.width > 0 ? gearRect.width : Mathf.Max(1, (int)(dpScale * ButtonSizeDp));
        int spacing = (int)(dpScale * ButtonSpacingDp);
        int padding = (int)(dpScale * ButtonPaddingDp);
        int gearX = gearRect.width > 0 ? gearRect.x : (int)safeArea.xMax - size;
        int gearY = gearRect.width > 0 ? gearRect.y : (int)safeArea.yMax - size;

        restartTouchRect = new RectInt(
            gearX,
            gearY - size - spacing,
            size,
            size);

        restartRenderRect = new RectInt(
            restartTouchRect.x - (int)safeArea.xMin + padding,
            restartTouchRect.y - (int)safeArea.yMin + padding,
            Mathf.Max(1, size - padding * 2),
            Mathf.Max(1, size - padding * 2));

        cachedSafeArea = safeArea;
        widgetConfigured = true;
    }

    private bool WasRestartWidgetPressed()
    {
        Touchscreen touchScreen = Touchscreen.current;
        if (touchScreen == null)
            return false;

        if (!touchScreen.enabled)
            InputSystem.EnableDevice(touchScreen);

        if (touchScreen.touches.Count == 0)
            return false;

        TouchControl touch = touchScreen.touches[0];
        if (touch.phase.ReadValue() != UnityEngine.InputSystem.TouchPhase.Began)
            return false;

        Vector2Int touchPosition = Vector2Int.RoundToInt(touch.position.ReadValue());
        return restartTouchRect.Contains(touchPosition);
    }

    private static void RestartGame()
    {
        if (restartStarted)
            return;

        if (!Application.CanStreamedLevelBeLoaded(StartSceneName))
        {
            Debug.LogError($"Restart failed: '{StartSceneName}' is not included in the enabled build scenes.");
            return;
        }

        restartStarted = true;
        SceneManager.ResetVisitCountsForNewGame();
        UnityEngine.SceneManagement.SceneManager.LoadScene(StartSceneName);
    }

    private static Texture2D CreateRestartIcon()
    {
        const int textureSize = 64;
        const int samplesPerAxis = 4;
        Vector2 center = Vector2.one * (textureSize * 0.5f);
        Vector2 direction = new Vector2(1f, 1f).normalized;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        Vector2 tip = center + direction * 24f;
        Vector2 baseCenter = center + direction * 12f;
        Vector2 baseLeft = baseCenter + perpendicular * 8f;
        Vector2 baseRight = baseCenter - perpendicular * 8f;

        Color32[] pixels = new Color32[textureSize * textureSize];
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                int coveredSamples = 0;
                for (int sampleY = 0; sampleY < samplesPerAxis; sampleY++)
                {
                    for (int sampleX = 0; sampleX < samplesPerAxis; sampleX++)
                    {
                        Vector2 point = new Vector2(
                            x + (sampleX + 0.5f) / samplesPerAxis,
                            y + (sampleY + 0.5f) / samplesPerAxis);
                        Vector2 offset = point - center;
                        float radius = offset.magnitude;
                        float angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
                        bool inArc = radius >= 17f && radius <= 22f &&
                            !(angle >= 25f && angle <= 75f);
                        if (inArc || IsInsideTriangle(point, tip, baseLeft, baseRight))
                            coveredSamples++;
                    }
                }

                byte alpha = (byte)(coveredSamples * 255 / (samplesPerAxis * samplesPerAxis));
                pixels[y * textureSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false, true)
        {
            name = "Cardboard Restart Widget",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontUnloadUnusedAsset
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        Object.DontDestroyOnLoad(texture);
        return texture;
    }

    private static bool IsInsideTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c)
    {
        float denominator = (b.y - c.y) * (a.x - c.x) + (c.x - b.x) * (a.y - c.y);
        float first = ((b.y - c.y) * (point.x - c.x) + (c.x - b.x) * (point.y - c.y)) / denominator;
        float second = ((c.y - a.y) * (point.x - c.x) + (a.x - c.x) * (point.y - c.y)) / denominator;
        float third = 1f - first - second;
        return first >= 0f && second >= 0f && third >= 0f;
    }

#if UNITY_ANDROID
    [DllImport("GfxPluginCardboard", EntryPoint = "CardboardUnity_setWidgetCount")]
    private static extern void NativeSetWidgetCount(int count);

    [DllImport("GfxPluginCardboard", EntryPoint = "CardboardUnity_setWidgetParams")]
    private static extern void NativeSetWidgetParams(int index, System.IntPtr texture, int x, int y, int width, int height);
#elif UNITY_IOS
    [DllImport("__Internal", EntryPoint = "CardboardUnity_setWidgetCount")]
    private static extern void NativeSetWidgetCount(int count);

    [DllImport("__Internal", EntryPoint = "CardboardUnity_setWidgetParams")]
    private static extern void NativeSetWidgetParams(int index, System.IntPtr texture, int x, int y, int width, int height);
#endif

    private static void SetNativeWidgetCount(int count)
    {
#if UNITY_ANDROID
        NativeSetWidgetCount(count);
#elif UNITY_IOS
        NativeSetWidgetCount(count);
#endif
    }

    private static void SetNativeWidgetParams(
        int index,
        System.IntPtr texture,
        int x,
        int y,
        int width,
        int height)
    {
#if UNITY_ANDROID
        NativeSetWidgetParams(index, texture, x, y, width, height);
#elif UNITY_IOS
        NativeSetWidgetParams(index, texture, x, y, width, height);
#endif
    }
}
