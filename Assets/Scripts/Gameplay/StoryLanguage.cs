using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "StoryBookVR/Language")]
public sealed class StoryLanguage : ScriptableObject
{
    [SerializeField] private string code;
    [SerializeField] private string nativeName;
    [SerializeField] private Entry[] entries = Array.Empty<Entry>();

    [Serializable]
    private struct Entry
    {
        public string key;
        [TextArea] public string text;
    }

    public string Code => code;
    public string NativeName => nativeName;
    private Dictionary<string, string> translations;

    public string Lookup(string key)
    {
        if (string.IsNullOrEmpty(key))
            return null;

        if (translations == null)
        {
            translations = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var entry in entries)
            {
                if (!string.IsNullOrWhiteSpace(entry.key) && !string.IsNullOrWhiteSpace(entry.text))
                    translations[entry.key] = entry.text;
            }
        }
        return translations.TryGetValue(key, out string value) ? value : null;
    }

    private void OnValidate() => translations = null;
}
