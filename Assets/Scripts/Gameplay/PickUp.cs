using UnityEngine;

public class PickUp : Interactive
{
    public new void Interact()
    {
        if (!TryPlayInteractionSound())
            return;

        gameObject.SetActive(false);
    }
}
