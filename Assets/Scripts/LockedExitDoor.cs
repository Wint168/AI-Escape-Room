using System.Collections;
using UnityEngine;

public class LockedExitDoor : Interactable
{
    [SerializeField] float openAngle = 95f;
    [SerializeField] float openDuration = 1f;

    bool opening;
    bool isOpen;
    Quaternion closedRotation;

    void Awake()
    {
        closedRotation = transform.localRotation;
    }

    public override string GetPrompt()
    {
        if (isOpen) return "Exit is open - walk through";
        if (Inventory.Instance != null && Inventory.Instance.Has(itemId))
        {
            return "Press E to unlock the exit";
        }

        return "Locked - find the brass key";
    }

    public override void Interact()
    {
        if (isOpen || opening) return;

        if (Inventory.Instance == null || !Inventory.Instance.Has(itemId))
        {
            Debug.Log("The exit is locked. Find the brass key.");
            return;
        }

        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        opening = true;
        Quaternion openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / openDuration);
            progress = progress * progress * (3f - 2f * progress);
            transform.localRotation = Quaternion.Slerp(closedRotation, openRotation, progress);
            yield return null;
        }

        transform.localRotation = openRotation;
        isOpen = true;
        opening = false;
    }
}
