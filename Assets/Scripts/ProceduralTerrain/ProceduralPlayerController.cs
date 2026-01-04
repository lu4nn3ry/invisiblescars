using UnityEngine;

/// <summary>
/// Player controller - Genshin Impact style
/// Smooth movement, camera follow, swimming
/// With input fallback for missing axis configuration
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
    
    [Header("Visual - Genshin Style")]
    public Color hairColor = new Color(0.15f, 0.05f, 0.2f);
    public Color skinColor = new Color(1f, 0.87f, 0.77f);
    public Color outfitColor = new Color(0.54f, 0.17f, 0.89f);
    public Color outfitAccent = new Color(0.9f, 0.7f, 0.2f);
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
    
    // Input fallback
    private Vector3 lastMousePosition;
    private bool inputInitialized = false;
    
    // Animation
    private float bobTimer = 0f;
    private float bobAmount = 0.03f;
    private float bobSpeed = 12f;
    
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.4f;
        controller.center = new Vector3(0, 1f, 0);
        gameObject.tag = "Player";
    }
    
    void Start()
    {
        if (createDefaultModel)
            CreateGenshinStyleModel();
        
        SetupCamera();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        lastMousePosition = Input.mousePosition;
        inputInitialized = true;
        
        ProceduralTerrainGenerator terrain = FindObjectOfType<ProceduralTerrainGenerator>();
        if (terrain != null)
            waterLevel = terrain.waterLevel;
    }
    
    void CreateGenshinStyleModel()
    {
        playerModel = new GameObject("PlayerModel").transform;
        playerModel.SetParent(transform);
        playerModel.localPosition = Vector3.zero;
        
        Material outfitMat = CreateMat(outfitColor);
        Material skinMat = CreateMat(skinColor, 0.3f);
        Material hairMat = CreateMat(hairColor, 0.5f);
        Material accentMat = CreateMat(outfitAccent, 0.6f);
        Material eyeMat = CreateMat(new Color(0.4f, 0.2f, 0.6f), 0.8f);
        Material whiteMat = CreateMat(Color.white, 0.9f);
        Material shoeMat = CreateMat(new Color(0.2f, 0.15f, 0.25f), 0.4f);
        
        // Body
        CreatePart("Body", playerModel, new Vector3(0, 1.05f, 0), new Vector3(0.55f, 0.7f, 0.35f), outfitMat);
        CreatePart("Collar", playerModel, new Vector3(0, 1.45f, 0), new Vector3(0.5f, 0.12f, 0.32f), accentMat);
        
        // Skirt
        var skirt = CreatePart("Skirt", playerModel, new Vector3(0, 0.55f, 0), new Vector3(0.6f, 0.4f, 0.4f), outfitMat);
        skirt.transform.localRotation = Quaternion.Euler(0, 0, 2);
        CreatePart("SkirtAccent", playerModel, new Vector3(0, 0.35f, 0), new Vector3(0.58f, 0.08f, 0.38f), accentMat);
        
        // Head
        CreatePart("Head", playerModel, new Vector3(0, 1.72f, 0), new Vector3(0.38f, 0.42f, 0.38f), skinMat);
        
        // Hair
        CreatePart("HairMain", playerModel, new Vector3(0, 1.88f, -0.02f), new Vector3(0.42f, 0.32f, 0.42f), hairMat);
        CreatePart("HairBangs", playerModel, new Vector3(0, 1.82f, 0.15f), new Vector3(0.38f, 0.15f, 0.1f), hairMat);
        CreatePart("HairSideL", playerModel, new Vector3(-0.2f, 1.65f, 0.05f), new Vector3(0.08f, 0.35f, 0.12f), hairMat);
        CreatePart("HairSideR", playerModel, new Vector3(0.2f, 1.65f, 0.05f), new Vector3(0.08f, 0.35f, 0.12f), hairMat);
        CreatePart("HairBack", playerModel, new Vector3(0, 1.5f, -0.22f), new Vector3(0.18f, 0.6f, 0.12f), hairMat);
        CreatePart("HairAccessory", playerModel, new Vector3(0.15f, 1.9f, -0.1f), new Vector3(0.12f, 0.08f, 0.08f), accentMat);
        
        // Eyes
        CreatePart("EyeL", playerModel, new Vector3(-0.09f, 1.75f, 0.17f), new Vector3(0.08f, 0.1f, 0.04f), eyeMat);
        CreatePart("EyeR", playerModel, new Vector3(0.09f, 1.75f, 0.17f), new Vector3(0.08f, 0.1f, 0.04f), eyeMat);
        CreatePart("EyeHighlightL", playerModel, new Vector3(-0.07f, 1.77f, 0.19f), new Vector3(0.025f, 0.03f, 0.02f), whiteMat);
        CreatePart("EyeHighlightR", playerModel, new Vector3(0.11f, 1.77f, 0.19f), new Vector3(0.025f, 0.03f, 0.02f), whiteMat);
        
        // Arms
        CreatePart("SleeveL", playerModel, new Vector3(-0.35f, 1.1f, 0), new Vector3(0.18f, 0.35f, 0.18f), outfitMat);
        CreatePart("SleeveR", playerModel, new Vector3(0.35f, 1.1f, 0), new Vector3(0.18f, 0.35f, 0.18f), outfitMat);
        CreatePart("HandL", playerModel, new Vector3(-0.35f, 0.82f, 0), new Vector3(0.1f, 0.15f, 0.1f), skinMat);
        CreatePart("HandR", playerModel, new Vector3(0.35f, 0.82f, 0), new Vector3(0.1f, 0.15f, 0.1f), skinMat);
        
        // Legs
        CreatePart("LegL", playerModel, new Vector3(-0.12f, 0.18f, 0), new Vector3(0.12f, 0.35f, 0.12f), skinMat);
        CreatePart("LegR", playerModel, new Vector3(0.12f, 0.18f, 0), new Vector3(0.12f, 0.35f, 0.12f), skinMat);
        CreatePart("ShoeL", playerModel, new Vector3(-0.12f, 0.05f, 0.02f), new Vector3(0.1f, 0.1f, 0.15f), shoeMat);
        CreatePart("ShoeR", playerModel, new Vector3(0.12f, 0.05f, 0.02f), new Vector3(0.1f, 0.1f, 0.15f), shoeMat);
    }
    
    Material CreateMat(Color color, float gloss = 0.2f)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", gloss);
        mat.SetFloat("_Metallic", 0f);
        return mat;
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = mat;
        Destroy(part.GetComponent<Collider>());
        return part;
    }
    
    void SetupCamera()
    {
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            GameObject camObj = new GameObject("PlayerCamera");
            playerCamera = camObj.AddComponent<Camera>();
            playerCamera.tag = "MainCamera";
        }
        
        GameObject targetObj = new GameObject("CameraTarget");
        targetObj.transform.SetParent(transform);
        targetObj.transform.localPosition = new Vector3(0, cameraHeight, 0);
        cameraTarget = targetObj.transform;
        
        UpdateCameraPosition(true);
        
        if (playerCamera.GetComponent<AudioListener>() == null)
            playerCamera.gameObject.AddComponent<AudioListener>();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleCursor();
        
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
        
        CheckSwimming();
        AnimateModel();
    }
    
    void LateUpdate()
    {
        UpdateCameraPosition(false);
    }
    
    void HandleCameraInput()
    {
        float mouseX = 0f;
        float mouseY = 0f;
        
        // Try standard input first, with fallback
        try
        {
            mouseX = Input.GetAxis("Mouse X");
            mouseY = Input.GetAxis("Mouse Y");
        }
        catch (System.ArgumentException)
        {
            // Fallback: manual mouse delta
            if (inputInitialized)
            {
                Vector3 delta = Input.mousePosition - lastMousePosition;
                mouseX = delta.x * 0.1f;
                mouseY = delta.y * 0.1f;
            }
        }
        
        lastMousePosition = Input.mousePosition;
        
        // Arrow keys as alternative
        if (Input.GetKey(KeyCode.RightArrow)) mouseX += 2f;
        if (Input.GetKey(KeyCode.LeftArrow)) mouseX -= 2f;
        if (Input.GetKey(KeyCode.UpArrow)) mouseY += 2f;
        if (Input.GetKey(KeyCode.DownArrow)) mouseY -= 2f;
        
        cameraRotY += mouseX * cameraSensitivity;
        cameraRotX -= mouseY * cameraSensitivity;
        cameraRotX = Mathf.Clamp(cameraRotX, cameraMinY, cameraMaxY);
    }
    
    void HandleMovement()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;
        
        float horizontal = 0f;
        float vertical = 0f;
        
        // Input with fallback
        try
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
        }
        catch (System.ArgumentException)
        {
            if (Input.GetKey(KeyCode.A)) horizontal = -1f;
            if (Input.GetKey(KeyCode.D)) horizontal = 1f;
            if (Input.GetKey(KeyCode.W)) vertical = 1f;
            if (Input.GetKey(KeyCode.S)) vertical = -1f;
        }
        
        Vector3 inputDir = new Vector3(horizontal, 0, vertical).normalized;
        
        if (inputDir.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + cameraRotY;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            bool isRunning = Input.GetKey(runKey);
            float targetSpeed = isSwimming ? swimSpeed : (isRunning ? runSpeed : walkSpeed);
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 10f);
            
            controller.Move(moveDir * currentSpeed * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.Lerp(currentSpeed, 0, Time.deltaTime * 10f);
        }
        
        // Jump
        if (Input.GetKeyDown(jumpKey) && isGrounded && !isSwimming)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        
        // Swimming
        if (isSwimming)
        {
            if (Input.GetKey(jumpKey))
                velocity.y = swimSpeed;
            else if (Input.GetKey(KeyCode.LeftControl))
                velocity.y = -swimSpeed;
            else
                velocity.y = Mathf.Lerp(velocity.y, 0, Time.deltaTime * 5f);
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }
        
        controller.Move(velocity * Time.deltaTime);
    }
    
    void CheckSwimming()
    {
        float headY = transform.position.y + 1.5f;
        isSwimming = headY < waterLevel;
        
        if (transform.position.y < waterLevel - 0.5f && !Input.GetKey(KeyCode.LeftControl))
        {
            if (velocity.y < 0 && isSwimming)
                velocity.y = Mathf.Lerp(velocity.y, 2f, Time.deltaTime * 3f);
        }
    }
    
    void UpdateCameraPosition(bool instant)
    {
        if (cameraTarget == null || playerCamera == null) return;
        
        cameraTarget.localPosition = new Vector3(0, cameraHeight, 0);
        
        Quaternion rotation = Quaternion.Euler(cameraRotX, cameraRotY, 0);
        Vector3 direction = rotation * Vector3.back;
        Vector3 desiredPosition = cameraTarget.position + direction * cameraDistance;
        
        RaycastHit hit;
        if (Physics.Raycast(cameraTarget.position, direction, out hit, cameraDistance, ~LayerMask.GetMask("Player")))
            desiredPosition = hit.point + hit.normal * 0.3f;
        
        if (instant)
            playerCamera.transform.position = desiredPosition;
        else
            playerCamera.transform.position = Vector3.Lerp(playerCamera.transform.position, desiredPosition, Time.deltaTime * cameraSmoothSpeed);
        
        playerCamera.transform.LookAt(cameraTarget.position);
    }
    
    void AnimateModel()
    {
        if (playerModel == null) return;
        
        if (currentSpeed > 0.5f && isGrounded)
        {
            bobTimer += Time.deltaTime * bobSpeed * (currentSpeed / walkSpeed);
            float bob = Mathf.Sin(bobTimer) * bobAmount;
            playerModel.localPosition = new Vector3(0, bob, 0);
            playerModel.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(bobTimer) * 1.5f);
        }
        else
        {
            playerModel.localPosition = Vector3.Lerp(playerModel.localPosition, Vector3.zero, Time.deltaTime * 5f);
            playerModel.localRotation = Quaternion.Lerp(playerModel.localRotation, Quaternion.identity, Time.deltaTime * 5f);
        }
        
        if (isSwimming)
            playerModel.localRotation = Quaternion.Euler(25, 0, Mathf.Sin(Time.time * 3f) * 5f);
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
        GUIStyle style = new GUIStyle();
        style.fontSize = 16;
        style.fontStyle = FontStyle.Bold;
        
        GUI.color = new Color(0, 0, 0, 0.5f);
        GUI.Box(new Rect(8, 8, 180, 28), "");
        GUI.color = Color.white;
        
        style.normal.textColor = Color.white;
        
        string status = isSwimming ? "💧 Nadando" : (currentSpeed > walkSpeed + 1 ? "💨 Correndo" : (currentSpeed > 0.5f ? "🚶 Andando" : ""));
        if (!string.IsNullOrEmpty(status))
            GUI.Label(new Rect(15, 12, 200, 30), status, style);
        
        style.fontSize = 12;
        style.fontStyle = FontStyle.Normal;
        style.normal.textColor = new Color(1, 1, 1, 0.7f);
        
        GUI.color = new Color(0, 0, 0, 0.3f);
        GUI.Box(new Rect(8, Screen.height - 55, 200, 48), "");
        GUI.color = Color.white;
        
        GUI.Label(new Rect(15, Screen.height - 50, 200, 50),
            "WASD - Mover | Shift - Correr\nSpace - Pular | TAB - Cursor\nSetas - Câmera | ESC - Menu", style);
    }
}
