using TMPro;
using UnityEngine;
using UnityEngine.UI;

// FlowerForest's first narration step enables this hint when picking begins.
public class FlowerTwisterHint : MonoBehaviour
{
    [SerializeField] private SceneManager story;
    [SerializeField] private Shader graphicOverlay;
    [SerializeField] private Shader textOverlay;
    [SerializeField] private Sprite outline, leaf, notch, fill, sparkle;
    private TextMeshProUGUI label;
    private bool aimingAtFlower;
    private RectTransform demo, leafPivot;
    private Image ruby, burst;
    private Material graphicMaterial, textMaterial;
    private float cycleStart, pickedAt = -1f;

    private void Awake()
    {
        var card = new GameObject("Twister instruction", typeof(RectTransform), typeof(Canvas), typeof(Image));
        var canvas = card.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 100;
        var rect = (RectTransform)card.transform;
        rect.SetParent(transform, false);
        rect.localPosition = Vector3.zero;
        rect.localRotation = Quaternion.identity;
        rect.sizeDelta = new Vector2(570, 148);
        rect.localScale = Vector3.one * 0.0012f;
        var background = card.GetComponent<Image>();
        background.color = new Color(0.08f, 0.055f, 0.025f, 0.92f);
        background.raycastTarget = false;
        graphicMaterial = new Material(graphicOverlay);
        background.material = graphicMaterial;

        label = new GameObject("Instruction text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        var textRect = label.rectTransform;
        textRect.SetParent(rect, false);
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(20, 6);
        textRect.offsetMax = new Vector2(-20, -6);
        label.fontSize = 36;
        label.enableAutoSizing = true;
        label.fontSizeMin = 29;
        label.fontSizeMax = 36;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        textMaterial = new Material(label.fontSharedMaterial);
        textMaterial.shader = textOverlay;
        textMaterial.renderQueue = graphicMaterial.renderQueue + 1;
        label.fontSharedMaterial = textMaterial;

        demo = Pivot("Twister demonstration", rect);
        demo.anchoredPosition = new Vector2(-190, 0);
        Icon("Apple", outline, demo);
        var tick = Icon("Target", notch, demo);
        tick.rectTransform.anchoredPosition = new Vector2(37, 37);
        tick.rectTransform.localRotation = Quaternion.Euler(0, 0, -45);
        tick.color = new Color(1f, 0.4f, 0.3f);
        leafPivot = Pivot("Leaf rotation", demo);
        Icon("Leaf", leaf, leafPivot).rectTransform.anchoredPosition = new Vector2(0, 45);
        ruby = Icon("Picked apple", fill, demo);
        burst = Icon("Sparkle", sparkle, demo);
    }

    private static RectTransform Pivot(string title, Transform parent)
    {
        var rect = (RectTransform)new GameObject(title, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        return rect;
    }

    private Image Icon(string title, Sprite sprite, Transform parent)
    {
        var rect = Pivot(title, parent);
        rect.sizeDelta = new Vector2(132, 132);
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.material = graphicMaterial;
        image.raycastTarget = false;
        return image;
    }

    private void OnEnable()
    {
        CameraInteract.Triggered += OnInteraction;
        LanguageManager.OnLanguageChanged += RefreshText;
        aimingAtFlower = false;
        pickedAt = -1f;
        RefreshText();
    }

    private void OnDisable()
    {
        CameraInteract.Triggered -= OnInteraction;
        LanguageManager.OnLanguageChanged -= RefreshText;
    }

    private bool IsFlower(Interactive item)
    {
        return item != null && story.itemList1.Contains(item.gameObject);
    }

    private void LateUpdate()
    {
        // Use the same tracked transform as flower selection and the apple reticle.
        // Bind after scene activation, when the gameplay rig is ready.
        Transform gaze = CameraInteract.GazeOrigin;
        if (gaze != null && transform.parent != gaze)
        {
            transform.SetParent(gaze, false);
            transform.localPosition = new Vector3(0f, -0.26f, 2f);
            transform.localRotation = Quaternion.identity;
        }
        bool aiming = pickedAt >= 0f || IsFlower(CameraInteract.selected);
        if (aiming != aimingAtFlower)
        {
            aimingAtFlower = aiming;
            cycleStart = Time.unscaledTime;
            RefreshText();
        }
        if (!aiming) return;

        float elapsed = Time.unscaledTime - pickedAt;
        if (pickedAt >= 0f && elapsed >= 0.55f)
        {
            gameObject.SetActive(false);
            return;
        }
        float phase = pickedAt >= 0f ? 1.15f + elapsed : (Time.unscaledTime - cycleStart) % 2.15f;
        float roll = Mathf.SmoothStep(0f, 45f, Mathf.InverseLerp(0.25f, 1.15f, phase));
        leafPivot.localRotation = Quaternion.Euler(0, 0, -roll);
        ruby.enabled = burst.enabled = phase >= 1.15f;
        float flash = Mathf.InverseLerp(1.15f, 1.7f, phase);
        burst.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.8f, 1.24f, flash);
        burst.color = new Color(1, 1, 1, 1f - flash);
    }

    private void RefreshText()
    {
        demo.gameObject.SetActive(aimingAtFlower);
        label.rectTransform.offsetMin = new Vector2(aimingAtFlower ? 150 : 20, 6);
        label.text = LanguageManager.Text(aimingAtFlower ? "flowers.tilt" : "flowers.aim");
    }

    private void OnInteraction(Interactive item)
    {
        if (pickedAt < 0f && IsFlower(item))
            pickedAt = Time.unscaledTime;
    }

    private void OnDestroy()
    {
        if (graphicMaterial != null) Destroy(graphicMaterial);
        if (textMaterial != null) Destroy(textMaterial);
    }
}
