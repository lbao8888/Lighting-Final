using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement3D : MonoBehaviour
{
    [SerializeField, Min(0f)] private float walkSpeed = 4f;
    [SerializeField, Min(0f)] private float sprintSpeed = 7f;
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.1f;

    private CharacterController controller;
    private Transform view;
    private float pitch;
    private InputActionAsset runtimeActions;
    private InputAction moveAction;
    private InputAction sprintAction;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Camera playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            view = playerCamera.transform;
            pitch = Mathf.DeltaAngle(0f, view.localEulerAngles.x);
        }
        if (inputActions != null)
        {
            runtimeActions = Instantiate(inputActions);
            moveAction = runtimeActions.FindAction("Player/Move", true);
            sprintAction = runtimeActions.FindAction("Player/Sprint", true);
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        sprintAction?.Enable();
        SetCursorLocked(true);
    }

    private void Update()
    {
        UpdateLook();
        Vector2 input = moveAction != null ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f) : Vector2.zero;
        float speed = sprintAction != null && sprintAction.IsPressed() ? sprintSpeed : walkSpeed;
        Vector3 velocity = transform.TransformDirection(new Vector3(input.x, 0f, input.y)) * speed;

        if (controller.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -2f;
        }

        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        velocity.y = verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }

    private void UpdateLook()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetCursorLocked(false);

        Mouse mouse = Mouse.current;
        if (mouse == null || view == null)
            return;

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
                SetCursorLocked(true);
            return;
        }

        Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -89f, 89f);
        view.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        sprintAction?.Disable();
        SetCursorLocked(false);
        verticalSpeed = 0f;
    }

    private void OnDestroy()
    {
        if (runtimeActions != null)
            Destroy(runtimeActions);
    }
}
