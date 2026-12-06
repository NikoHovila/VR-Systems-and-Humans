using UnityEngine;

/// <summary>
/// Stylised "apple" crosshair. It only READS state from CameraInteract (and the project's
/// SceneManager for the quest marker) and draws sprites; the interaction logic is untouched.
///
/// States (from the design sheet):
///   1 Normal    - golden seed and ring. If a quest marker is active, the leaf orbits the
///                 seed and points towards it (wayfinder).
///   2 Hover     - gaze is on an Interactive: apple outline appears, leaf sits upright on top.
///   3 Tilting   - Twist mode: the leaf swings with head roll towards the notch.
///   4 Triggered - interaction fired: ruby apple fill + sparkle bounce (no sound).
///
/// Dwell and Hold also fill the apple progressively from their interaction timers.
///
/// Put this component on the CameraInteract prefab's root object.
/// </summary>
[DefaultExecutionOrder(100)] // run after CameraInteract.Update so we see this frame's state
public class AppleCrosshair : MonoBehaviour
{
    [Header("Sprites (transparent PNG, same pixel scale, each centred)")]
    [SerializeField] private Sprite seedSprite;
    [SerializeField] private Sprite seedRingSprite;
    [SerializeField] private Sprite appleOutlineSprite;
    [SerializeField] private Sprite appleFillSprite;
    [SerializeField] private Sprite leafSprite;
    [SerializeField] private Sprite notchSprite;
    [SerializeField] private Sprite sparkleSprite;

    [Header("Shader asset: CrosshairSpriteOnTop (keeps it in the build)")]
    [SerializeField] private Shader spriteShader;

    [Header("Size and distance")]
    [SerializeField] private float distance = 2f;
    [Tooltip("How wide the apple looks, in degrees of view.")]
    [SerializeField, Min(0.1f)] private float appleSizeDegrees = 5.5f;

    [Header("Leaf and notches (distances are multiples of the apple radius)")]
    [SerializeField] private float leafHoverRadius = 1f;
    [SerializeField] private float leafOrbitRadius = 1.7f;
    [SerializeField] private float notchRadius = 1.25f;
    [Tooltip("Angle of the twist notches. The leaf reaches a notch exactly when the twist triggers.")]
    [SerializeField] private float notchAngle = 45f;
    [Tooltip("Hide the wayfinder leaf when you are already looking within this many degrees of the quest marker.")]
    [SerializeField] private float wayfinderDeadZoneDegrees = 6f;
    [Tooltip("Tick this if the leaf tilts the opposite way from your head roll.")]
    [SerializeField] private bool invertTwistDirection;

    [Header("Colours")]
    [SerializeField] private Color seedColor = new Color(1f, 0.78f, 0.15f, 1f);
    [SerializeField] private Color twistReadyColor = new Color(0.2f, 0.85f, 0.3f, 1f);
    [SerializeField] private Color twistWaitColor = new Color(0.9f, 0.2f, 0.2f, 1f);
    [SerializeField] private Color notchColor = new Color(0.9f, 0.2f, 0.2f, 1f);

    [Header("Trigger animation")]
    [SerializeField, Min(0.1f)] private float triggerDuration = 0.7f;

    [Header("Old crosshair")]
    [Tooltip("Hide the old mesh crosshair. Untick to compare old and new.")]
    [SerializeField] private bool hideLegacyCrosshair = true;
    private MeshRenderer[] legacyRenderers;
    private bool[] legacyRendererWasEnabled;
    private MeshRenderer cardboardReticleRenderer;
    private bool cardboardReticleWasEnabled;
    private TriggerInteract triggerInteract;

    // Visuals
    private Material material;
    private Transform visuals;
    private SpriteRenderer seedRenderer;
    private SpriteRenderer seedRingRenderer;
    private SpriteRenderer appleOutlineRenderer;
    private SpriteRenderer appleFillRenderer;
    private SpriteRenderer leafRenderer;
    private SpriteRenderer notchLeftRenderer;
    private SpriteRenderer notchRightRenderer;
    private SpriteRenderer sparkleRenderer;
    private Transform leafPivot;
    private Transform leafOffset;
    private Transform notchLeftPivot;
    private Transform notchRightPivot;
    private float appleRadius = 1f;

