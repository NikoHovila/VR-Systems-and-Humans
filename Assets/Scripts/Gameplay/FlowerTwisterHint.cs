using UnityEngine;
using UnityEngine.UI;

// FlowerForest's first narration step enables this hint when picking begins.
public class FlowerTwisterHint : GazeInstructionCard
{
    [SerializeField] private SceneManager story;
    [SerializeField] private Sprite outline, leaf, notch, fill, sparkle;
    private bool aimingAtFlower;
    private RectTransform demo, leafPivot;
    private Image ruby, burst;
    private float cycleStart, pickedAt = -1f;

    private void Awake()
    {
        var rect = BuildCard("Twister instruction");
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
        FollowGaze();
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
}
