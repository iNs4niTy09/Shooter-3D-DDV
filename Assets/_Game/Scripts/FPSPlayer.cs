using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FPSPlayer : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float walkSpeed = 4f;
    [SerializeField] float runSpeed = 6.5f;
    [SerializeField] float jumpHeight = 1.1f;
    [SerializeField] float gravity = -18f;

    [Header("Cámara")]
    [SerializeField] Transform cameraPivot;
    [SerializeField] float mouseSensitivity = 0.12f;
    [SerializeField] float maxPitch = 80f;

    CharacterController controller;
    float verticalSpeed;
    float pitch;

    public bool InputEnabled { get; set; } = true;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null) Debug.LogError("FPSPlayer: asigne CameraPivot.", this);
    }

    void Start() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }

    void Update()
    {
        if (!InputEnabled || Keyboard.current == null || Mouse.current == null || cameraPivot == null) return;

        Vector2 look = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(Vector3.up * look.x);
        pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector2 axes = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) axes.y += 1;
        if (Keyboard.current.sKey.isPressed) axes.y -= 1;
        if (Keyboard.current.dKey.isPressed) axes.x += 1;
        if (Keyboard.current.aKey.isPressed) axes.x -= 1;
        axes = Vector2.ClampMagnitude(axes, 1);

        float speed = Keyboard.current.leftShiftKey.isPressed ? runSpeed : walkSpeed;
        Vector3 horizontal = (transform.right * axes.x + transform.forward * axes.y) * speed;

        if (controller.isGrounded && verticalSpeed < 0) verticalSpeed = -2f;
        if (controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalSpeed += gravity * Time.deltaTime;
        controller.Move((horizontal + Vector3.up * verticalSpeed) * Time.deltaTime);
    }

    public void ReleaseCursor() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
}