    // Animated values
    private float appleShown;
    private float leafAlpha;
    private float leafAngle;
    private float leafRadius;
    private float notchAlpha;
    private Color currentSeedColor;
    private float triggerTime = -1f;
    private bool visible = true;

    // Quest marker lookup
    private SceneManager sceneManagerRef;
    private float sceneManagerSearchTimer;

    private void Awake()
    {
        if (appleOutlineSprite == null || spriteShader == null)
        {
            Debug.LogError("AppleCrosshair: assign at least the Apple Outline sprite and the Sprite Shader.", this);
            enabled = false;
            return;
        }

        material = new Material(spriteShader);
        currentSeedColor = seedColor;
        BuildVisuals();
    }

    private void Start()
    {
        triggerInteract = GetComponent<TriggerInteract>();
        // Meshes are visuals only. Keep the objects active for both interaction scripts.
        legacyRenderers = GetComponentsInChildren<MeshRenderer>(true);
        legacyRendererWasEnabled = new bool[legacyRenderers.Length];
        for (int i = 0; i < legacyRenderers.Length; i++)
        {
            legacyRendererWasEnabled[i] = legacyRenderers[i].enabled;
            if (hideLegacyCrosshair)
                legacyRenderers[i].enabled = false;
        }

        // Cardboard's pointer is a sibling of CameraInteract. Keep its script active for
        // gaze events and trigger input, but hide its mesh, which sorts above the apple.
        Transform cardboardPointer = transform.parent != null
            ? transform.parent.Find("CardboardReticlePointer") : null;
        if (cardboardPointer != null)
        {
            cardboardReticleRenderer = cardboardPointer.GetComponent<MeshRenderer>();
            if (cardboardReticleRenderer != null)
            {
                cardboardReticleWasEnabled = cardboardReticleRenderer.enabled;
                if (hideLegacyCrosshair)
                    cardboardReticleRenderer.enabled = false;
            }
        }
    }

    private void OnEnable()
    {
        CameraInteract.Triggered += OnTriggered;
        if (visuals != null)
            visuals.gameObject.SetActive(visible);
        if (hideLegacyCrosshair && legacyRenderers != null)
            foreach (MeshRenderer legacyRenderer in legacyRenderers)
                if (legacyRenderer != null)
                    legacyRenderer.enabled = false;
        if (hideLegacyCrosshair && cardboardReticleRenderer != null)
            cardboardReticleRenderer.enabled = false;
    }

    private void OnDisable()
    {
        CameraInteract.Triggered -= OnTriggered;
        if (visuals != null)
            visuals.gameObject.SetActive(false);
        if (legacyRenderers != null)
            for (int i = 0; i < legacyRenderers.Length; i++)
                if (legacyRenderers[i] != null)
                    legacyRenderers[i].enabled = legacyRendererWasEnabled[i];
        if (cardboardReticleRenderer != null)
            cardboardReticleRenderer.enabled = cardboardReticleWasEnabled;
    }

    private void OnDestroy()
    {
        if (material != null)
            Destroy(material);
    }

    private void OnTriggered(Interactive item)
    {
        triggerTime = 0f;
    }

    public void SetVisible(bool value)
    {
        visible = value;
        if (visuals != null)
            visuals.gameObject.SetActive(value && isActiveAndEnabled);
    }

    // ------------------------------------------------------------------ build

