using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string itemId;
    public string displayName = "Object";

    public virtual string GetPrompt()
    {
        return $"Press E to inspect {displayName}";
    }

    public virtual void Interact()
    {
        Debug.Log($"Inspected {displayName} ({itemId})");
    }
}
