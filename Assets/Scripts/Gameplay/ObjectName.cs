using UnityEngine;

public class ObjectName : MonoBehaviour
{
    [SerializeField] private string displayName;

    [Tooltip("Optional translation key. Existing objects use their Display Name as the key.")]
    [SerializeField] private string localizationKey;

    public string DisplayName => LanguageManager.Text(
        string.IsNullOrWhiteSpace(localizationKey) ? displayName : localizationKey, displayName);
}
