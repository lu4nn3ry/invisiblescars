using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Ellysa Character Controller - IA assistente no mundo 3D
/// Personagem com animações avançadas, expressões faciais e interações
/// Cor principal: Rosa/Pink (#FF1493)
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class EllysaPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpHeight = 2.5f;
    public float gravity = -20f;
    public float rotationSmoothTime = 0.08f;
    
    [Header("Swimming")]
    public float swimSpeed = 3f;
    public float waterLevel = 3f;
    public bool isSwimming = false;
    
    [Header("Camera Settings")]
    public float cameraDistance = 5f;
    public float cameraHeight = 2f;
    public float cameraSensitivity = 3f;
    public float cameraMinY = -40f;
    public float cameraMaxY = 70f;
    public float cameraSmoothSpeed = 12f;
    
    [Header("Ellysa Visual")]
    public Color primaryColor = new Color(1f, 0.08f, 0.58f);      // #FF1493 - Deep Pink
    public Color secondaryColor = new Color(0.95f, 0.5f, 0.8f);   // Light Pink
    public Color hairColor = new Color(0.95f, 0.75f, 0.9f);       // Platinum Pink
    public Color skinColor = new Color(1f, 0.92f, 0.9f);          // Pale skin
    public Color eyeColor = new Color(0.8f, 0.2f, 0.6f);          // Magenta eyes
    public Color glowColor = new Color(1f, 0.4f, 0.8f);           // Glow effect
    public bool createDefaultModel = true;
    
    [Header("Animation Settings")]
    public float breathingSpeed = 2f;
    public float breathingAmount = 0.02f;
    public float blinkInterval = 3.5f;
    public float hairSwaySpeed = 2f;
    public float hairSwayAmount = 5f;
    
    [Header("Interaction")]
    public float interactionRadius = 3f;
    public KeyCode interactKey = KeyCode.E;
    public KeyCode emoteKey = KeyCode.Q;
    
    [Header("Controls")]
    public KeyCode runKey = KeyCode.LeftShift;
    public KeyCode jumpKey = KeyCode.Space;
    
    // Components
    private CharacterController controller;
    private Camera playerCamera;
    private Transform cameraTarget;
    private Transform playerModel;
    
    // Body parts for animation
    private Transform head;
    private Transform body;
    private Transform leftArm, rightArm;
    private Transform leftLeg, rightLeg;
    private Transform hairBack, hairLeft, hairRight;
    private Transform leftEye, rightEye;
    private Transform leftEyelid, rightEyelid;
    private Transform skirt;
    private Transform energyOrb;
    private Light ellysaGlow;
    
    // State
    private Vector3 velocity;
    private float cameraRotX = 15f;
    private float cameraRotY = 0f;
    private float currentSpeed;
    private float rotationVelocity;
    private bool isGrounded;
    
    // Animation state
    private float animationTime;
    private float blinkTimer;
    private float nextBlinkTime;
    private bool isBlinking;
    private float blinkProgress;
    private float idleTimer;
    private int currentEmote;
    private float emoteTimer;
    
    // Movement animation
    private float walkCycle;
    private float armSwing;
    private float legSwing;
    
    // Input fallback
    private Vector3 lastMousePosition;
    private bool inputInitialized = false;
    
    // Interaction
    private GameObject nearestInteractable;
    private bool canInteract;
    
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.35f;
        controller.center = new Vector3(0, 1f, 0);
        gameObject.tag = "Player";
        gameObject.name = "Ellysa";
    }
    
    void Start()
    {
        if (createDefaultModel)
            CreateEllysaModel();
        
        SetupCamera();
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        lastMousePosition = Input.mousePosition;
        inputInitialized = true;
        
        ProceduralTerrainGenerator terrain = FindObjectOfType<ProceduralTerrainGenerator>();
        if (terrain != null)
            waterLevel = terrain.waterLevel;
        
        nextBlinkTime = Time.time + Random.Range(2f, 5f);
    }
    
    void CreateEllysaModel()
    {
        playerModel = new GameObject("EllysaModel").transform;
        playerModel.SetParent(transform);
        playerModel.localPosition = Vector3.zero;
        
        // Materials
        Material primaryMat = CreateMat(primaryColor, 0.6f);
        Material secondaryMat = CreateMat(secondaryColor, 0.5f);
        Material skinMat = CreateMat(skinColor, 0.3f);
        Material hairMat = CreateMat(hairColor, 0.4f);
        Material eyeMat = CreateEmissiveMat(eyeColor, 0.5f);
        Material whiteMat = CreateMat(Color.white, 0.9f);
        Material glowMat = CreateEmissiveMat(glowColor, 2f);
        Material darkMat = CreateMat(new Color(0.15f, 0.1f, 0.15f), 0.3f);
        
        // === BODY ===
        body = CreatePart("Body", playerModel, new Vector3(0, 1.05f, 0), new Vector3(0.5f, 0.65f, 0.3f), primaryMat).transform;
        CreatePart("BodyAccent", body, new Vector3(0, 0, 0.16f), new Vector3(0.35f, 0.5f, 0.02f), secondaryMat);
        CreatePart("Collar", body, new Vector3(0, 0.38f, 0), new Vector3(0.48f, 0.1f, 0.28f), secondaryMat);
        
        // Chest glow pattern (AI symbol)
        CreatePart("ChestGlow", body, new Vector3(0, 0.1f, 0.16f), new Vector3(0.15f, 0.15f, 0.01f), glowMat);
        
        // === SKIRT ===
        skirt = CreatePart("Skirt", playerModel, new Vector3(0, 0.6f, 0), new Vector3(0.55f, 0.35f, 0.4f), primaryMat).transform;
        CreatePart("SkirtTrim", skirt, new Vector3(0, -0.15f, 0), new Vector3(0.58f, 0.06f, 0.42f), secondaryMat);
        CreatePart("SkirtInner", skirt, new Vector3(0, -0.05f, 0), new Vector3(0.5f, 0.2f, 0.35f), darkMat);
        
        // === HEAD ===
        head = CreatePart("Head", playerModel, new Vector3(0, 1.72f, 0), new Vector3(0.36f, 0.4f, 0.35f), skinMat).transform;
        
        // Face details
        CreatePart("Nose", head, new Vector3(0, -0.02f, 0.17f), new Vector3(0.04f, 0.06f, 0.04f), skinMat);
        CreatePart("Cheeks", head, new Vector3(-0.11f, -0.05f, 0.12f), new Vector3(0.06f, 0.04f, 0.02f), 
            CreateMat(new Color(1f, 0.7f, 0.75f), 0.2f)); // Blush
        CreatePart("Cheeks", head, new Vector3(0.11f, -0.05f, 0.12f), new Vector3(0.06f, 0.04f, 0.02f), 
            CreateMat(new Color(1f, 0.7f, 0.75f), 0.2f));
        
        // Lips
        CreatePart("Lips", head, new Vector3(0, -0.1f, 0.16f), new Vector3(0.08f, 0.02f, 0.02f), 
            CreateMat(new Color(1f, 0.5f, 0.6f), 0.5f));
        
        // === EYES ===
        // Eye whites
        CreatePart("EyeWhiteL", head, new Vector3(-0.08f, 0.03f, 0.15f), new Vector3(0.08f, 0.09f, 0.03f), whiteMat);
        CreatePart("EyeWhiteR", head, new Vector3(0.08f, 0.03f, 0.15f), new Vector3(0.08f, 0.09f, 0.03f), whiteMat);
        
        // Irises (emissive)
        leftEye = CreatePart("EyeL", head, new Vector3(-0.08f, 0.03f, 0.165f), new Vector3(0.055f, 0.07f, 0.02f), eyeMat).transform;
        rightEye = CreatePart("EyeR", head, new Vector3(0.08f, 0.03f, 0.165f), new Vector3(0.055f, 0.07f, 0.02f), eyeMat).transform;
        
        // Pupils
        CreatePart("PupilL", leftEye, new Vector3(0, 0, 0.01f), new Vector3(0.5f, 0.55f, 0.5f), darkMat);
        CreatePart("PupilR", rightEye, new Vector3(0, 0, 0.01f), new Vector3(0.5f, 0.55f, 0.5f), darkMat);
        
        // Eye highlights
        CreatePart("HighlightL", leftEye, new Vector3(0.012f, 0.015f, 0.015f), new Vector3(0.25f, 0.25f, 0.2f), whiteMat);
        CreatePart("HighlightR", rightEye, new Vector3(0.012f, 0.015f, 0.015f), new Vector3(0.25f, 0.25f, 0.2f), whiteMat);
        
        // Eyelids
        leftEyelid = CreatePart("EyelidL", head, new Vector3(-0.08f, 0.08f, 0.155f), new Vector3(0.09f, 0.02f, 0.04f), skinMat).transform;
        rightEyelid = CreatePart("EyelidR", head, new Vector3(0.08f, 0.08f, 0.155f), new Vector3(0.09f, 0.02f, 0.04f), skinMat).transform;
        
        // === HAIR ===
        // Main hair volume
        CreatePart("HairTop", playerModel, new Vector3(0, 1.92f, -0.02f), new Vector3(0.4f, 0.2f, 0.38f), hairMat);
        CreatePart("HairMiddle", playerModel, new Vector3(0, 1.82f, -0.05f), new Vector3(0.42f, 0.15f, 0.4f), hairMat);
        
        // Bangs
        CreatePart("Bangs", head, new Vector3(0, 0.15f, 0.14f), new Vector3(0.35f, 0.12f, 0.08f), hairMat);
        CreatePart("BangsLeft", head, new Vector3(-0.12f, 0.1f, 0.13f), new Vector3(0.1f, 0.15f, 0.06f), hairMat);
        CreatePart("BangsRight", head, new Vector3(0.12f, 0.1f, 0.13f), new Vector3(0.1f, 0.15f, 0.06f), hairMat);
        
        // Side hair
        hairLeft = CreatePart("HairSideL", playerModel, new Vector3(-0.2f, 1.55f, 0.02f), new Vector3(0.08f, 0.45f, 0.1f), hairMat).transform;
        hairRight = CreatePart("HairSideR", playerModel, new Vector3(0.2f, 1.55f, 0.02f), new Vector3(0.08f, 0.45f, 0.1f), hairMat).transform;
        
        // Back hair (long, flowing)
        hairBack = CreatePart("HairBack", playerModel, new Vector3(0, 1.4f, -0.2f), new Vector3(0.35f, 0.8f, 0.15f), hairMat).transform;
        CreatePart("HairBackTip", hairBack, new Vector3(0, -0.45f, 0.02f), new Vector3(0.8f, 0.25f, 0.8f), hairMat);
        
        // Hair accessories (digital/holographic look)
        CreatePart("HairClipL", playerModel, new Vector3(-0.18f, 1.85f, -0.05f), new Vector3(0.08f, 0.04f, 0.04f), glowMat);
        CreatePart("HairClipR", playerModel, new Vector3(0.18f, 1.85f, -0.05f), new Vector3(0.08f, 0.04f, 0.04f), glowMat);
        
        // === ARMS ===
        // Shoulders
        CreatePart("ShoulderL", body, new Vector3(-0.3f, 0.25f, 0), new Vector3(0.12f, 0.1f, 0.12f), primaryMat);
        CreatePart("ShoulderR", body, new Vector3(0.3f, 0.25f, 0), new Vector3(0.12f, 0.1f, 0.12f), primaryMat);
        
        // Upper arms (sleeves)
        leftArm = new GameObject("LeftArm").transform;
        leftArm.SetParent(playerModel);
        leftArm.localPosition = new Vector3(-0.32f, 1.2f, 0);
        
        rightArm = new GameObject("RightArm").transform;
        rightArm.SetParent(playerModel);
        rightArm.localPosition = new Vector3(0.32f, 1.2f, 0);
        
        CreatePart("SleeveL", leftArm, new Vector3(0, -0.12f, 0), new Vector3(0.14f, 0.28f, 0.14f), primaryMat);
        CreatePart("SleeveR", rightArm, new Vector3(0, -0.12f, 0), new Vector3(0.14f, 0.28f, 0.14f), primaryMat);
        
        // Sleeve trim
        CreatePart("SleeveTrimL", leftArm, new Vector3(0, -0.25f, 0), new Vector3(0.15f, 0.04f, 0.15f), secondaryMat);
        CreatePart("SleeveTrimR", rightArm, new Vector3(0, -0.25f, 0), new Vector3(0.15f, 0.04f, 0.15f), secondaryMat);
        
        // Forearms (skin)
        CreatePart("ForearmL", leftArm, new Vector3(0, -0.38f, 0), new Vector3(0.09f, 0.18f, 0.09f), skinMat);
        CreatePart("ForearmR", rightArm, new Vector3(0, -0.38f, 0), new Vector3(0.09f, 0.18f, 0.09f), skinMat);
        
        // Hands
        CreatePart("HandL", leftArm, new Vector3(0, -0.52f, 0), new Vector3(0.08f, 0.1f, 0.05f), skinMat);
        CreatePart("HandR", rightArm, new Vector3(0, -0.52f, 0), new Vector3(0.08f, 0.1f, 0.05f), skinMat);
        
        // Bracelet accessories
        CreatePart("BraceletL", leftArm, new Vector3(0, -0.3f, 0), new Vector3(0.1f, 0.03f, 0.1f), glowMat);
        CreatePart("BraceletR", rightArm, new Vector3(0, -0.3f, 0), new Vector3(0.1f, 0.03f, 0.1f), glowMat);
        
        // === LEGS ===
        leftLeg = new GameObject("LeftLeg").transform;
        leftLeg.SetParent(playerModel);
        leftLeg.localPosition = new Vector3(-0.1f, 0.4f, 0);
        
        rightLeg = new GameObject("RightLeg").transform;
        rightLeg.SetParent(playerModel);
        rightLeg.localPosition = new Vector3(0.1f, 0.4f, 0);
        
        // Thighs (skin with stockings)
        CreatePart("ThighL", leftLeg, new Vector3(0, -0.12f, 0), new Vector3(0.12f, 0.2f, 0.12f), skinMat);
        CreatePart("ThighR", rightLeg, new Vector3(0, -0.12f, 0), new Vector3(0.12f, 0.2f, 0.12f), skinMat);
        
        // Lower legs (stockings)
        Material stockingMat = CreateMat(new Color(0.2f, 0.15f, 0.2f, 0.9f), 0.6f);
        CreatePart("CalfL", leftLeg, new Vector3(0, -0.32f, 0), new Vector3(0.1f, 0.2f, 0.1f), stockingMat);
        CreatePart("CalfR", rightLeg, new Vector3(0, -0.32f, 0), new Vector3(0.1f, 0.2f, 0.1f), stockingMat);
        
        // Shoes (stylized boots)
        Material bootMat = CreateMat(primaryColor * 0.7f, 0.5f);
        CreatePart("BootL", leftLeg, new Vector3(0, -0.45f, 0.02f), new Vector3(0.1f, 0.12f, 0.14f), bootMat);
        CreatePart("BootR", rightLeg, new Vector3(0, -0.45f, 0.02f), new Vector3(0.1f, 0.12f, 0.14f), bootMat);
        
        // Boot accents
        CreatePart("BootAccentL", leftLeg, new Vector3(0, -0.4f, 0.02f), new Vector3(0.11f, 0.03f, 0.15f), secondaryMat);
        CreatePart("BootAccentR", rightLeg, new Vector3(0, -0.4f, 0.02f), new Vector3(0.11f, 0.03f, 0.15f), secondaryMat);
        
        // === FLOATING ENERGY ORB (AI essence) ===
        energyOrb = CreatePart("EnergyOrb", playerModel, new Vector3(0.4f, 1.6f, 0.2f), 
            new Vector3(0.15f, 0.15f, 0.15f), glowMat, PrimitiveType.Sphere).transform;
        
        // Add glow light
        GameObject glowObj = new GameObject("EllysaGlow");
        glowObj.transform.SetParent(playerModel);
        glowObj.transform.localPosition = new Vector3(0, 1.1f, 0.2f);
        ellysaGlow = glowObj.AddComponent<Light>();
        ellysaGlow.type = LightType.Point;
        ellysaGlow.color = glowColor;
        ellysaGlow.intensity = 0.5f;
        ellysaGlow.range = 3f;
        
        Debug.Log("💖 Ellysa model created!");
    }
    
    Material CreateMat(Color color, float gloss = 0.2f)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", gloss);
        mat.SetFloat("_Metallic", 0f);
        return mat;
    }
    
    Material CreateEmissiveMat(Color color, float intensity = 1f)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * intensity);
        mat.SetFloat("_Glossiness", 0.8f);
        return mat;
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, PrimitiveType type = PrimitiveType.Cube)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.identity;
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
        animationTime += Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleCursor();
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            return;
        }
        
        if (Input.GetKeyDown(emoteKey))
            TriggerEmote();
        
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleCameraInput();
            HandleMovement();
        }
        
        CheckSwimming();
        CheckInteraction();
        AnimateEllysa();
    }
    
    void LateUpdate()
    {
        UpdateCameraPosition(false);
    }
    
    void HandleCameraInput()
    {
        float mouseX = 0f;
        float mouseY = 0f;
        
        try
        {
            mouseX = Input.GetAxis("Mouse X");
            mouseY = Input.GetAxis("Mouse Y");
        }
        catch (System.ArgumentException)
        {
            if (inputInitialized)
            {
                Vector3 delta = Input.mousePosition - lastMousePosition;
                mouseX = delta.x * 0.1f;
                mouseY = delta.y * 0.1f;
            }
        }
        
        lastMousePosition = Input.mousePosition;
        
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
            
            // Update walk cycle
            walkCycle += Time.deltaTime * (isRunning ? 14f : 8f);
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
    
    void CheckInteraction()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRadius);
        nearestInteractable = null;
        canInteract = false;
        
        foreach (var col in colliders)
        {
            if (col.CompareTag("Interactable"))
            {
                nearestInteractable = col.gameObject;
                canInteract = true;
                break;
            }
        }
        
        if (canInteract && Input.GetKeyDown(interactKey))
        {
            Interact();
        }
    }
    
    void Interact()
    {
        if (nearestInteractable == null) return;
        
        // Trigger interaction animation
        emoteTimer = 1f;
        currentEmote = 1;
        
        Debug.Log($"💖 Ellysa interagiu com: {nearestInteractable.name}");
    }
    
    void TriggerEmote()
    {
        currentEmote = Random.Range(1, 5);
        emoteTimer = 2f;
        Debug.Log($"💖 Ellysa: Emote {currentEmote}!");
    }
    
    void AnimateEllysa()
    {
        if (playerModel == null) return;
        
        // Breathing animation
        float breath = Mathf.Sin(animationTime * breathingSpeed) * breathingAmount;
        
        // Blink animation
        UpdateBlinking();
        
        // Movement state
        bool isMoving = currentSpeed > 0.5f;
        bool isRunning = currentSpeed > walkSpeed + 1f;
        
        // === BODY ANIMATION ===
        if (body != null)
        {
            Vector3 bodyPos = new Vector3(0, 1.05f + breath, 0);
            
            if (isMoving && isGrounded)
            {
                // Slight forward lean when moving
                float lean = isRunning ? 8f : 4f;
                body.localRotation = Quaternion.Euler(lean, 0, Mathf.Sin(walkCycle) * 2f);
                bodyPos.y += Mathf.Abs(Mathf.Sin(walkCycle * 2f)) * 0.02f;
            }
            else
            {
                body.localRotation = Quaternion.Lerp(body.localRotation, Quaternion.identity, Time.deltaTime * 5f);
            }
            
            body.localPosition = bodyPos;
        }
        
        // === HEAD ANIMATION ===
        if (head != null)
        {
            Vector3 headPos = new Vector3(0, 1.72f + breath * 0.5f, 0);
            
            // Idle head movement
            if (!isMoving)
            {
                idleTimer += Time.deltaTime;
                float idleLook = Mathf.Sin(idleTimer * 0.5f) * 5f;
                head.localRotation = Quaternion.Euler(0, idleLook, Mathf.Sin(idleTimer * 0.3f) * 2f);
            }
            else
            {
                head.localRotation = Quaternion.Lerp(head.localRotation, Quaternion.identity, Time.deltaTime * 3f);
            }
            
            head.localPosition = headPos;
        }
        
        // === ARM ANIMATION ===
        if (leftArm != null && rightArm != null)
        {
            if (isMoving && isGrounded)
            {
                // Arm swing while walking
                float swingAmount = isRunning ? 35f : 20f;
                armSwing = Mathf.Sin(walkCycle) * swingAmount;
                
                leftArm.localRotation = Quaternion.Euler(armSwing, 0, 0);
                rightArm.localRotation = Quaternion.Euler(-armSwing, 0, 0);
            }
            else if (emoteTimer > 0)
            {
                // Emote animations
                AnimateEmote();
            }
            else
            {
                // Idle arm position
                leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation, Quaternion.Euler(5, 0, 5), Time.deltaTime * 3f);
                rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation, Quaternion.Euler(5, 0, -5), Time.deltaTime * 3f);
            }
        }
        
        // === LEG ANIMATION ===
        if (leftLeg != null && rightLeg != null)
        {
            if (isMoving && isGrounded)
            {
                float swingAmount = isRunning ? 40f : 25f;
                legSwing = Mathf.Sin(walkCycle) * swingAmount;
                
                leftLeg.localRotation = Quaternion.Euler(-legSwing, 0, 0);
                rightLeg.localRotation = Quaternion.Euler(legSwing, 0, 0);
            }
            else
            {
                leftLeg.localRotation = Quaternion.Lerp(leftLeg.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                rightLeg.localRotation = Quaternion.Lerp(rightLeg.localRotation, Quaternion.identity, Time.deltaTime * 5f);
            }
        }
        
        // === SKIRT ANIMATION ===
        if (skirt != null)
        {
            if (isMoving)
            {
                float skirtSway = Mathf.Sin(walkCycle * 2f) * 3f;
                skirt.localRotation = Quaternion.Euler(skirtSway, 0, Mathf.Sin(walkCycle) * 2f);
            }
            else
            {
                skirt.localRotation = Quaternion.Lerp(skirt.localRotation, Quaternion.identity, Time.deltaTime * 3f);
            }
        }
        
        // === HAIR ANIMATION ===
        AnimateHair(isMoving, isRunning);
        
        // === ENERGY ORB ===
        if (energyOrb != null)
        {
            float orbFloat = Mathf.Sin(animationTime * 2f) * 0.1f;
            float orbCircle = animationTime * 1.5f;
            energyOrb.localPosition = new Vector3(
                0.4f + Mathf.Cos(orbCircle) * 0.1f,
                1.6f + orbFloat,
                0.2f + Mathf.Sin(orbCircle) * 0.1f
            );
            energyOrb.localScale = Vector3.one * (0.15f + Mathf.Sin(animationTime * 3f) * 0.02f);
        }
        
        // === GLOW LIGHT ===
        if (ellysaGlow != null)
        {
            ellysaGlow.intensity = 0.5f + Mathf.Sin(animationTime * 2f) * 0.2f;
        }
        
        // === SWIMMING ===
        if (isSwimming)
        {
            playerModel.localRotation = Quaternion.Euler(30, 0, Mathf.Sin(animationTime * 3f) * 10f);
        }
        else if (!isMoving)
        {
            playerModel.localRotation = Quaternion.Lerp(playerModel.localRotation, Quaternion.identity, Time.deltaTime * 3f);
        }
        
        // Update emote timer
        if (emoteTimer > 0)
            emoteTimer -= Time.deltaTime;
    }
    
    void UpdateBlinking()
    {
        if (Time.time >= nextBlinkTime && !isBlinking)
        {
            isBlinking = true;
            blinkProgress = 0f;
        }
        
        if (isBlinking)
        {
            blinkProgress += Time.deltaTime * 10f;
            
            float blinkAmount = 0f;
            if (blinkProgress < 0.5f)
                blinkAmount = blinkProgress * 2f; // Closing
            else if (blinkProgress < 1f)
                blinkAmount = (1f - blinkProgress) * 2f; // Opening
            else
            {
                isBlinking = false;
                nextBlinkTime = Time.time + Random.Range(2f, 5f);
            }
            
            if (leftEyelid != null && rightEyelid != null)
            {
                float eyelidY = 0.08f - blinkAmount * 0.06f;
                float eyelidScale = 0.02f + blinkAmount * 0.08f;
                
                leftEyelid.localPosition = new Vector3(-0.08f, eyelidY, 0.155f);
                rightEyelid.localPosition = new Vector3(0.08f, eyelidY, 0.155f);
                leftEyelid.localScale = new Vector3(0.09f, eyelidScale, 0.04f);
                rightEyelid.localScale = new Vector3(0.09f, eyelidScale, 0.04f);
            }
        }
    }
    
    void AnimateHair(bool isMoving, bool isRunning)
    {
        float swayMultiplier = isMoving ? (isRunning ? 2f : 1.5f) : 1f;
        float windEffect = Mathf.Sin(animationTime * hairSwaySpeed) * hairSwayAmount * swayMultiplier;
        
        if (hairBack != null)
        {
            hairBack.localRotation = Quaternion.Euler(windEffect, Mathf.Sin(animationTime * 0.7f) * 3f, 0);
        }
        
        if (hairLeft != null)
        {
            hairLeft.localRotation = Quaternion.Euler(0, 0, windEffect * 0.5f + 5f);
        }
        
        if (hairRight != null)
        {
            hairRight.localRotation = Quaternion.Euler(0, 0, -windEffect * 0.5f - 5f);
        }
    }
    
    void AnimateEmote()
    {
        float t = Mathf.Sin(emoteTimer * Mathf.PI);
        
        switch (currentEmote)
        {
            case 1: // Wave
                rightArm.localRotation = Quaternion.Euler(-120 * t, 0, -30 * t);
                if (rightArm.childCount > 0)
                    rightArm.GetChild(0).localRotation = Quaternion.Euler(0, 0, Mathf.Sin(animationTime * 15f) * 20f * t);
                break;
                
            case 2: // Happy jump
                if (t > 0.5f)
                {
                    leftArm.localRotation = Quaternion.Euler(-150 * t, 0, 30);
                    rightArm.localRotation = Quaternion.Euler(-150 * t, 0, -30);
                }
                break;
                
            case 3: // Think
                rightArm.localRotation = Quaternion.Euler(-90 * t, 45 * t, 0);
                if (head != null)
                    head.localRotation = Quaternion.Euler(10 * t, 15 * t, 5 * t);
                break;
                
            case 4: // Greeting bow
                if (body != null)
                    body.localRotation = Quaternion.Euler(25 * t, 0, 0);
                leftArm.localRotation = Quaternion.Euler(20 * t, 0, 15);
                rightArm.localRotation = Quaternion.Euler(20 * t, 0, -15);
                break;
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
        
        // Status box
        GUI.color = new Color(1f, 0.08f, 0.58f, 0.3f);
        GUI.Box(new Rect(8, 8, 180, 35), "");
        GUI.color = Color.white;
        
        style.normal.textColor = new Color(1f, 0.5f, 0.8f);
        GUI.Label(new Rect(15, 12, 200, 30), "💖 Ellysa", style);
        
        style.fontSize = 12;
        style.normal.textColor = Color.white;
        
        string status = isSwimming ? " 💧 Nadando" : (currentSpeed > walkSpeed + 1 ? " 💨 Correndo" : (currentSpeed > 0.5f ? " 🚶 Andando" : ""));
        GUI.Label(new Rect(75, 14, 150, 30), status, style);
        
        // Controls
        style.fontSize = 11;
        style.fontStyle = FontStyle.Normal;
        style.normal.textColor = new Color(1, 1, 1, 0.8f);
        
        GUI.color = new Color(0, 0, 0, 0.4f);
        GUI.Box(new Rect(8, Screen.height - 65, 220, 58), "");
        GUI.color = Color.white;
        
        GUI.Label(new Rect(15, Screen.height - 60, 220, 60),
            "WASD - Mover | Shift - Correr\nSpace - Pular | Q - Emote\nE - Interagir | TAB - Cursor | ESC - Menu", style);
        
        // Interaction prompt
        if (canInteract)
        {
            GUI.color = new Color(1f, 0.4f, 0.8f, 0.8f);
            GUI.Box(new Rect(Screen.width / 2 - 60, Screen.height / 2 + 50, 120, 30), "");
            GUI.color = Color.white;
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 14;
            GUI.Label(new Rect(Screen.width / 2 - 60, Screen.height / 2 + 55, 120, 25), "[E] Interagir", style);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.08f, 0.58f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
