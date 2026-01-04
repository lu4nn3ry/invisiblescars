using UnityEngine;

public class MiaController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpForce = 8f;
    public float gravity = -20f;
    public float rotationSpeed = 8f;
    
    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainRun = 10f;
    public float staminaDrainClimb = 15f;
    public float staminaDrainAttack = 25f;
    public float staminaRegenRate = 20f;
    
    [Header("Climbing")]
    public float climbSpeed = 2f;
    public LayerMask climbableLayer;
    public float climbCheckDistance = 0.5f;
    
    [Header("Camera")]
    public Transform cameraTarget;
    public float cameraDistance = 5f;
    public float cameraHeight = 2f;
    public float cameraSensitivity = 2f;
    public float cameraDamping = 5f;
    public float minYAngle = -30f;
    public float maxYAngle = 60f;
    
    // State Machine
    private enum PlayerState { Idle, Walking, Running, Jumping, Falling, Climbing }
    private PlayerState currentState = PlayerState.Idle;
    
    // Components
    private CharacterController controller;
    private Camera mainCamera;
    private Animator animator;
    
    // Private vars
    private Vector3 velocity;
    private float currentStamina;
    private bool isGrounded;
    private bool isClimbing;
    private Vector3 climbNormal;
    private float cameraRotationX = 0f;
    private float cameraRotationY = 0f;
    private Vector3 desiredCameraPosition;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mainCamera = Camera.main;
        
        currentStamina = maxStamina;
        
        // Setup camera
        if (cameraTarget == null)
        {
            GameObject target = new GameObject("CameraTarget");
            target.transform.SetParent(transform);
            target.transform.localPosition = new Vector3(0, cameraHeight, 0);
            cameraTarget = target.transform;
        }
        
        if (mainCamera != null)
        {
            Vector3 angles = mainCamera.transform.eulerAngles;
            cameraRotationY = angles.y;
            cameraRotationX = angles.x;
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void Update()
    {
        // Toggle cursor
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleCursor();
        }
        
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleCamera();
            
            if (!isClimbing)
            {
                HandleGroundMovement();
            }
            else
            {
                HandleClimbing();
            }
            
            HandleStamina();
            UpdateAnimations();
        }
    }
    
    void LateUpdate()
    {
        UpdateCameraPosition();
    }
    
    void HandleCamera()
    {
        float mouseX = 0f;
        float mouseY = 0f;
        
        try
        {
            mouseX = Input.GetAxis("Mouse X");
            mouseY = Input.GetAxis("Mouse Y");
        }
        catch
        {
            if (Input.GetKey(KeyCode.RightArrow)) mouseX = 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) mouseX = -1f;
            if (Input.GetKey(KeyCode.UpArrow)) mouseY = 1f;
            if (Input.GetKey(KeyCode.DownArrow)) mouseY = -1f;
        }
        
        cameraRotationY += mouseX * cameraSensitivity;
        cameraRotationX -= mouseY * cameraSensitivity;
        cameraRotationX = Mathf.Clamp(cameraRotationX, minYAngle, maxYAngle);
    }
    
    void HandleGroundMovement()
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
        
        // Check for climbing
        if (Input.GetKeyDown(KeyCode.E) && CheckClimbable())
        {
            StartClimbing();
            return;
        }
        
        // Calculate movement direction relative to camera
        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;
        
        // Determine speed
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && currentStamina > 0;
        float speed = isRunning ? runSpeed : walkSpeed;
        
        // Apply movement
        if (moveDirection.magnitude >= 0.1f)
        {
            // Rotate player towards movement direction
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            
            // Move
            controller.Move(moveDirection * speed * Time.deltaTime);
            
            // Update state
            currentState = isRunning ? PlayerState.Running : PlayerState.Walking;
            
            // Drain stamina if running
            if (isRunning)
            {
                currentStamina -= staminaDrainRun * Time.deltaTime;
            }
        }
        else
        {
            currentState = PlayerState.Idle;
        }
        
        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && currentStamina > 10f)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            currentState = PlayerState.Jumping;
            currentStamina -= 10f;
        }
        
        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        
        // Update state based on vertical velocity
        if (!isGrounded)
        {
            currentState = velocity.y > 0 ? PlayerState.Jumping : PlayerState.Falling;
        }
    }
    
    bool CheckClimbable()
    {
        RaycastHit hit;
        Vector3 forward = transform.forward;
        
        if (Physics.Raycast(transform.position + Vector3.up, forward, out hit, climbCheckDistance, climbableLayer))
        {
            climbNormal = hit.normal;
            return true;
        }
        
        return false;
    }
    
    void StartClimbing()
    {
        isClimbing = true;
        currentState = PlayerState.Climbing;
        velocity = Vector3.zero;
    }
    
    void HandleClimbing()
    {
        if (Input.GetKeyDown(KeyCode.Space) || currentStamina <= 0)
        {
            StopClimbing();
            return;
        }
        
        // Climbing movement
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        
        Vector3 climbUp = Vector3.up;
        Vector3 climbRight = Vector3.Cross(climbUp, climbNormal).normalized;
        
        Vector3 climbMove = (climbUp * vertical + climbRight * horizontal) * climbSpeed * Time.deltaTime;
        
        controller.Move(climbMove);
        
        // Drain stamina
        currentStamina -= staminaDrainClimb * Time.deltaTime;
        
        // Check if still touching climbable
        if (!CheckClimbable())
        {
            StopClimbing();
        }
    }
    
    void StopClimbing()
    {
        isClimbing = false;
        currentState = PlayerState.Falling;
    }
    
    void HandleStamina()
    {
        // Regenerate stamina when not using it
        if (currentState != PlayerState.Running && currentState != PlayerState.Climbing)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
        }
        
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }
    
    void UpdateAnimations()
    {
        if (animator == null) return;
        
        animator.SetBool("isWalking", currentState == PlayerState.Walking);
        animator.SetBool("isRunning", currentState == PlayerState.Running);
        animator.SetBool("isJumping", currentState == PlayerState.Jumping);
        animator.SetBool("isClimbing", currentState == PlayerState.Climbing);
        animator.SetBool("isGrounded", isGrounded);
    }
    
    void UpdateCameraPosition()
    {
        if (cameraTarget == null || mainCamera == null) return;
        
        // Calculate desired position with damping
        Quaternion rotation = Quaternion.Euler(cameraRotationX, cameraRotationY, 0);
        Vector3 direction = rotation * Vector3.back;
        desiredCameraPosition = cameraTarget.position + direction * cameraDistance;
        
        // Smooth movement
        mainCamera.transform.position = Vector3.Lerp(
            mainCamera.transform.position,
            desiredCameraPosition,
            cameraDamping * Time.deltaTime
        );
        
        mainCamera.transform.LookAt(cameraTarget.position);
    }
    
    void ToggleCursor()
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
        // Stamina bar
        float barWidth = 200f;
        float barHeight = 20f;
        float margin = 10f;
        
        GUI.Box(new Rect(margin, Screen.height - margin - barHeight, barWidth, barHeight), "");
        GUI.Box(new Rect(margin, Screen.height - margin - barHeight, barWidth * (currentStamina / maxStamina), barHeight), "");
        
        GUI.Label(new Rect(margin, Screen.height - margin - barHeight - 20f, barWidth, 20f), 
            $"Stamina: {Mathf.RoundToInt(currentStamina)}/{maxStamina}");
        
        // Controls
        GUI.Label(new Rect(margin, margin, 300, 150),
            "CONTROLES MIA:\n" +
            "WASD - Mover\n" +
            "Shift - Correr\n" +
            "Space - Pular\n" +
            "E - Escalar (perto de superfície)\n" +
            "Tab - Cursor\n" +
            $"Estado: {currentState}");
    }
}
