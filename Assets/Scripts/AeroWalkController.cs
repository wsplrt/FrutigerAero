using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class AeroWalkController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 4.5f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float mouseSensitivity = 2.2f;
    [SerializeField] private float gravity = -18f;
    private CharacterController body;
    private Transform view;
    private float pitch;
    private float verticalVelocity;

    private void Awake()
    {
        body = GetComponent<CharacterController>();
        view = transform.Find("Player camera");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (Cursor.lockState != CursorLockMode.Locked) return;

        float dx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float dy = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up, dx, Space.World);
        pitch = Mathf.Clamp(pitch - dy, -82f, 82f);
        view.localRotation = Quaternion.Euler(pitch, 0, 0);

        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        Vector3 move = forward * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal");
        move = Vector3.ClampMagnitude(move, 1f) * (Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed);
        if (body.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        body.Move((move + Vector3.up * verticalVelocity) * Time.deltaTime);
    }
}
