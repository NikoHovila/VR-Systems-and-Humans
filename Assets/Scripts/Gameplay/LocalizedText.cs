using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    [Tooltip("Key in the StoryBookLanguages assets.")]
    public string localizationKey;
    [Header("Fallback for older scenes")]
    [TextArea]
    public string textFI;
    [TextArea]
    public string textEN;

    void OnEnable()
    {
        LanguageManager.OnLanguageChanged += UpdateText;
        UpdateText();
    }

    void OnDisable()
    {
        LanguageManager.OnLanguageChanged -= UpdateText;
    }

    void UpdateText()
    {
        var label = GetComponent<TMP_Text>();
        if (label == null) return;
        string fallback = LanguageManager.CurrentLanguage == "FI" && !string.IsNullOrEmpty(textFI) ? textFI : textEN;
        label.text = LanguageManager.Text(localizationKey, fallback);
    }
}
