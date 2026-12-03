using UnityEngine;

public class EscapeKeyInteractable : Interactable
{
    public override string GetPrompt()
    {
        return $"Press E to pick up {displayName}";
    }

    public override void Interact()
    {
        if (Inventory.Instance == null)
        {
            Debug.LogWarning("No Inventory is available for the player.");
            return;
        }

        if (!Inventory.Instance.Has(itemId))
        {
            Inventory.Instance.Add(itemId, displayName);
        }

        Destroy(gameObject);
    }
}
