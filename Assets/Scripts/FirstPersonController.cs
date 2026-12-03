using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] float moveSpeed = 4f;
    [SerializeField] float mouseSensitivity = 2f;
    [SerializeField] float gravity = -20f;
    [SerializeField] float interactionDistance = 3f;
    [SerializeField] LayerMask interactionLayers = ~0;

    CharacterController controller;
    Interactable focusedInteractable;
    float pitch;
    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cam == null) cam = GetComponentInChildren<Camera>()?.transform;
        LockCursor(true);
    }

    void Update()
    {
        // Esc releases the cursor; a click locks it again (browsers require a click)
        if (Input.GetKeyDown(KeyCode.Escape)) LockCursor(false);
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // Look
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(0f, mx, 0f);
        pitch = Mathf.Clamp(pitch - my, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Move
        Vector3 move = transform.right * Input.GetAxis("Horizontal")
                     + transform.forward * Input.GetAxis("Vertical");
        verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + gravity * Time.deltaTime;
        move = move * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(move * Time.deltaTime);

        UpdateInteraction();
    }

    void UpdateInteraction()
    {
        focusedInteractable = null;
        if (cam == null) return;

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, interactionDistance,
                interactionLayers, QueryTriggerInteraction.Ignore))
        {
            focusedInteractable = hit.collider.GetComponentInParent<Interactable>();
        }

        if (focusedInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            focusedInteractable.Interact();
        }
    }

    void OnGUI()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        GUIStyle crosshairStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22
        };
        GUI.Label(new Rect(Screen.width / 2f - 12f, Screen.height / 2f - 14f, 24f, 28f), "+", crosshairStyle);

        if (focusedInteractable == null) return;

        GUIStyle promptStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 32,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            padding = new RectOffset(20, 20, 14, 14)
        };
        float promptWidth = Mathf.Min(680f, Screen.width - 32f);
        GUI.Label(new Rect((Screen.width - promptWidth) / 2f, Screen.height / 2f + 34f, promptWidth, 88f),
            focusedInteractable.GetPrompt(), promptStyle);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
