using UnityEngine;

public class CourtyardButtonHint : GazeInstructionCard
{
    [SerializeField] private Interactive character;
    private CardboardPressIcon icon;
    private bool teleported;
    private string prompt;

    private void Awake()
    {
        var card = BuildCard("Cardboard instruction");
        var rect = Pivot("Headset button demonstration", card);
        rect.anchoredPosition = new Vector2(-210, 0);
        rect.sizeDelta = new Vector2(130, 130);
        icon = rect.gameObject.AddComponent<CardboardPressIcon>();
        icon.material = graphicMaterial;
        icon.raycastTarget = false;
    }

    private void OnEnable()
    {
        CameraInteract.Triggered += OnInteraction;
        LanguageManager.OnLanguageChanged += RefreshText;
        UpdatePrompt();
    }

    private void OnDisable()
    {
        CameraInteract.Triggered -= OnInteraction;
        LanguageManager.OnLanguageChanged -= RefreshText;
    }

    private void LateUpdate()
    {
        FollowGaze();
        UpdatePrompt();
    }

    private void UpdatePrompt()
    {
        var target = CameraInteract.selected;
        bool ready = target && target.IsInteractable &&
                     CameraInteract.GetSelectedInteractionMode() == InteractMode.Press;
        string next;
        if (ready && target == character) next = "courtyard.talk";
        else if (!teleported && ready && target is TeleportSurface) next = "courtyard.teleport";
        else next = teleported ? "courtyard.aimCharacter" : "courtyard.aimGround";
        if (next == prompt) return;

        prompt = next;
        bool showPress = next == "courtyard.talk" || next == "courtyard.teleport";
        icon.gameObject.SetActive(showPress);
        label.rectTransform.offsetMin = new Vector2(showPress ? 150 : 20, 6);
        RefreshText();
    }

    private void RefreshText() => label.text = LanguageManager.Text(prompt);

    private void OnInteraction(Interactive target)
    {
        if (target == character) gameObject.SetActive(false);
        else if (target is TeleportSurface) teleported = true;
    }
}
