using UnityEngine;

namespace StandYou.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class StandYouPlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 5f;
        [SerializeField, Min(0f)] private float sprintSpeed = 7.5f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.15f;
        [SerializeField] private float gravity = -22f;

        [Header("Look")]
        [SerializeField, Min(0.1f)] private float mouseSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 85f;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private float pitch;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null)
                cameraPivot = Camera.main.transform;
        }

        private void Start()
        {
            SetCursorLocked(true);
        }

        private void Update()
        {
            HandleCursor();
            if (cameraPivot == null) return;

            if (Cursor.lockState == CursorLockMode.Locked)
                HandleLook();

            HandleMovement();
        }

        private void HandleCursor()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                SetCursorLocked(false);

            if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
                SetCursorLocked(true);
        }

        private void HandleLook()
        {
            float yaw = Input.GetAxis("Mouse X") * mouseSensitivity;
            float lookY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            pitch = Mathf.Clamp(pitch - lookY, -maxLookAngle, maxLookAngle);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.Rotate(Vector3.up * yaw);
        }

        private void HandleMovement()
        {
            bool grounded = controller.isGrounded;
            if (grounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
            float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            Vector3 horizontal = transform.TransformDirection(input) * speed;

            if (grounded && Input.GetButtonDown("Jump"))
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            verticalVelocity.y += gravity * Time.deltaTime;
            Vector3 velocity = horizontal + verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
