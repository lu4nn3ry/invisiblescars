using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float rotationSpeed = 10f;
    public float jumpHeight = 2f;
    public float gravity = -15f;

    [Header("Camera Settings")]
    public Transform cameraTarget;
    public float cameraDistance = 5f;
    public float cameraHeight = 2f;
    public float cameraSensitivity = 2f;
    public float minYAngle = -30f;
    public float maxYAngle = 60f;

    [Header("Animation (Optional)")]
    public Animator animator;

    [Header("Controls")]
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode exitKey = KeyCode.Escape;
    public string menuSceneName = "MainMenu";

    // Private variables
    private CharacterController controller;
    private Camera mainCamera;
    private Vector3 velocity;
    private float cameraRotationX = 0f;
    private float cameraRotationY = 0f;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        // Setup camera
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject camObj = new GameObject("ThirdPersonCamera");
                mainCamera = camObj.AddComponent<Camera>();
                mainCamera.tag = "MainCamera";
            }
        }

        // Create camera target if doesn't exist
        if (cameraTarget == null)
        {
            GameObject targetObj = new GameObject("CameraTarget");
            targetObj.transform.SetParent(transform);
            targetObj.transform.localPosition = new Vector3(0, cameraHeight, 0);
            cameraTarget = targetObj.transform;
        }

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Initialize camera rotation
        Vector3 angles = transform.eulerAngles;
        cameraRotationY = angles.y;
        cameraRotationX = 10f; // Start slightly above
    }

    void Update()
    {
        // Exit to menu
        if (Input.GetKeyDown(exitKey))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(menuSceneName);
            return;
        }

        // Toggle cursor lock
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleCursorLock();
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleCamera();
            HandleMovement();
        }
    }

    void LateUpdate()
    {
        UpdateCameraPosition();
    }

    void HandleCamera()
    {
        // Camera rotation with mouse/arrows
        float mouseX = 0f;
        float mouseY = 0f;

        try
        {
            mouseX = Input.GetAxis("Mouse X");
            mouseY = Input.GetAxis("Mouse Y");
        }
        catch (System.ArgumentException)
        {
            // Fallback to arrow keys
            if (Input.GetKey(KeyCode.RightArrow)) mouseX = 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) mouseX = -1f;
            if (Input.GetKey(KeyCode.UpArrow)) mouseY = 1f;
            if (Input.GetKey(KeyCode.DownArrow)) mouseY = -1f;
        }

        cameraRotationY += mouseX * cameraSensitivity;
        cameraRotationX -= mouseY * cameraSensitivity;
        cameraRotationX = Mathf.Clamp(cameraRotationX, minYAngle, maxYAngle);
    }

    void HandleMovement()
    {
        // Ground check
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Get input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Calculate movement direction relative to camera
        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;
        
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;

        // Apply movement
        if (moveDirection.magnitude >= 0.1f)
        {
            // Rotate player towards movement direction
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Move
            float speed = Input.GetKey(sprintKey) ? sprintSpeed : moveSpeed;
            controller.Move(moveDirection * speed * Time.deltaTime);

            // Animation
            if (animator != null)
            {
                animator.SetBool("isWalking", true);
                animator.SetBool("isRunning", Input.GetKey(sprintKey));
            }
        }
        else
        {
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isRunning", false);
            }
        }

        // Jump
        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
            {
                animator.SetTrigger("jump");
            }
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateCameraPosition()
    {
        if (cameraTarget == null) return;

        // Calculate desired camera position
        Quaternion rotation = Quaternion.Euler(cameraRotationX, cameraRotationY, 0);
        Vector3 direction = rotation * Vector3.back;
        Vector3 desiredPosition = cameraTarget.position + direction * cameraDistance;

        // Smooth camera movement
        mainCamera.transform.position = desiredPosition;
        mainCamera.transform.LookAt(cameraTarget.position);
    }

    void ToggleCursorLock()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnGUI()
    {
        GUI.color = Color.white;
        GUIStyle style = new GUIStyle();
        style.fontSize = 16;
        style.normal.textColor = Color.white;
        style.padding = new RectOffset(10, 10, 10, 10);

        string controls = "CONTROLES (Estilo Genshin Impact):\n" +
                         "WASD - Mover\n" +
                         "Mouse - Rotacionar câmera\n" +
                         "Shift - Correr\n" +
                         "Space - Pular\n" +
                         "TAB - Liberar cursor\n" +
                         "ESC - Voltar ao menu";

        GUI.Label(new Rect(10, 10, 450, 200), controls, style);
    }
}