    private void BuildVisuals()
    {
        float worldWidth = 2f * distance * Mathf.Tan(appleSizeDegrees * 0.5f * Mathf.Deg2Rad);
        float unit = worldWidth / appleOutlineSprite.bounds.size.x;
        // The supplied sprite canvas has transparent padding around the apple.
        appleRadius = appleOutlineSprite.bounds.extents.y * 0.65f;

        visuals = new GameObject("AppleCrosshairVisuals").transform;
        visuals.SetParent(transform, false);
        visuals.localPosition = new Vector3(0f, 0f, distance);
        visuals.localScale = Vector3.one * unit;

        seedRingRenderer = MakeSprite("SeedRing", seedRingSprite, visuals, 0);
        seedRenderer = MakeSprite("Seed", seedSprite, visuals, 0);
        appleOutlineRenderer = MakeSprite("AppleOutline", appleOutlineSprite, visuals, 1);
        appleFillRenderer = MakeSprite("AppleFill", appleFillSprite, visuals, 2);

        notchLeftPivot = MakePivot("NotchLeftPivot");
        notchRightPivot = MakePivot("NotchRightPivot");
        notchLeftRenderer = MakeSprite("NotchLeft", notchSprite, notchLeftPivot, 3);
        notchRightRenderer = MakeSprite("NotchRight", notchSprite, notchRightPivot, 3);
        notchLeftPivot.localRotation = Quaternion.Euler(0f, 0f, notchAngle);   // counter-clockwise = left
        notchRightPivot.localRotation = Quaternion.Euler(0f, 0f, -notchAngle); // clockwise = right
        if (notchLeftRenderer != null)
            notchLeftRenderer.transform.localPosition = new Vector3(0f, notchRadius * appleRadius, 0f);
        if (notchRightRenderer != null)
            notchRightRenderer.transform.localPosition = new Vector3(0f, notchRadius * appleRadius, 0f);

        leafPivot = MakePivot("LeafPivot");
        leafRenderer = MakeSprite("Leaf", leafSprite, leafPivot, 4);
        leafOffset = leafRenderer != null ? leafRenderer.transform : null;
        leafRadius = leafHoverRadius;

        sparkleRenderer = MakeSprite("Sparkle", sparkleSprite, visuals, 5);
    }

    private Transform MakePivot(string pivotName)
    {
        Transform pivot = new GameObject(pivotName).transform;
        pivot.SetParent(visuals, false);
        return pivot;
    }

    private SpriteRenderer MakeSprite(string spriteName, Sprite sprite, Transform parent, int order)
    {
        if (sprite == null)
            return null;

        GameObject go = new GameObject(spriteName);
        go.transform.SetParent(parent, false);

        SpriteRenderer spriteRenderer = go.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sharedMaterial = material;
        spriteRenderer.sortingOrder = order;
        spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
        return spriteRenderer;
    }

    // ----------------------------------------------------------------- update

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        Interactive selected = CameraInteract.selected;
        bool hovering = selected != null;
        InteractMode mode = CameraInteract.GetSelectedInteractionMode();
        bool twisting = hovering && mode == InteractMode.Twist;

        // Trigger animation clock
        if (triggerTime >= 0f)
        {
            triggerTime += dt;
            if (triggerTime > triggerDuration)
                triggerTime = -1f;
        }
        bool triggerPlaying = triggerTime >= 0f;
        float trigger01 = triggerPlaying ? triggerTime / triggerDuration : 0f;

        // Apple shows while hovering, and until the trigger animation has finished
        appleShown = Damp(appleShown, (hovering || triggerPlaying) ? 1f : 0f, 14f, dt);

        // Fill: Dwell/Hold progress, or the trigger flash (ruby apple, then fades out)
        float progress = hovering && mode == InteractMode.Dwell ? CameraInteract.DwellProgress :
            hovering && mode == InteractMode.Hold && triggerInteract != null ? triggerInteract.ObjectHoldProgress : 0f;
        float triggerFill = 0f;
        if (triggerPlaying)
            triggerFill = trigger01 < 0.7f ? 1f : 1f - (trigger01 - 0.7f) / 0.3f;
        float fill = Mathf.Max(progress, triggerFill);

        // Little bounce of the whole apple at the start of the trigger
        float punch = 1f;
        if (triggerPlaying && trigger01 < 0.4f)
            punch = 1f + 0.18f * Mathf.Sin(trigger01 / 0.4f * Mathf.PI);

        // Seed: always there, smaller when the apple is shown. Green/red while twisting.
        Color targetSeedColor = twisting ? (CameraInteract.TwistReady ? twistReadyColor : twistWaitColor) : seedColor;
        currentSeedColor = Color.Lerp(currentSeedColor, targetSeedColor, 1f - Mathf.Exp(-12f * dt));
        Show(seedRenderer, currentSeedColor, 1f - 0.15f * appleShown);
        SetScale(seedRenderer, Mathf.Lerp(1f, 0.6f, appleShown));

        Show(seedRingRenderer, Color.white, 1f - appleShown);

        Show(appleOutlineRenderer, Color.white, appleShown);
        SetScale(appleOutlineRenderer, Mathf.Lerp(0.7f, 1f, appleShown) * punch);

        Show(appleFillRenderer, Color.white, fill);
        SetScale(appleFillRenderer, Mathf.Lerp(0.55f, 1f, fill) * punch);

        UpdateLeaf(hovering, twisting, dt);

