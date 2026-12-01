using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider), typeof(Image))]
public sealed class StoryMenuChoice : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private RectTransform dwellLine;
    [SerializeField] private GameObject selectionMark;
    [SerializeField] private Color normal = new Color(0.18f, 0.19f, 0.30f);
    [SerializeField] private Color selected = new Color(0.12f, 0.34f, 0.35f);
    [SerializeField] private Color focused = new Color(0.34f, 0.29f, 0.43f);
    [SerializeField] private Color unavailable = new Color(0.39f, 0.39f, 0.43f);
    private bool chosen;
    private bool available;
    private Image background;

    private void Awake()
    {
        background = GetComponent<Image>();
        var rect = ((RectTransform)transform).rect;
        var hitArea = GetComponent<BoxCollider>();
        hitArea.size = new Vector3(rect.width, rect.height, hitArea.size.z);
        hitArea.center = rect.center;
    }

    public void Show(string caption, bool isSelected, bool isAvailable = true)
    {
        chosen = isSelected;
        available = isAvailable;
        label.text = caption;
        selectionMark.SetActive(chosen);
        GetComponent<BoxCollider>().enabled = available;
        ShowFocus(false, 0f);
    }

    public void ShowFocus(bool hasFocus, float progress)
    {
        background.color = !available ? unavailable : hasFocus ? focused : chosen ? selected : normal;
        dwellLine.localScale = new Vector3(Mathf.Clamp01(progress), 1f, 1f);
    }
}
