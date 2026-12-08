using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class GazeInstructionCard : MonoBehaviour
{
    [SerializeField] private Shader graphicOverlay;
    [SerializeField] private Shader textOverlay;
    protected TextMeshProUGUI label;
    protected Material graphicMaterial;
    private Material textMaterial;

    protected RectTransform BuildCard(string title)
    {
        var card = new GameObject(title, typeof(RectTransform), typeof(Canvas), typeof(Image));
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

        return rect;
    }

    protected static RectTransform Pivot(string title, Transform parent)
    {
        var rect = (RectTransform)new GameObject(title, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        return rect;
    }

    protected void FollowGaze()
    {
        Transform gaze = CameraInteract.GazeOrigin;
        if (gaze != null && transform.parent != gaze)
        {
            transform.SetParent(gaze, false);
            transform.localPosition = new Vector3(0f, -0.26f, 2f);
            transform.localRotation = Quaternion.identity;
        }
    }

    protected void OnDestroy()
    {
        if (graphicMaterial != null) Destroy(graphicMaterial);
        if (textMaterial != null) Destroy(textMaterial);
    }
}