        notchAlpha = Damp(notchAlpha, twisting ? 1f : 0f, 14f, dt);
        Show(notchLeftRenderer, notchColor, notchAlpha);
        Show(notchRightRenderer, notchColor, notchAlpha);

        UpdateSparkle(triggerPlaying, trigger01);
    }

    private void UpdateLeaf(bool hovering, bool twisting, float dt)
    {
        float targetAlpha;
        float targetRadius;
        float targetAngle; // clockwise from "up"; positive = to the right

        if (hovering)
        {
            targetAlpha = 1f;
            targetRadius = leafHoverRadius;
            targetAngle = 0f;

            if (twisting)
            {
                float twist = CameraInteract.TwistProgress * (invertTwistDirection ? -1f : 1f);
                targetAngle = twist * notchAngle;
            }
        }
        else if (TryGetQuestAngle(dt, out float questAngle))
        {
            targetAlpha = 1f;
            targetRadius = leafOrbitRadius;
            targetAngle = questAngle;
        }
        else
        {
            targetAlpha = 0f;
            targetRadius = leafOrbitRadius;
            targetAngle = leafAngle;
        }

        // Snap the angle when the leaf is invisible so it does not swing in from the old direction
        if (leafAlpha < 0.05f)
            leafAngle = targetAngle;

        float speed = twisting ? 25f : 12f;
        leafAlpha = Damp(leafAlpha, targetAlpha, 14f, dt);
        leafRadius = Damp(leafRadius, targetRadius, 12f, dt);
        leafAngle = Mathf.LerpAngle(leafAngle, targetAngle, 1f - Mathf.Exp(-speed * dt));

        if (leafPivot != null)
            leafPivot.localRotation = Quaternion.Euler(0f, 0f, -leafAngle);
        if (leafOffset != null)
            leafOffset.localPosition = new Vector3(0f, leafRadius * appleRadius, 0f);

        Show(leafRenderer, Color.white, leafAlpha);
    }

    private void UpdateSparkle(bool triggerPlaying, float trigger01)
    {
        if (sparkleRenderer == null)
            return;

        if (!triggerPlaying)
        {
            Show(sparkleRenderer, Color.white, 0f);
            return;
        }

        float scale = Mathf.Lerp(0.5f, 1.2f, EaseOutBack(Mathf.Clamp01(trigger01 / 0.45f)));
        float alpha = trigger01 < 0.5f ? 1f : 1f - (trigger01 - 0.5f) / 0.5f;

        sparkleRenderer.transform.localScale = Vector3.one * scale;
        sparkleRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, 20f * trigger01);
        Show(sparkleRenderer, Color.white, alpha);
    }

    // ---------------------------------------------------------------- helpers

    /// <summary>Clockwise angle (degrees, 0 = up) from the crosshair towards the active quest marker.</summary>
    private bool TryGetQuestAngle(float dt, out float angle)
    {
        angle = 0f;

        if (sceneManagerRef == null)
        {
            sceneManagerSearchTimer -= dt;
            if (sceneManagerSearchTimer <= 0f)
            {
                sceneManagerRef = FindFirstObjectByType<SceneManager>();
                sceneManagerSearchTimer = 1f;
            }
        }

        GameObject marker = sceneManagerRef != null ? sceneManagerRef.ActiveQuestMarker : null;
        if (marker == null || !marker.activeInHierarchy)
            return false;

        // Direction to the marker as seen from the camera (this object is parented to the camera)
        Vector3 local = transform.InverseTransformPoint(marker.transform.position);
        if (local.z > 0f && Vector3.Angle(Vector3.forward, local) < wayfinderDeadZoneDegrees)
            return false; // already looking at it

        angle = Mathf.Atan2(local.x, local.y) * Mathf.Rad2Deg;
        return true;
    }

    private static void Show(SpriteRenderer spriteRenderer, Color tint, float alpha)
    {
        if (spriteRenderer == null)
            return;

        tint.a = Mathf.Clamp01(alpha);
        spriteRenderer.color = tint;
    }

    private static void SetScale(SpriteRenderer spriteRenderer, float scale)
    {
        if (spriteRenderer != null)
            spriteRenderer.transform.localScale = Vector3.one * scale;
    }

    private static float Damp(float current, float target, float speed, float dt)
    {
        return Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * dt));
    }

    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}
