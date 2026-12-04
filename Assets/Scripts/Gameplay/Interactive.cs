using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactive : MonoBehaviour
{
    public InteractMode interactModeOverride = InteractMode.None;
    public float twistMultiplierOverride = 0f;
    public float dwellTimerOverride = 0f;

    [Header("Optional interaction sound")]
    [Tooltip("While this sound plays, other interactables with an assigned interaction sound are disabled.")]
    [SerializeField] private AudioClip interactionSound;
    [SerializeField, Range(0f, 1f)] private float interactionSoundVolume = 1f;
    [Tooltip("Deactivate this object after it is interacted with.")]
    [SerializeField] private bool deactivateAfterInteraction;

    private static double interactionSoundBlockedUntil;
    private bool canInteract = true;

    public bool IsInteractable => canInteract && isActiveAndEnabled &&
        (interactionSound == null || AudioSettings.dspTime >= interactionSoundBlockedUntil);
    public event System.Action<Interactive> Interacted;

    public void SetInteractable(bool interactable)
    {
        canInteract = interactable;

        if (!interactable && CameraInteract.selected == this)
            CameraInteract.selected = null;
    }

    public void NotifyInteracted()
    {
        if (IsInteractable)
            Interacted?.Invoke(this);
    }

    public void Interact()
    {
        if (!TryPlayInteractionSound())
            return;

        Debug.Log("Interacted with " + transform.name);

        if (deactivateAfterInteraction)
            gameObject.SetActive(false);
    }

    protected bool TryPlayInteractionSound()
    {
        if (!IsInteractable)
            return false;

        if (interactionSound != null)
        {
            AudioSource.PlayClipAtPoint(interactionSound, transform.position, interactionSoundVolume);
            interactionSoundBlockedUntil = AudioSettings.dspTime + interactionSound.length;
        }

        return true;
    }
}
