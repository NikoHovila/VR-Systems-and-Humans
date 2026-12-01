using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuButton : Interactive
{
    // Keep the first three values for scenes saved with the original menu.
    public enum ButtonAction { HideMenu, SetLanguageFI, SetLanguageEN, SetLanguage }
    public ButtonAction action;
    public GameObject menuCanvas;
    public CameraInteract cameraInteract;

    [Header("Kielikorostus")]
    [Tooltip("Code from a StoryBook language asset.")]
    public string thisLanguage;
    public Color selectedColor = Color.yellow;
    public Color normalColor = Color.white;

    private TextMeshProUGUI buttonText;

    void OnEnable()
    {
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        LanguageManager.OnLanguageChanged += UpdateHighlight;
        UpdateHighlight();
    }

    void OnDisable()
    {
        LanguageManager.OnLanguageChanged -= UpdateHighlight;
    }

    void UpdateHighlight()
    {
        if (buttonText == null || string.IsNullOrEmpty(thisLanguage)) return;

        if (LanguageManager.CurrentLanguage == thisLanguage)
        {
            buttonText.color = selectedColor;
            buttonText.fontStyle = FontStyles.Bold;
            transform.localScale = Vector3.one * 1.2f;
        }
        else
        {
            buttonText.color = normalColor;
            buttonText.fontStyle = FontStyles.Normal;
            transform.localScale = Vector3.one;
        }
    }

    public new void Interact()
    {
        switch (action)
        {
            case ButtonAction.HideMenu:
                menuCanvas.SetActive(false);
                if (cameraInteract != null)
                    cameraInteract.SetNormalLayer();
                break;
            case ButtonAction.SetLanguageFI:
            case ButtonAction.SetLanguageEN:
            case ButtonAction.SetLanguage:
                string code = string.IsNullOrEmpty(thisLanguage)
                    ? (action == ButtonAction.SetLanguageFI ? "FI" : "EN") : thisLanguage;
                LanguageManager.SetLanguage(code);
                break;
        }
    }
}
