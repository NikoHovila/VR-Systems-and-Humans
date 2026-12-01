using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using TMPro;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

public sealed class StoryStartMenu : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;
    [SerializeField] private GameObject gazeReticle;
    [SerializeField] private TMP_Text inputHint;
    [SerializeField] private StoryMenuChoice[] languageSlots;
    [SerializeField] private StoryMenuChoice moreLanguages;
    [SerializeField] private StoryMenuChoice enter;
    [SerializeField, Min(0.2f)] private float dwellSeconds = 1.2f;
    [SerializeField] private string destination = "CastleCourtyard";
    private int pageStart;
    private bool hasChoice;
    private bool loading;
    private StoryMenuChoice focus;
    private float focusTime;
    private bool activated;
    private bool gazeMode;

    private void Start()
    {
        var languages = LanguageManager.Languages;
        hasChoice = LanguageManager.HasSavedChoice;
        if (hasChoice)
        {
            for (int i = 0; i < languages.Count; i++)
            {
                if (languages[i].Code != LanguageManager.CurrentLanguage) continue;
                pageStart = i / languageSlots.Length * languageSlots.Length;
                break;
            }
        }
        Refresh();
    }

    private void Refresh()
    {
        var languages = LanguageManager.Languages;
        for (int i = 0; i < languageSlots.Length; i++)
        {
            int index = pageStart + i;
            var slot = languageSlots[i];
            slot.gameObject.SetActive(index < languages.Count);
            if (index >= languages.Count) continue;
            var pack = languages[index];
            slot.Show(pack.NativeName, hasChoice && pack.Code == LanguageManager.CurrentLanguage);
        }
        moreLanguages.gameObject.SetActive(languages.Count > languageSlots.Length);
        if (moreLanguages.gameObject.activeSelf)
            moreLanguages.Show(LanguageManager.Text("menu.more"), false);
        enter.Show(LanguageManager.Text("menu.enter"), false, hasChoice);
        UpdateHint();
    }

    private void UpdateHint()
    {
        gazeReticle.SetActive(gazeMode);
        inputHint.text = LanguageManager.Text(gazeMode ? "menu.gazeHint" : "menu.pointerHint");
    }

    private void Update()
    {
        if (loading) return;
        var pointer = Pointer.current;
        bool gaze = XRSettings.isDeviceActive || pointer == null;
        if (gazeMode != gaze)
        {
            gazeMode = gaze;
            UpdateHint();
        }
        Ray ray = gaze ? new Ray(viewCamera.transform.position, viewCamera.transform.forward)
            : viewCamera.ScreenPointToRay(pointer.position.ReadValue());
        StoryMenuChoice target = Physics.Raycast(ray, out RaycastHit hit)
            ? hit.collider.GetComponent<StoryMenuChoice>() : null;
        if (target != focus)
        {
            if (focus != null) focus.ShowFocus(false, 0f);
            focus = target;
            focusTime = 0f;
            activated = false;
        }
        if (focus == null) return;

        focusTime += Time.unscaledDeltaTime;
        float progress = gaze ? focusTime / Mathf.Max(0.2f, dwellSeconds) : 0f;
        focus.ShowFocus(true, activated ? 0f : progress);
        bool pressed = pointer != null && pointer.press.wasPressedThisFrame;
        if (pressed || (gaze && !activated && progress >= 1f))
        {
            activated = true;
            Activate(focus);
        }
    }

    private void Activate(StoryMenuChoice target)
    {
        if (target == enter)
        {
            if (!hasChoice) return;
            if (!Application.CanStreamedLevelBeLoaded(destination))
            {
                Debug.LogError($"Add '{destination}' to the enabled build scenes.", this);
                return;
            }
            loading = true;
            UnitySceneManager.LoadSceneAsync(destination);
            return;
        }

        if (target == moreLanguages)
        {
            pageStart += languageSlots.Length;
            if (pageStart >= LanguageManager.Languages.Count) pageStart = 0;
        }
        else
        {
            int slot = System.Array.IndexOf(languageSlots, target);
            if (slot < 0) return;
            hasChoice = true;
            LanguageManager.SetLanguage(LanguageManager.Languages[pageStart + slot].Code);
        }
        Refresh();
    }
}
