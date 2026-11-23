using UnityEngine;
using UnityEngine.InputSystem;

public class VRButtonChecker : MonoBehaviour
{
    [Header("Assign Action in Inspector")]
    [Tooltip("Reference an Input Action from your XRI Default Input Actions asset")]
    public InputActionProperty primaryButtonAction;

    private void OnEnable()
    {
        // Always ensure the action is enabled when the object becomes active
        if (primaryButtonAction.action != null)
        {
            primaryButtonAction.action.Enable();
            primaryButtonAction.action.performed += OnButtonPressed;
            primaryButtonAction.action.canceled += OnButtonReleased;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        if (primaryButtonAction.action != null)
        {
            primaryButtonAction.action.performed -= OnButtonPressed;
            primaryButtonAction.action.canceled -= OnButtonReleased;
        }
    }

    // Option 1: Event-driven (Recommended for single presses)
    private void OnButtonPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Button was pressed!");
    }

    private void OnButtonReleased(InputAction.CallbackContext context)
    {
        Debug.Log("Button was released!");
    }

    // Option 2: Polling in Update (Best for continuous checks or frame-specific states)
    private void Update()
    {
        if (primaryButtonAction.action == null) return;

        // True only on the exact frame the button was pushed down
        if (primaryButtonAction.action.WasPressedThisFrame())
        {
            Debug.Log("Pressed this frame!");
        }

        // True every frame while the button is held down
        if (primaryButtonAction.action.IsPressed())
        {
            // Example: Continuous firing or charging
        }

        // True only on the exact frame the button was let go
        if (primaryButtonAction.action.WasReleasedThisFrame())
        {
            Debug.Log("Released this frame!");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForceAtPosition(transform.forward * 300f, collision.contacts[0].point, ForceMode.Impulse);
        }

        Destroy(gameObject);
    }
}
