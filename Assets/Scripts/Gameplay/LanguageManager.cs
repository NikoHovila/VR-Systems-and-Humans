using System;
using System.Collections.Generic;
using UnityEngine;

public static class LanguageManager
{
    private const string Preference = "language";
    private static readonly List<StoryLanguage> languages = new List<StoryLanguage>();
    private static StoryLanguage active;
    private static StoryLanguage english;
    public static IReadOnlyList<StoryLanguage> Languages => languages;
    public static string CurrentLanguage => active != null ? active.Code : "EN";
    public static bool HasSavedChoice { get; private set; }
    public static event Action OnLanguageChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        OnLanguageChanged = null;
        languages.Clear();
        var packs = Resources.LoadAll<StoryLanguage>("StoryBookLanguages");
        Array.Sort(packs, (a, b) => string.CompareOrdinal(a.Code, b.Code));
        foreach (var pack in packs)
        {
            if (string.IsNullOrWhiteSpace(pack.Code) || string.IsNullOrWhiteSpace(pack.NativeName) ||
                Find(pack.Code) != null)
            {
                Debug.LogWarning($"Language asset '{pack.name}' needs a unique code and a native name.", pack);
                continue;
            }
            languages.Add(pack);
        }
        english = Find("EN");
        active = Find(PlayerPrefs.GetString(Preference, ""));
        HasSavedChoice = active != null;
        active ??= english;
        if (active == null && languages.Count > 0)
            active = languages[0];
    }

    private static StoryLanguage Find(string code) =>
        languages.Find(pack => string.Equals(pack.Code, code, StringComparison.OrdinalIgnoreCase));

    public static void SetLanguage(string code)
    {
        var next = Find(code);
        if (next == null)
            return;

        active = next;
        HasSavedChoice = true;
        PlayerPrefs.SetString(Preference, next.Code);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    public static string Text(string key, string fallback = null) =>
        active?.Lookup(key) ?? english?.Lookup(key) ?? fallback ?? key;
}
