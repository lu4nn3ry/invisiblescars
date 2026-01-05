using UnityEngine;
using System.Collections.Generic;
using ProceduralWorld.NPCs;
using InvisibleScars.NPCs;
using InvisibleScars.UI;
using InvisibleScars.Inventory;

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
    
    [Header("Ellysa Visual - Based on ellysa.png")]
    public Color primaryColor = new Color(0.85f, 0.6f, 0.85f);     // Lilac/Lavender dress
    public Color secondaryColor = new Color(0.95f, 0.85f, 0.95f);  // Light lavender accents
    public Color hairColor = new Color(0.9f, 0.7f, 0.85f);         // Pink-Lilac hair
    public Color hairHighlight = new Color(1f, 0.85f, 0.95f);      // Hair highlights
    public Color skinColor = new Color(1f, 0.94f, 0.92f);          // Fair anime skin
    public Color eyeColor = new Color(0.7f, 0.3f, 0.7f);           // Purple/Violet eyes
    public Color glowColor = new Color(0.9f, 0.6f, 0.9f);          // Soft glow
    public Color ribbonColor = new Color(0.85f, 0.4f, 0.7f);       // Pink ribbon
    public bool createDefaultModel = true;
    
    [Header("3D Model Settings")]
    public string gltfModelPath = "Characters/Ellysa3D/scene";     // Path to GLTF model in Resources
    public bool useGLTFModel = true;                                // Try to load GLTF model first
    public GameObject externalModel;                                // Drag prefab here if available
    
    [Header("Animation Settings")]
    public float breathingSpeed = 2f;
    public float breathingAmount = 0.02f;
    public float blinkInterval = 3.5f;
    public float hairSwaySpeed = 2f;
    public float hairSwayAmount = 5f;
    
    [Header("Interaction")]
    public float interactionRadius = 3f;
    public float collectRadius = 2f;
    public KeyCode interactKey = KeyCode.E;
    public KeyCode emoteKey = KeyCode.Q;
    
    [Header("Player Stats")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    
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
    private NPCController nearestNPC;
    private NPCShopkeeper nearestShopkeeper;
    
    // Inventory
    private int resourceCount = 0;
    private int ammoCount = 0;
    
    // Weapon
    private WeaponController weapon;
    
    // Mobile touch controls
    private OptimizedMobileTouchControls touchControls;
    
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
        
        // Add weapon
        weapon = gameObject.AddComponent<WeaponController>();
        
        // Setup mobile touch controls
        SetupTouchControls();
    }
    
    void SetupTouchControls()
    {
        // Check if on mobile or editor testing
        bool isMobile = Application.platform == RuntimePlatform.Android ||
                       Application.platform == RuntimePlatform.IPhonePlayer;
        
        if (isMobile || Application.isEditor)
        {
            touchControls = FindObjectOfType<OptimizedMobileTouchControls>();
            if (touchControls == null)
            {
                GameObject touchObj = new GameObject("OptimizedMobileTouchControls");
                touchControls = touchObj.AddComponent<OptimizedMobileTouchControls>();
                touchControls.showOnDesktop = false; // Only show on mobile by default
            }
            
            // On mobile, unlock cursor
            if (isMobile)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = false;
            }
        }
    }
    
    void CreateEllysaModel()
    {
        // Try to load external/prefab model first
        if (externalModel != null)
        {
            GameObject model = Instantiate(externalModel, transform);
            model.name = "EllysaModel";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            playerModel = model.transform;
            SetupLoadedModel();
            Debug.Log("💖 Ellysa loaded from external prefab!");
            return;
        }
        
        // Try to load GLTF model from Resources
        if (useGLTFModel)
        {
            GameObject gltfPrefab = Resources.Load<GameObject>(gltfModelPath);
            if (gltfPrefab != null)
            {
                GameObject model = Instantiate(gltfPrefab, transform);
                model.name = "EllysaModel";
                model.transform.localPosition = new Vector3(0, 0, 0);
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one * 1f; // Adjust scale as needed
                playerModel = model.transform;
                SetupLoadedModel();
                Debug.Log("💖 Ellysa loaded from GLTF model!");
                return;
            }
            else
            {
                Debug.LogWarning("GLTF model not found at: " + gltfModelPath + ", falling back to procedural model");
            }
        }
        
        // Fallback to procedural model
        CreateProceduralModel();
    }
    
    void SetupLoadedModel()
    {
        // Find body parts in loaded model for animation
        head = playerModel.Find("Head") ?? playerModel.Find("head") ?? FindDeepChild(playerModel, "Head");
        body = playerModel.Find("Body") ?? playerModel.Find("body") ?? FindDeepChild(playerModel, "Body");
        
        // Find hair parts
        hairBack = FindDeepChild(playerModel, "Back_Hair") ?? FindDeepChild(playerModel, "Hair");
        hairLeft = FindDeepChild(playerModel, "HairSideL") ?? FindDeepChild(playerModel, "Front_Hair");
        hairRight = FindDeepChild(playerModel, "HairSideR");
        
        // Add glow light to loaded model
        GameObject glowObj = new GameObject("EllysaGlow");
        glowObj.transform.SetParent(playerModel);
        glowObj.transform.localPosition = new Vector3(0, 1.1f, 0.2f);
        ellysaGlow = glowObj.AddComponent<Light>();
        ellysaGlow.type = LightType.Point;
        ellysaGlow.color = glowColor;
        ellysaGlow.intensity = 0.5f;
        ellysaGlow.range = 3f;
        
        Debug.Log("💖 Model setup complete - head: " + (head != null) + ", body: " + (body != null));
    }
    
    Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name.Contains(name))
                return child;
            Transform found = FindDeepChild(child, name);
            if (found != null)
                return found;
        }
        return null;
    }
    
    void CreateProceduralModel()
    {
        playerModel = new GameObject("EllysaModel").transform;
        playerModel.SetParent(transform);
        playerModel.localPosition = Vector3.zero;
        
        // Materials - Visual Novel Style (based on ellysa.png)
        Material primaryMat = CreateMat(primaryColor, 0.7f);           // Dress
        Material secondaryMat = CreateMat(secondaryColor, 0.6f);       // Accents
        Material skinMat = CreateMat(skinColor, 0.4f);                 // Anime skin
        Material hairMat = CreateMat(hairColor, 0.5f);                 // Main hair
        Material hairHighlightMat = CreateMat(hairHighlight, 0.6f);    // Hair highlights
        Material eyeMat = CreateEmissiveMat(eyeColor, 0.8f);           // Expressive eyes
        Material whiteMat = CreateMat(Color.white, 0.95f);             // Eye whites
        Material glowMat = CreateEmissiveMat(glowColor, 1.5f);         // Soft glow
        Material darkMat = CreateMat(new Color(0.12f, 0.08f, 0.15f), 0.3f);
        Material ribbonMat = CreateMat(ribbonColor, 0.6f);             // Hair ribbon
        
        // === BODY === (Elegant dress style like VN character)
        body = CreatePart("Body", playerModel, new Vector3(0, 1.05f, 0), new Vector3(0.48f, 0.62f, 0.28f), primaryMat).transform;
        CreatePart("BodyAccent", body, new Vector3(0, 0.05f, 0.15f), new Vector3(0.32f, 0.45f, 0.02f), secondaryMat);
        CreatePart("CollarFront", body, new Vector3(0, 0.35f, 0.08f), new Vector3(0.35f, 0.08f, 0.15f), secondaryMat);
        CreatePart("CollarBack", body, new Vector3(0, 0.35f, -0.08f), new Vector3(0.42f, 0.06f, 0.12f), primaryMat);
        
        // Neckline decoration
        CreatePart("NeckRibbon", body, new Vector3(0, 0.32f, 0.14f), new Vector3(0.08f, 0.06f, 0.04f), ribbonMat);
        CreatePart("NeckRibbonL", body, new Vector3(-0.06f, 0.28f, 0.13f), new Vector3(0.05f, 0.1f, 0.03f), ribbonMat);
        CreatePart("NeckRibbonR", body, new Vector3(0.06f, 0.28f, 0.13f), new Vector3(0.05f, 0.1f, 0.03f), ribbonMat);
        
        // Subtle brooch/gem
        CreatePart("Brooch", body, new Vector3(0, 0.32f, 0.155f), new Vector3(0.04f, 0.04f, 0.02f), glowMat);
        
        // === SKIRT === (Flowy elegant skirt)
        skirt = CreatePart("Skirt", playerModel, new Vector3(0, 0.58f, 0), new Vector3(0.58f, 0.38f, 0.45f), primaryMat).transform;
        CreatePart("SkirtFrill1", skirt, new Vector3(0, -0.12f, 0), new Vector3(0.62f, 0.08f, 0.48f), secondaryMat);
        CreatePart("SkirtFrill2", skirt, new Vector3(0, -0.18f, 0), new Vector3(0.65f, 0.06f, 0.5f), secondaryMat);
        CreatePart("SkirtInner", skirt, new Vector3(0, -0.02f, 0), new Vector3(0.52f, 0.22f, 0.38f), darkMat);
        
        // === HEAD === (Anime proportions - slightly larger head)
        head = CreatePart("Head", playerModel, new Vector3(0, 1.74f, 0), new Vector3(0.38f, 0.42f, 0.30f), skinMat).transform;
        
        // Face plate (smooth anime face base)
        CreatePart("FacePlate", head, new Vector3(0, 0, 0.13f), new Vector3(0.36f, 0.40f, 0.08f), skinMat);
        
        // Face structure (softer, more anime-like)
        CreatePart("Forehead", head, new Vector3(0, 0.14f, 0.17f), new Vector3(0.32f, 0.1f, 0.05f), skinMat);
        CreatePart("Chin", head, new Vector3(0, -0.19f, 0.15f), new Vector3(0.12f, 0.07f, 0.07f), skinMat);
        CreatePart("Jaw", head, new Vector3(0, -0.12f, 0.1f), new Vector3(0.28f, 0.1f, 0.15f), skinMat);
        
        // Ears
        Material earMat = CreateMat(new Color(skinColor.r * 0.95f, skinColor.g * 0.9f, skinColor.b * 0.9f), 0.3f);
        CreatePart("EarL", head, new Vector3(-0.19f, 0.02f, 0), new Vector3(0.04f, 0.1f, 0.06f), earMat);
        CreatePart("EarR", head, new Vector3(0.19f, 0.02f, 0), new Vector3(0.04f, 0.1f, 0.06f), earMat);
        CreatePart("EarLobeL", head, new Vector3(-0.19f, -0.03f, 0.01f), new Vector3(0.03f, 0.04f, 0.04f), earMat);
        CreatePart("EarLobeR", head, new Vector3(0.19f, -0.03f, 0.01f), new Vector3(0.03f, 0.04f, 0.04f), earMat);
        
        // Earrings (glowing)
        CreatePart("EarringL", head, new Vector3(-0.20f, -0.05f, 0.01f), new Vector3(0.025f, 0.025f, 0.025f), glowMat);
        CreatePart("EarringR", head, new Vector3(0.20f, -0.05f, 0.01f), new Vector3(0.025f, 0.025f, 0.025f), glowMat);
        
        // Nose (mais à frente)
        CreatePart("NoseBridge", head, new Vector3(0, 0.02f, 0.19f), new Vector3(0.035f, 0.08f, 0.04f), skinMat);
        CreatePart("NoseTip", head, new Vector3(0, -0.03f, 0.21f), new Vector3(0.05f, 0.045f, 0.04f), skinMat);
        CreatePart("NostrilL", head, new Vector3(-0.018f, -0.045f, 0.20f), new Vector3(0.022f, 0.018f, 0.02f), 
            CreateMat(skinColor * 0.85f, 0.2f));
        CreatePart("NostrilR", head, new Vector3(0.018f, -0.045f, 0.20f), new Vector3(0.022f, 0.018f, 0.02f), 
            CreateMat(skinColor * 0.85f, 0.2f));
        
        // Cheeks (anime style blush - cute pink)
        Material blushMat = CreateMat(new Color(1f, 0.75f, 0.8f), 0.25f);
        CreatePart("CheekL", head, new Vector3(-0.11f, -0.03f, 0.16f), new Vector3(0.1f, 0.07f, 0.04f), blushMat);
        CreatePart("CheekR", head, new Vector3(0.11f, -0.03f, 0.16f), new Vector3(0.1f, 0.07f, 0.04f), blushMat);
        
        // Mouth area
        CreatePart("PhiltrumArea", head, new Vector3(0, -0.065f, 0.19f), new Vector3(0.04f, 0.03f, 0.02f), skinMat);
        
        // Lips (soft pink, anime style - small and cute)
        Material lipMat = CreateMat(new Color(1f, 0.65f, 0.72f), 0.5f);
        CreatePart("UpperLip", head, new Vector3(0, -0.085f, 0.198f), new Vector3(0.065f, 0.018f, 0.025f), lipMat);
        CreatePart("LowerLip", head, new Vector3(0, -0.102f, 0.195f), new Vector3(0.06f, 0.02f, 0.025f), lipMat);
        CreatePart("LipCornerL", head, new Vector3(-0.032f, -0.093f, 0.19f), new Vector3(0.015f, 0.012f, 0.015f), lipMat);
        CreatePart("LipCornerR", head, new Vector3(0.032f, -0.093f, 0.19f), new Vector3(0.015f, 0.012f, 0.015f), lipMat);
        
        // Mouth line (subtle smile)
        CreatePart("MouthLine", head, new Vector3(0, -0.093f, 0.20f), new Vector3(0.045f, 0.003f, 0.008f), 
            CreateMat(new Color(0.85f, 0.5f, 0.6f), 0.3f));
        
        // === EYEBROWS === (mais à frente)
        Material browMat = CreateMat(hairColor * 0.7f, 0.3f);
        CreatePart("EyebrowL", head, new Vector3(-0.08f, 0.10f, 0.185f), new Vector3(0.075f, 0.018f, 0.025f), browMat);
        CreatePart("EyebrowR", head, new Vector3(0.08f, 0.10f, 0.185f), new Vector3(0.075f, 0.018f, 0.025f), browMat);
        CreatePart("EyebrowInnerL", head, new Vector3(-0.05f, 0.098f, 0.188f), new Vector3(0.028f, 0.015f, 0.018f), browMat);
        CreatePart("EyebrowInnerR", head, new Vector3(0.05f, 0.098f, 0.188f), new Vector3(0.028f, 0.015f, 0.018f), browMat);
        CreatePart("EyebrowOuterL", head, new Vector3(-0.115f, 0.095f, 0.18f), new Vector3(0.025f, 0.012f, 0.018f), browMat);
        CreatePart("EyebrowOuterR", head, new Vector3(0.115f, 0.095f, 0.18f), new Vector3(0.025f, 0.012f, 0.018f), browMat);
        
        // === EYES === (Large expressive anime eyes - signature VN style)
        // Eye sockets (subtle depth for 3D effect)
        CreatePart("EyeSocketL", head, new Vector3(-0.085f, 0.035f, 0.155f), new Vector3(0.13f, 0.14f, 0.04f), 
            CreateMat(skinColor * 0.94f, 0.2f));
        CreatePart("EyeSocketR", head, new Vector3(0.085f, 0.035f, 0.155f), new Vector3(0.13f, 0.14f, 0.04f), 
            CreateMat(skinColor * 0.94f, 0.2f));
        
        // Eye whites (larger for anime look)
        CreatePart("EyeWhiteL", head, new Vector3(-0.085f, 0.035f, 0.18f), new Vector3(0.11f, 0.13f, 0.04f), whiteMat);
        CreatePart("EyeWhiteR", head, new Vector3(0.085f, 0.035f, 0.18f), new Vector3(0.11f, 0.13f, 0.04f), whiteMat);
        
        // Irises (large purple/violet - like ellysa.png)
        leftEye = CreatePart("EyeL", head, new Vector3(-0.085f, 0.035f, 0.20f), new Vector3(0.08f, 0.10f, 0.03f), eyeMat).transform;
        rightEye = CreatePart("EyeR", head, new Vector3(0.085f, 0.035f, 0.20f), new Vector3(0.08f, 0.10f, 0.03f), eyeMat).transform;
        
        // Iris gradient effect (lighter ring inside)
        CreatePart("IrisRingL", leftEye, new Vector3(0, 0, 0.008f), new Vector3(0.8f, 0.8f, 0.5f), 
            CreateEmissiveMat(eyeColor * 1.4f, 0.6f));
        CreatePart("IrisRingR", rightEye, new Vector3(0, 0, 0.008f), new Vector3(0.8f, 0.8f, 0.5f), 
            CreateEmissiveMat(eyeColor * 1.4f, 0.6f));
        
        // Inner iris detail (lighter purple)
        CreatePart("IrisInnerL", leftEye, new Vector3(0, 0.01f, 0.01f), new Vector3(0.5f, 0.5f, 0.4f), 
            CreateEmissiveMat(new Color(0.85f, 0.6f, 0.85f), 0.5f));
        CreatePart("IrisInnerR", rightEye, new Vector3(0, 0.01f, 0.01f), new Vector3(0.5f, 0.5f, 0.4f), 
            CreateEmissiveMat(new Color(0.85f, 0.6f, 0.85f), 0.5f));
        
        // Pupils (smaller for anime look)
        CreatePart("PupilL", leftEye, new Vector3(0, 0, 0.015f), new Vector3(0.35f, 0.4f, 0.5f), darkMat);
        CreatePart("PupilR", rightEye, new Vector3(0, 0, 0.015f), new Vector3(0.35f, 0.4f, 0.5f), darkMat);
        
        // Eye highlights (multiple for sparkly anime effect)
        CreatePart("HighlightL1", leftEye, new Vector3(0.015f, 0.025f, 0.02f), new Vector3(0.32f, 0.32f, 0.2f), whiteMat);
        CreatePart("HighlightR1", rightEye, new Vector3(0.015f, 0.025f, 0.02f), new Vector3(0.32f, 0.32f, 0.2f), whiteMat);
        CreatePart("HighlightL2", leftEye, new Vector3(-0.012f, -0.015f, 0.02f), new Vector3(0.18f, 0.18f, 0.15f), whiteMat);
        CreatePart("HighlightR2", rightEye, new Vector3(-0.012f, -0.015f, 0.02f), new Vector3(0.18f, 0.18f, 0.15f), whiteMat);
        CreatePart("HighlightL3", leftEye, new Vector3(-0.02f, 0.01f, 0.02f), new Vector3(0.1f, 0.1f, 0.1f), whiteMat);
        CreatePart("HighlightR3", rightEye, new Vector3(-0.02f, 0.01f, 0.02f), new Vector3(0.1f, 0.1f, 0.1f), whiteMat);
        
        // Eyelids (mais à frente)
        leftEyelid = CreatePart("EyelidL", head, new Vector3(-0.08f, 0.085f, 0.19f), new Vector3(0.10f, 0.025f, 0.05f), skinMat).transform;
        rightEyelid = CreatePart("EyelidR", head, new Vector3(0.08f, 0.085f, 0.19f), new Vector3(0.10f, 0.025f, 0.05f), skinMat).transform;
        
        // Lower eyelids
        CreatePart("LowerEyelidL", head, new Vector3(-0.08f, -0.02f, 0.185f), new Vector3(0.095f, 0.018f, 0.04f), skinMat);
        CreatePart("LowerEyelidR", head, new Vector3(0.08f, -0.02f, 0.185f), new Vector3(0.095f, 0.018f, 0.04f), skinMat);
        
        // Eyelashes (upper - mais visíveis)
        Material lashMat = CreateMat(new Color(0.1f, 0.05f, 0.1f), 0.2f);
        CreatePart("LashUpperL", head, new Vector3(-0.08f, 0.08f, 0.205f), new Vector3(0.095f, 0.015f, 0.02f), lashMat);
        CreatePart("LashUpperR", head, new Vector3(0.08f, 0.08f, 0.205f), new Vector3(0.095f, 0.015f, 0.02f), lashMat);
        
        // Individual upper lash strands (mais visíveis)
        for (int i = 0; i < 5; i++)
        {
            float xOffset = -0.035f + i * 0.0175f;
            float angle = -20f + i * 10f;
            GameObject lashL = CreatePart($"LashStrandL{i}", head, 
                new Vector3(-0.08f + xOffset, 0.085f, 0.21f), new Vector3(0.005f, 0.025f, 0.005f), lashMat);
            lashL.transform.localRotation = Quaternion.Euler(angle, 0, -12);
            
            GameObject lashR = CreatePart($"LashStrandR{i}", head, 
                new Vector3(0.08f - xOffset, 0.085f, 0.21f), new Vector3(0.005f, 0.025f, 0.005f), lashMat);
            lashR.transform.localRotation = Quaternion.Euler(angle, 0, 12);
        }
        
        // Lower lashes (subtle)
        CreatePart("LashLowerL", head, new Vector3(-0.08f, -0.025f, 0.195f), new Vector3(0.07f, 0.01f, 0.012f), lashMat);
        CreatePart("LashLowerR", head, new Vector3(0.08f, -0.025f, 0.195f), new Vector3(0.07f, 0.01f, 0.012f), lashMat);
        
        // Inner eye corners (tear ducts)
        CreatePart("TearDuctL", head, new Vector3(-0.04f, 0.02f, 0.185f), new Vector3(0.018f, 0.022f, 0.018f), 
            CreateMat(new Color(1f, 0.85f, 0.85f), 0.4f));
        CreatePart("TearDuctR", head, new Vector3(0.04f, 0.02f, 0.185f), new Vector3(0.018f, 0.022f, 0.018f), 
            CreateMat(new Color(1f, 0.85f, 0.85f), 0.4f));
        
        // === HAIR === (Long flowing pink-lilac hair like ellysa.png)
        // Main hair volume - bigger and more voluminous
        CreatePart("HairTop", playerModel, new Vector3(0, 1.95f, -0.02f), new Vector3(0.45f, 0.22f, 0.42f), hairMat);
        CreatePart("HairTopHighlight", playerModel, new Vector3(0, 1.97f, 0.02f), new Vector3(0.35f, 0.15f, 0.3f), hairHighlightMat);
        CreatePart("HairMiddle", playerModel, new Vector3(0, 1.85f, -0.06f), new Vector3(0.48f, 0.18f, 0.44f), hairMat);
        
        // Bangs - anime style covering forehead partially
        CreatePart("Bangs", head, new Vector3(0, 0.18f, 0.16f), new Vector3(0.38f, 0.14f, 0.1f), hairMat);
        CreatePart("BangsCenterStrand", head, new Vector3(0, 0.12f, 0.18f), new Vector3(0.08f, 0.18f, 0.05f), hairMat);
        CreatePart("BangsLeft", head, new Vector3(-0.14f, 0.1f, 0.15f), new Vector3(0.12f, 0.18f, 0.07f), hairMat);
        CreatePart("BangsRight", head, new Vector3(0.14f, 0.1f, 0.15f), new Vector3(0.12f, 0.18f, 0.07f), hairMat);
        CreatePart("BangsHighlight", head, new Vector3(0.05f, 0.16f, 0.17f), new Vector3(0.15f, 0.08f, 0.04f), hairHighlightMat);
        
        // Side hair - longer strands framing face
        hairLeft = CreatePart("HairSideL", playerModel, new Vector3(-0.22f, 1.5f, 0.04f), new Vector3(0.1f, 0.6f, 0.12f), hairMat).transform;
        hairRight = CreatePart("HairSideR", playerModel, new Vector3(0.22f, 1.5f, 0.04f), new Vector3(0.1f, 0.6f, 0.12f), hairMat).transform;
        CreatePart("HairSideLTip", hairLeft, new Vector3(0, -0.35f, 0.02f), new Vector3(0.9f, 0.3f, 0.9f), hairMat);
        CreatePart("HairSideRTip", hairRight, new Vector3(0, -0.35f, 0.02f), new Vector3(0.9f, 0.3f, 0.9f), hairMat);
        
        // Back hair (very long, flowing - signature visual novel look)
        hairBack = CreatePart("HairBack", playerModel, new Vector3(0, 1.3f, -0.22f), new Vector3(0.42f, 1.0f, 0.18f), hairMat).transform;
        CreatePart("HairBackLower", hairBack, new Vector3(0, -0.55f, 0.02f), new Vector3(0.95f, 0.4f, 0.9f), hairMat);
        CreatePart("HairBackTip", hairBack, new Vector3(0, -0.8f, 0.04f), new Vector3(0.85f, 0.3f, 0.85f), hairMat);
        CreatePart("HairBackHighlight", hairBack, new Vector3(0.08f, -0.2f, 0.1f), new Vector3(0.25f, 0.5f, 0.05f), hairHighlightMat);
        
        // Hair ribbon/accessory (cute pink ribbon like in VN sprites)
        CreatePart("HairRibbonCenter", playerModel, new Vector3(0, 1.88f, -0.08f), new Vector3(0.1f, 0.08f, 0.06f), ribbonMat);
        CreatePart("HairRibbonL", playerModel, new Vector3(-0.1f, 1.86f, -0.1f), new Vector3(0.12f, 0.06f, 0.04f), ribbonMat);
        CreatePart("HairRibbonR", playerModel, new Vector3(0.1f, 1.86f, -0.1f), new Vector3(0.12f, 0.06f, 0.04f), ribbonMat);
        CreatePart("HairRibbonTailL", playerModel, new Vector3(-0.14f, 1.78f, -0.12f), new Vector3(0.04f, 0.15f, 0.03f), ribbonMat);
        CreatePart("HairRibbonTailR", playerModel, new Vector3(0.14f, 1.78f, -0.12f), new Vector3(0.04f, 0.15f, 0.03f), ribbonMat);
        
        // Small decorative clips (glowing)
        CreatePart("HairClipL", playerModel, new Vector3(-0.2f, 1.82f, 0f), new Vector3(0.06f, 0.06f, 0.03f), glowMat);
        CreatePart("HairClipR", playerModel, new Vector3(0.2f, 1.82f, 0f), new Vector3(0.06f, 0.06f, 0.03f), glowMat);
        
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
        
        // Handle touch controls input
        HandleTouchInput();
        
        // On mobile, always allow movement (no cursor lock)
        bool isMobile = Application.platform == RuntimePlatform.Android ||
                       Application.platform == RuntimePlatform.IPhonePlayer;
        
        if (Cursor.lockState == CursorLockMode.Locked || isMobile)
        {
            HandleCameraInput();
            HandleMovement();
        }
        
        CheckSwimming();
        CheckInteraction();
        CheckCollectibles();
        AnimateEllysa();
    }
    
    void HandleTouchInput()
    {
        if (touchControls == null) return;
        
        // Interact button
        if (touchControls.InteractPressed && canInteract)
        {
            PerformInteraction();
        }
        
        // Inventory button
        if (touchControls.InventoryPressed)
        {
            if (MinecraftInventoryUI.Instance != null)
            {
                MinecraftInventoryUI.Instance.ToggleInventory();
            }
        }
        
        // Attack button
        if (touchControls.AttackPressed)
        {
            if (weapon != null)
            {
                weapon.TryShoot();
            }
        }
        
        // Zoom button (held for continuous zoom)
        if (weapon != null)
        {
            weapon.isZoomedMobile = touchControls.ZoomHeld;
        }
        
        // Reload button
        if (touchControls.ReloadPressed)
        {
            if (weapon != null)
            {
                weapon.Reload();
            }
        }
    }
    
    void PerformInteraction()
    {
        if (nearestShopkeeper != null)
        {
            // Open shop UI
            if (ShopUI.Instance != null)
            {
                ShopUI.Instance.OpenShop(nearestShopkeeper);
            }
        }
        else if (nearestNPC != null)
        {
            // Talk to NPC
            Debug.Log($"Talking to {nearestNPC.name}");
        }
        else if (nearestInteractable != null)
        {
            // Try to pickup loot
            var loot = nearestInteractable.GetComponent<LootPickup>();
            if (loot != null)
            {
                loot.TryPickup();
            }
        }
    }
    
    void LateUpdate()
    {
        UpdateCameraPosition(false);
    }
    
    void HandleCameraInput()
    {
        float mouseX = 0f;
        float mouseY = 0f;
        
        // Mobile touch controls take priority
        if (touchControls != null && touchControls.LookInput.magnitude > 0.01f)
        {
            mouseX = touchControls.LookInput.x * 2f;
            mouseY = touchControls.LookInput.y * 2f;
        }
        else
        {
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
        }
        
        lastMousePosition = Input.mousePosition;
        
        // Controle de câmera - Mouse + Teclado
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
        
        // Mobile touch controls take priority
        if (touchControls != null && touchControls.MoveInput.magnitude > 0.1f)
        {
            horizontal = touchControls.MoveInput.x;
            vertical = touchControls.MoveInput.y;
        }
        else
        {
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
        }
        
        Vector3 inputDir = new Vector3(horizontal, 0, vertical).normalized;
        
        if (inputDir.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + cameraRotY;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            // Check sprint from touch or keyboard
            bool isRunning = Input.GetKey(runKey) || (touchControls != null && touchControls.SprintHeld);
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
        
        // Jump (keyboard or touch)
        bool jumpInput = Input.GetKeyDown(jumpKey) || (touchControls != null && touchControls.JumpPressed);
        if (jumpInput && isGrounded && !isSwimming)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        
        // Swimming
        bool jumpHeld = Input.GetKey(jumpKey) || (touchControls != null && touchControls.JumpPressed);
        bool crouchInput = Input.GetKey(KeyCode.LeftControl) || (touchControls != null && touchControls.CrouchPressed);
        
        if (isSwimming)
        {
            if (jumpHeld)
                velocity.y = swimSpeed;
            else if (crouchInput)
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
        nearestNPC = null;
        nearestShopkeeper = null;
        canInteract = false;
        
        // Verifica NPCs de loja próximos (prioridade)
        if (NPCShopSpawner.Instance != null)
        {
            nearestShopkeeper = NPCShopSpawner.Instance.GetNearestNPC(transform.position, interactionRadius);
            if (nearestShopkeeper != null)
            {
                canInteract = true;
            }
        }
        
        // Verifica NPCs genéricos
        if (nearestShopkeeper == null && NPCGenerator.Instance != null)
        {
            nearestNPC = NPCGenerator.Instance.GetNearestNPC(transform.position, interactionRadius);
            if (nearestNPC != null)
            {
                canInteract = true;
            }
        }

        foreach (var col in colliders)
        {
            // Verifica se é NPC ou tem tag Interactable
            if (col.GetComponent<NPCShopkeeper>() != null || 
                (col.gameObject.tag != "Untagged" && col.CompareTag("Interactable")))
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
        // Prioridade para NPCs de loja
        if (nearestShopkeeper != null)
        {
            InteractWithShopkeeper(nearestShopkeeper);
            return;
        }
        
        // Depois NPCs genéricos
        if (nearestNPC != null)
        {
            InteractWithNPC(nearestNPC);
            return;
        }
        
        if (nearestInteractable == null) return;
        
        // Trigger interaction animation
        emoteTimer = 1f;
        currentEmote = 1;
        
        Debug.Log($"💖 Ellysa interagiu com: {nearestInteractable.name}");
    }
    
    void InteractWithShopkeeper(NPCShopkeeper shopkeeper)
    {
        // Abre a UI de loja
        shopkeeper.Interact();
        
        if (ShopUI.Instance != null)
        {
            ShopUI.Instance.OpenShop(shopkeeper);
        }
        
        // Animação de interação
        emoteTimer = 1.5f;
        currentEmote = 2;
        
        Debug.Log($"💖 Ellysa visita a loja de {shopkeeper.npcName}");
    }
    
    void InteractWithNPC(NPCController npc)
    {
        // Inicia interação com o NPC
        npc.StartInteraction(transform);
        
        // Animação de interação
        emoteTimer = 1.5f;
        currentEmote = 2;
        
        // Mostra UI de diálogo
        if (NPCInteractionUI.Instance != null)
        {
            NPCInteractionUI.Instance.StartConversation(npc);
        }
        
        // Log da interação
        Debug.Log($"💖 Ellysa fala com {npc.data.displayName}");
    }
    
    void CheckCollectibles()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, collectRadius);
        
        foreach (var col in colliders)
        {
            // Check for CollectibleItem component directly instead of tag
            CollectibleItem item = col.GetComponent<CollectibleItem>();
            if (item != null)
            {
                CollectItem(item);
            }
        }
    }
    
    void CollectItem(CollectibleItem item)
    {
        switch (item.itemType)
        {
            case CollectibleItem.CollectibleType.Resource:
                resourceCount += item.value;
                break;
            case CollectibleItem.CollectibleType.Ammo:
                ammoCount += item.value;
                if (weapon != null)
                {
                    weapon.currentAmmo = Mathf.Min(weapon.currentAmmo + item.value, weapon.maxAmmo);
                }
                break;
            case CollectibleItem.CollectibleType.Health:
                // Could add health system here
                break;
        }
        
        item.Collect();
        
        // Play collect animation
        emoteTimer = 0.5f;
        currentEmote = 1;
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
                // Posições atualizadas para o novo rosto
                float eyelidY = 0.085f - blinkAmount * 0.07f;
                float eyelidScale = 0.025f + blinkAmount * 0.09f;
                
                leftEyelid.localPosition = new Vector3(-0.08f, eyelidY, 0.19f);
                rightEyelid.localPosition = new Vector3(0.08f, eyelidY, 0.19f);
                leftEyelid.localScale = new Vector3(0.10f, eyelidScale, 0.05f);
                rightEyelid.localScale = new Vector3(0.10f, eyelidScale, 0.05f);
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
        GUI.Box(new Rect(8, Screen.height - 90, 300, 83), "");
        GUI.color = Color.white;
        
        GUI.Label(new Rect(15, Screen.height - 85, 300, 80),
            "WASD - Mover | Shift - Correr\nSpace - Pular | Q - Emote\nE - Interagir | Mouse/Setas - Câmera\nMouse1/RCtrl - Atirar | R - Recarregar\nTAB - Cursor | ESC - Menu", style);
        
        // Health bar
        GUI.color = new Color(0, 0, 0, 0.4f);
        GUI.Box(new Rect(8, 50, 200, 60), "");
        GUI.color = Color.white;
        
        style.fontSize = 14;
        style.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(15, 55, 190, 25), "💖 ELLYSA", style);
        
        // Health bar background
        GUI.color = new Color(0.3f, 0, 0, 0.8f);
        GUI.Box(new Rect(15, 80, 180, 20), "");
        
        // Health bar fill
        float healthPercent = currentHealth / maxHealth;
        GUI.color = healthPercent > 0.5f ? new Color(0.2f, 0.8f, 0.2f) : (healthPercent > 0.25f ? new Color(0.8f, 0.8f, 0.2f) : new Color(0.8f, 0.2f, 0.2f));
        GUI.Box(new Rect(15, 80, 180 * healthPercent, 20), "");
        
        GUI.color = Color.white;
        style.fontSize = 12;
        style.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(15, 80, 180, 20), $"{Mathf.Ceil(currentHealth)}/{maxHealth} HP", style);
        style.alignment = TextAnchor.UpperLeft;
        
        // Inventory display
        GUI.color = new Color(0, 0, 0, 0.4f);
        GUI.Box(new Rect(8, 115, 200, 45), "");
        GUI.color = Color.white;
        
        style.fontSize = 12;
        GUI.Label(new Rect(15, 120, 190, 40),
            $"💎 Recursos: {resourceCount}\n💊 Munição: {ammoCount}", style);
        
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
