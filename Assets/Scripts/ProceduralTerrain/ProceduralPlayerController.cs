using UnityEngine;

/// <summary>
/// Player controller optimized for procedural terrain exploration
/// Genshin Impact style - smooth movement, camera follow, climbing
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ProceduralPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpHeight = 2.5f;
    public float gravity = -20f;
    public float rotationSmoothTime = 0.1f;
    
    [Header("Swimming")]
    public float swimSpeed = 3f;
    public float waterLevel = 3f;
    public bool isSwimming = false;
    
    [Header("Camera Settings")]
    public float cameraDistance = 6f;
    public float cameraHeight = 2.5f;
    public float cameraSensitivity = 3f;
    public float cameraMinY = -40f;
    public float cameraMaxY = 70f;
    public float cameraSmoothSpeed = 10f;
    
    [Header("Visual")]
    public Color playerColor = new Color(0.54f, 0.17f, 0.89f); // Purple like Mia
    public bool createDefaultModel = true;
    
    [Header("Controls")]
    public KeyCode runKey = KeyCode.LeftShift;
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode interactKey = KeyCode.E;
    
    // Components
    private CharacterController controller;
    private Camera playerCamera;
    private Transform cameraTarget;
    private Transform playerModel;
    
    // State
    private Vector3 velocity;
    private float cameraRotX = 20f;
    private float cameraRotY = 0f;
    private float currentSpeed;
    private float rotationVelocity;
    private bool isGrounded;
    
    // Animation (simple bobbing)
    private float bobTimer = 0f;
    private float bobAmount = 0.05f;
    private float bobSpeed = 10f;
    
    void Awake()
    {
        // Setup character controller
        controller = GetComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.4f;
        controller.center = new Vector3(0, 1f, 0);
        
        // Tag as player
        gameObject.tag = "Player";
        gameObject.layer = LayerMask.NameToLayer("Default");
    }
    
    void Start()
    {
        // Create player model if needed
        if (createDefaultModel)
        {
            CreatePlayerModel();
        }
        
        // Setup camera
        SetupCamera();
        
        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Find terrain generator and get water level
        ProceduralTerrainGenerator terrain = FindObjectOfType<ProceduralTerrainGenerator>();
        if (terrain != null)
        {
            waterLevel = terrain.waterLevel;
        }
    }
    
    void CreatePlayerModel()
    {
        // Create a stylized lowpoly character (Genshin-like proportions)
        playerModel = new GameObject("PlayerModel").transform;
        playerModel.SetParent(transform);
        playerModel.localPosition = Vector3.zero;
        
        Material playerMat = new Material(Shader.Find("Standard"));
        playerMat.color = playerColor;
        playerMat.SetFloat("_Glossiness", 0.3f);
        
        Material skinMat = new Material(Shader.Find("Standard"));
        skinMat.color = new Color(1f, 0.87f, 0.77f); // Skin tone
        skinMat.SetFloat("_Glossiness", 0.2f);
        
        Material hairMat = new Material(Shader.Find("Standard"));
        hairMat.color = new Color(0.2f, 0.1f, 0.3f); // Dark purple hair
        hairMat.SetFloat("_Glossiness", 0.4f);
        
        // Body (dress/coat)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(playerModel);
        body.transform.localPosition = new Vector3(0, 1f, 0);
        body.transform.localScale = new Vector3(0.6f, 0.8f, 0.4f);
        body.GetComponent<Renderer>().material = playerMat;
        Destroy(body.GetComponent<Collider>());
        
        // Lower body (skirt/legs)
        GameObject lower = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lower.name = "LowerBody";
        lower.transform.SetParent(playerModel);
        lower.transform.localPosition = new Vector3(0, 0.4f, 0);
        lower.transform.localScale = new Vector3(0.5f, 0.6f, 0.35f);
        lower.GetComponent<Renderer>().material = playerMat;
        Destroy(lower.GetComponent<Collider>());
        
        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "Head";
        head.transform.SetParent(playerModel);
        head.transform.localPosition = new Vector3(0, 1.7f, 0);
        head.transform.localScale = new Vector3(0.4f, 0.45f, 0.4f);
        head.GetComponent<Renderer>().material = skinMat;
        Destroy(head.GetComponent<Collider>());
        
        // Hair
        GameObject hair = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hair.name = "Hair";
        hair.transform.SetParent(playerModel);
        hair.transform.localPosition = new Vector3(0, 1.85f, -0.05f);
        hair.transform.localScale = new Vector3(0.45f, 0.35f, 0.45f);
        hair.GetComponent<Renderer>().material = hairMat;
        Destroy(hair.GetComponent<Collider>());
        
        // Hair back (ponytail style)
        GameObject hairBack = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hairBack.name = "HairBack";
        hairBack.transform.SetParent(playerModel);
        hairBack.transform.localPosition = new Vector3(0, 1.5f, -0.25f);
        hairBack.transform.localScale = new Vector3(0.2f, 0.5f, 0.15f);
        hairBack.GetComponent<Renderer>().material = hairMat;
        Destroy(hairBack.GetComponent<Collider>());
        
        // Arms
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.name = i < 0 ? "LeftArm" : "RightArm";
            arm.transform.SetParent(playerModel);
            arm.transform.localPosition = new Vector3(i * 0.4f, 1f, 0);
            arm.transform.localScale = new Vector3(0.15f, 0.5f, 0.15f);
            arm.GetComponent<Renderer>().material = playerMat;
            Destroy(arm.GetComponent<Collider>());
            
            // Hands
            GameObject hand = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hand.name = i < 0 ? "LeftHand" : "RightHand";
            hand.transform.SetParent(playerModel);
            hand.transform.localPosition = new Vector3(i * 0.4f, 0.65f, 0);
            hand.transform.localScale = new Vector3(0.12f, 0.15f, 0.12f);
            hand.GetComponent<Renderer>().material = skinMat;
            Destroy(hand.GetComponent<Collider>());
        }
        
        // Legs
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg.name = i < 0 ? "LeftLeg" : "RightLeg";
            leg.transform.SetParent(playerModel);
            leg.transform.localPosition = new Vector3(i * 0.15f, 0.1f, 0);
            leg.transform.localScale = new Vector3(0.15f, 0.2f, 0.15f);
            leg.GetComponent<Renderer>().material = skinMat;
            Destroy(leg.GetComponent<Collider>());
        }
        
        // Eyes (simple cubes)
        Material eyeMat = new Material(Shader.Find("Standard"));
        eyeMat.color = new Color(0.3f, 0.2f, 0.5f); // Purple eyes
        eyeMat.SetFloat("_Glossiness", 0.8f);
        
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Cube);
            eye.name = i < 0 ? "LeftEye" : "RightEye";
            eye.transform.SetParent(playerModel);
            eye.transform.localPosition = new Vector3(i * 0.1f, 1.72f, 0.18f);
            eye.transform.localScale = new Vector3(0.08f, 0.06f, 0.05f);
            eye.GetComponent<Renderer>().material = eyeMat;
            Destroy(eye.GetComponent<Collider>());
        }
    }
    
    void SetupCamera()
    {
        // Find or create camera
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            GameObject camObj = new GameObject("PlayerCamera");
            playerCamera = camObj.AddComponent<Camera>();
            playerCamera.tag = "MainCamera";
        }
        
        // Create camera target
        GameObject targetObj = new GameObject("CameraTarget");
        targetObj.transform.SetParent(transform);
        targetObj.transform.localPosition = new Vector3(0, cameraHeight, 0);
        cameraTarget = targetObj.transform;
        
        // Initial camera position
        UpdateCameraPosition(true);
        
        // Add audio listener if not present
        if (playerCamera.GetComponent<AudioListener>() == null)
        {
            playerCamera.gameObject.AddComponent<AudioListener>();
        }
    }
    
    void Update()
    {
        // Cursor toggle
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleCursor();
        }
        
        // Exit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            return;
        }
        
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleCameraInput();
            HandleMovement();
        }
        
        // Update swimming state
        CheckSwimming();
        
        // Animate player model
        AnimateModel();
    }
    
    void LateUpdate()
    {
        UpdateCameraPosition(false);
    }
    
    void HandleCameraInput()
    {
        float mouseX = Input.GetAxis("Mouse X") * cameraSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * cameraSensitivity;
        
        cameraRotY += mouseX;
        cameraRotX -= mouseY;
        cameraRotX = Mathf.Clamp(cameraRotX, cameraMinY, cameraMaxY);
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
        Vector3 inputDirection = new Vector3(horizontal, 0, vertical).normalized;
        
        if (inputDirection.magnitude >= 0.1f)
        {
            // Calculate movement direction relative to camera
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + cameraRotY;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            // Determine speed
            bool isRunning = Input.GetKey(runKey);
            float targetSpeed = isSwimming ? swimSpeed : (isRunning ? runSpeed : walkSpeed);
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 10f);
            
            controller.Move(moveDirection * currentSpeed * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.Lerp(currentSpeed, 0, Time.deltaTime * 10f);
        }
        
        // Jump (not while swimming)
        if (Input.GetKeyDown(jumpKey) && isGrounded && !isSwimming)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        // Swimming up/down
        if (isSwimming)
        {
            if (Input.GetKey(jumpKey))
            {
                velocity.y = swimSpeed;
            }
            else if (Input.GetKey(KeyCode.LeftControl))
            {
                velocity.y = -swimSpeed;
            }
            else
            {
                velocity.y = Mathf.Lerp(velocity.y, 0, Time.deltaTime * 5f);
            }
        }
        else
        {
            // Apply gravity
            velocity.y += gravity * Time.deltaTime;
        }
        
        controller.Move(velocity * Time.deltaTime);
    }
    
    void CheckSwimming()
    {
        float headY = transform.position.y + 1.5f;
        isSwimming = headY < waterLevel;
        
        // Float at water surface
        if (transform.position.y < waterLevel - 0.5f && !Input.GetKey(KeyCode.LeftControl))
        {
            if (velocity.y < 0 && isSwimming)
            {
                velocity.y = Mathf.Lerp(velocity.y, 2f, Time.deltaTime * 3f);
            }
        }
    }
    
    void UpdateCameraPosition(bool instant)
    {
        if (cameraTarget == null || playerCamera == null) return;
        
        // Update camera target position
        cameraTarget.localPosition = new Vector3(0, cameraHeight, 0);
        
        // Calculate camera position
        Quaternion rotation = Quaternion.Euler(cameraRotX, cameraRotY, 0);
        Vector3 direction = rotation * Vector3.back;
        Vector3 desiredPosition = cameraTarget.position + direction * cameraDistance;
        
        // Simple obstacle avoidance
        RaycastHit hit;
        if (Physics.Raycast(cameraTarget.position, direction, out hit, cameraDistance, ~LayerMask.GetMask("Player")))
        {
            desiredPosition = hit.point + hit.normal * 0.3f;
        }
        
        // Apply position
        if (instant)
        {
            playerCamera.transform.position = desiredPosition;
        }
        else
        {
            playerCamera.transform.position = Vector3.Lerp(
                playerCamera.transform.position,
                desiredPosition,
                Time.deltaTime * cameraSmoothSpeed
            );
        }
        
        playerCamera.transform.LookAt(cameraTarget.position);
    }
    
    void AnimateModel()
    {
        if (playerModel == null) return;
        
        // Bob when moving
        if (currentSpeed > 0.5f && isGrounded)
        {
            bobTimer += Time.deltaTime * bobSpeed * (currentSpeed / walkSpeed);
            float bob = Mathf.Sin(bobTimer) * bobAmount;
            playerModel.localPosition = new Vector3(0, bob, 0);
            
            // Slight rotation for walk animation feel
            float tilt = Mathf.Sin(bobTimer) * 2f;
            playerModel.localRotation = Quaternion.Euler(0, 0, tilt);
        }
        else
        {
            playerModel.localPosition = Vector3.Lerp(playerModel.localPosition, Vector3.zero, Time.deltaTime * 5f);
            playerModel.localRotation = Quaternion.Lerp(playerModel.localRotation, Quaternion.identity, Time.deltaTime * 5f);
        }
        
        // Swimming animation
        if (isSwimming)
        {
            float swimTilt = Mathf.Sin(Time.time * 3f) * 5f;
            playerModel.localRotation = Quaternion.Euler(30, 0, swimTilt);
        }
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
        // HUD
        GUIStyle style = new GUIStyle();
        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        
        // Shadow effect
        GUIStyle shadowStyle = new GUIStyle(style);
        shadowStyle.normal.textColor = Color.black;
        
        string status = isSwimming ? "🏊 Nadando" : (currentSpeed > walkSpeed + 1 ? "🏃 Correndo" : (currentSpeed > 0.5f ? "🚶 Andando" : "⏸ Parado"));
        
        // Draw shadow then text
        GUI.Label(new Rect(12, 12, 300, 30), status, shadowStyle);
        GUI.Label(new Rect(10, 10, 300, 30), status, style);
        
        // Controls help
        style.fontSize = 14;
        style.fontStyle = FontStyle.Normal;
        shadowStyle.fontSize = 14;
        shadowStyle.fontStyle = FontStyle.Normal;
        
        string controls = "WASD - Mover | Mouse - Câmera\n" +
                         "Shift - Correr | Space - Pular\n" +
                         "TAB - Cursor | ESC - Menu";
        
        GUI.Label(new Rect(12, Screen.height - 78, 400, 80), controls, shadowStyle);
        GUI.Label(new Rect(10, Screen.height - 80, 400, 80), controls, style);
        
        // Position indicator
        string pos = $"Pos: ({transform.position.x:F0}, {transform.position.y:F0}, {transform.position.z:F0})";
        GUI.Label(new Rect(Screen.width - 202, 12, 200, 30), pos, shadowStyle);
        GUI.Label(new Rect(Screen.width - 200, 10, 200, 30), pos, style);
    }
}
