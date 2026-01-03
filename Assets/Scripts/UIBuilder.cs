using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;

public class UIBuilder : EditorWindow
{
    private static Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }
        return Color.white; // Default fallback
    }

    [MenuItem("Tools/Build Ren'Py UI")]
    static void Init()
    {
        UIBuilder window = (UIBuilder)GetWindow(typeof(UIBuilder));
        window.Show();
    }

    void OnGUI()
    {
        GUILayout.Label("Ren'Py UI Builder", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Create Game UI in GameScene"))
        {
            CreateGameUI();
        }
        
        if (GUILayout.Button("Create Main Menu UI in MainMenu"))
        {
            CreateMainMenuUI();
        }
        
        EditorGUILayout.HelpBox(
            "This will recreate the original Ren'Py UI layout:\n\n" +
            "Game UI:\n" +
            "- Textbox (1920x278) at bottom\n" +
            "- Namebox (450x54) \n" +
            "- Dialogue text (Jost-Light, size 33)\n" +
            "- Character name (Redressed, size 45)\n" +
            "- Choice buttons\n\n" +
            "Main Menu:\n" +
            "- Background image\n" +
            "- Title (size 75)\n" +
            "- Menu buttons",
            MessageType.Info);
    }

    void CreateGameUI()
    {
        // Find or create GameScene
        UnityEngine.SceneManagement.Scene gameScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName("GameScene");
        if (!gameScene.isLoaded)
        {
            EditorUtility.DisplayDialog("Error", "Please open GameScene first", "OK");
            return;
        }

        // Create Main Camera
        GameObject cameraGO = new GameObject("Main Camera");
        Camera camera = cameraGO.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.orthographic = false;
        camera.tag = "MainCamera";
        cameraGO.AddComponent<AudioListener>();

        // Create Directional Light
        GameObject lightGO = new GameObject("Directional Light");
        Light light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Create EventSystem
        GameObject eventSystemGO = new GameObject("EventSystem");
        eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Create Canvas
        GameObject canvasGO = new GameObject("DialogueCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        
        canvasGO.AddComponent<GraphicRaycaster>();

        // Background Image
        GameObject bgGO = new GameObject("Background");
        bgGO.transform.SetParent(canvasGO.transform, false);
        Image bgImage = bgGO.AddComponent<Image>();
        RectTransform bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgImage.color = Color.black;

        // Textbox (bottom of screen, 278px height)
        GameObject textboxGO = new GameObject("Textbox");
        textboxGO.transform.SetParent(canvasGO.transform, false);
        Image textboxImage = textboxGO.AddComponent<Image>();
        RectTransform textboxRect = textboxGO.GetComponent<RectTransform>();
        textboxRect.anchorMin = new Vector2(0.5f, 0f);
        textboxRect.anchorMax = new Vector2(0.5f, 0f);
        textboxRect.pivot = new Vector2(0.5f, 0f);
        textboxRect.sizeDelta = new Vector2(1920, 278);
        textboxRect.anchoredPosition = Vector2.zero;
        
        // Load textbox sprite
        Sprite textboxSprite = Resources.Load<Sprite>("GUI/textbox");
        if (textboxSprite != null) textboxImage.sprite = textboxSprite;

        // Namebox (inside textbox, position: x=360-250=110, y=15, size: 420x54)
        GameObject nameboxGO = new GameObject("Namebox");
        nameboxGO.transform.SetParent(textboxGO.transform, false);
        Image nameboxImage = nameboxGO.AddComponent<Image>();
        RectTransform nameboxRect = nameboxGO.GetComponent<RectTransform>();
        nameboxRect.anchorMin = new Vector2(0f, 1f);
        nameboxRect.anchorMax = new Vector2(0f, 1f);
        nameboxRect.pivot = new Vector2(0f, 1f);
        nameboxRect.sizeDelta = new Vector2(420, 54);
        nameboxRect.anchoredPosition = new Vector2(110, -15);
        
        Sprite nameboxSprite = Resources.Load<Sprite>("GUI/namebox");
        if (nameboxSprite != null) nameboxImage.sprite = nameboxSprite;

        // Character Name Text (inside namebox)
        GameObject nameTextGO = new GameObject("CharacterName");
        nameTextGO.transform.SetParent(nameboxGO.transform, false);
        TextMeshProUGUI nameText = nameTextGO.AddComponent<TextMeshProUGUI>();
        RectTransform nameTextRect = nameTextGO.GetComponent<RectTransform>();
        nameTextRect.anchorMin = Vector2.zero;
        nameTextRect.anchorMax = Vector2.one;
        nameTextRect.sizeDelta = Vector2.zero;
        nameTextRect.anchoredPosition = Vector2.zero;
        
        nameText.fontSize = 45;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Right;
        nameText.margin = new Vector4(10, 5, 10, 5);
        nameText.text = "Character Name";

        // Dialogue Text (inside textbox, position: x=402, y=75, width=1116)
        GameObject dialogueTextGO = new GameObject("DialogueText");
        dialogueTextGO.transform.SetParent(textboxGO.transform, false);
        TextMeshProUGUI dialogueText = dialogueTextGO.AddComponent<TextMeshProUGUI>();
        RectTransform dialogueRect = dialogueTextGO.GetComponent<RectTransform>();
        dialogueRect.anchorMin = new Vector2(0f, 1f);
        dialogueRect.anchorMax = new Vector2(0f, 1f);
        dialogueRect.pivot = new Vector2(0f, 1f);
        dialogueRect.sizeDelta = new Vector2(1116, 180);
        dialogueRect.anchoredPosition = new Vector2(402, -75 + 17);
        
        dialogueText.fontSize = 33;
        dialogueText.color = Color.white;
        dialogueText.alignment = TextAlignmentOptions.TopLeft;
        dialogueText.text = "Dialogue text will appear here...";

        // Choice Container (above textbox)
        GameObject choiceContainerGO = new GameObject("ChoiceContainer");
        choiceContainerGO.transform.SetParent(canvasGO.transform, false);
        RectTransform choiceRect = choiceContainerGO.GetComponent<RectTransform>();
        choiceRect.anchorMin = new Vector2(0.5f, 0f);
        choiceRect.anchorMax = new Vector2(0.5f, 0f);
        choiceRect.pivot = new Vector2(0.5f, 0f);
        choiceRect.sizeDelta = new Vector2(1000, 300);
        choiceRect.anchoredPosition = new Vector2(0, 300);
        
        VerticalLayoutGroup choiceLayout = choiceContainerGO.AddComponent<VerticalLayoutGroup>();
        choiceLayout.spacing = 10;
        choiceLayout.childAlignment = TextAnchor.MiddleCenter;
        choiceLayout.childControlHeight = false;
        choiceLayout.childControlWidth = false;
        choiceLayout.childForceExpandHeight = false;
        choiceLayout.childForceExpandWidth = false;

        // Create Choice Button Prefab
        CreateChoiceButtonPrefab();

        // Create GameManager GameObject
        GameObject gameManagerGO = new GameObject("GameManager");
        gameManagerGO.AddComponent<GameManager>();
        gameManagerGO.AddComponent<AudioSource>(); // For music

        // Create SaveSystem GameObject
        GameObject saveSystemGO = new GameObject("SaveSystem");
        saveSystemGO.AddComponent<SaveSystem>();

        // Create DialogueManager GameObject
        GameObject dialogueManagerGO = new GameObject("DialogueManager");
        DialogueManager dialogueManager = dialogueManagerGO.AddComponent<DialogueManager>();
        AudioSource musicSource = dialogueManagerGO.AddComponent<AudioSource>(); // For music
        AudioSource sfxSource = dialogueManagerGO.AddComponent<AudioSource>(); // For SFX
        
        // Assign references
        dialogueManager.characterNameText = nameText;
        dialogueManager.dialogueText = dialogueText;
        dialogueManager.backgroundImage = bgImage;
        dialogueManager.choiceContainer = choiceContainerGO.transform;
        dialogueManager.dialogueBox = textboxGO;
        dialogueManager.musicSource = musicSource;
        dialogueManager.sfxSource = sfxSource;

        EditorUtility.SetDirty(dialogueManager);
        EditorUtility.DisplayDialog("Success", "Game UI created successfully!", "OK");
    }

    void CreateMainMenuUI()
    {
        UnityEngine.SceneManagement.Scene menuScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName("MainMenu");
        if (!menuScene.isLoaded)
        {
            EditorUtility.DisplayDialog("Error", "Please open MainMenu scene first", "OK");
            return;
        }

        // Create Main Camera first
        GameObject cameraGO = new GameObject("Main Camera");
        Camera camera = cameraGO.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.orthographic = false;
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1000f;
        cameraGO.tag = "MainCamera";
        cameraGO.AddComponent<AudioListener>();

        // Create Directional Light
        GameObject lightGO = new GameObject("Directional Light");
        Light light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = Color.white;
        light.intensity = 1f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Create EventSystem (required for UI interaction)
        GameObject eventSystemGO = new GameObject("EventSystem");
        eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Create Canvas
        GameObject canvasGO = new GameObject("MenuCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        
        canvasGO.AddComponent<GraphicRaycaster>();

        // Background (full screen)
        GameObject bgGO = new GameObject("Background");
        bgGO.transform.SetParent(canvasGO.transform, false);
        Image bgImage = bgGO.AddComponent<Image>();
        RectTransform bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;
        
        // Try to load main menu background
        Sprite mainMenuBG = Resources.Load<Sprite>("GUI/main_menu");
        if (mainMenuBG != null)
        {
            bgImage.sprite = mainMenuBG;
            bgImage.preserveAspect = false;
            Debug.Log("✓ Main menu background loaded successfully");
        }
        else
        {
            // Fallback to solid color if image not found
            bgImage.color = new Color(0.1f, 0.1f, 0.15f); // Dark blue-gray
            Debug.LogWarning("⚠ Main menu background not found, using solid color");
        }

        // Title (posição do Ren'Py: x=501, y=225)
        GameObject titleGO = new GameObject("Title");
        titleGO.transform.SetParent(canvasGO.transform, false);
        TextMeshProUGUI titleText = titleGO.AddComponent<TextMeshProUGUI>();
        RectTransform titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(0f, 1f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.sizeDelta = new Vector2(800, 150);
        titleRect.anchoredPosition = new Vector2(501, -225);
        
        titleText.text = "Invisible Scars";
        titleText.fontSize = 60;
        titleText.color = HexToColor("#766249"); // Cor original do Ren'Py
        titleText.alignment = TextAlignmentOptions.Center;

        // Menu Panel (posição do Ren'Py: x=280, y=330)
        GameObject menuPanelGO = new GameObject("MenuPanel");
        menuPanelGO.transform.SetParent(canvasGO.transform, false);
        RectTransform menuRect = menuPanelGO.GetComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0f, 1f);
        menuRect.anchorMax = new Vector2(0f, 1f);
        menuRect.pivot = new Vector2(0f, 1f);
        menuRect.sizeDelta = new Vector2(400, 600);
        menuRect.anchoredPosition = new Vector2(280, -330);
        
        VerticalLayoutGroup menuLayout = menuPanelGO.AddComponent<VerticalLayoutGroup>();
        menuLayout.spacing = -28; // spacing do Ren'Py: bottom_margin -28
        menuLayout.childAlignment = TextAnchor.UpperLeft;
        menuLayout.childControlHeight = false;
        menuLayout.childControlWidth = false;

        // Create buttons (6 como no Ren'Py)
        CreateMenuButton("Start", menuPanelGO.transform, 70);
        CreateMenuButton("Load", menuPanelGO.transform, 70);
        CreateMenuButton("Options", menuPanelGO.transform, 70);
        CreateMenuButton("Help", menuPanelGO.transform, 70);
        CreateMenuButton("About", menuPanelGO.transform, 70);
        CreateMenuButton("Quit", menuPanelGO.transform, 70);

        // Create MainMenu component
        GameObject mainMenuGO = new GameObject("MainMenu");
        MainMenu mainMenu = mainMenuGO.AddComponent<MainMenu>();
        mainMenu.mainMenuPanel = menuPanelGO;
        AudioSource menuMusicSource = mainMenuGO.AddComponent<AudioSource>(); // For music
        mainMenu.musicSource = menuMusicSource;

        EditorUtility.DisplayDialog("Success", "Main Menu UI created successfully!", "OK");
    }

    void CreateMenuButton(string text, Transform parent, int fontSize = 36)
    {
        GameObject buttonGO = new GameObject(text + "Button");
        buttonGO.transform.SetParent(parent, false);
        
        Image buttonImage = buttonGO.AddComponent<Image>();
        Button button = buttonGO.AddComponent<Button>();
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(400, 100);
        
        // Cores do Ren'Py: idle=#4e4e4e, hover=#766249
        ColorBlock colors = button.colors;
        colors.normalColor = HexToColor("#4e4e4e");
        colors.highlightedColor = HexToColor("#766249");
        colors.pressedColor = HexToColor("#766249");
        colors.selectedColor = HexToColor("#766249");
        button.colors = colors;
        
        // Transparente (usa apenas cor do texto)
        buttonImage.color = new Color(0, 0, 0, 0);

        // Button text
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(buttonGO.transform, false);
        TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        buttonText.text = text;
        buttonText.fontSize = fontSize;
        buttonText.color = HexToColor("#4e4e4e"); // Idle color
        buttonText.alignment = TextAlignmentOptions.Left; // Left aligned no Ren'Py
        
        // Add hover color change
        var buttonComponent = buttonGO.AddComponent<ButtonColorChanger>();
        buttonComponent.textComponent = buttonText;
        buttonComponent.normalColor = HexToColor("#4e4e4e");
        buttonComponent.hoverColor = HexToColor("#766249");
    }

    void CreateChoiceButtonPrefab()
    {
        string prefabPath = "Assets/Prefabs/ChoiceButton.prefab";
        
        GameObject buttonGO = new GameObject("ChoiceButton");
        
        Image buttonImage = buttonGO.AddComponent<Image>();
        Button button = buttonGO.AddComponent<Button>();
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(800, 70);
        
        Sprite idleSprite = Resources.Load<Sprite>("GUI/button/choice_idle_background");
        Sprite hoverSprite = Resources.Load<Sprite>("GUI/button/choice_hover_background");
        
        if (idleSprite != null) buttonImage.sprite = idleSprite;
        
        SpriteState spriteState = new SpriteState();
        if (hoverSprite != null) spriteState.highlightedSprite = hoverSprite;
        button.spriteState = spriteState;

        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(buttonGO.transform, false);
        TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        buttonText.fontSize = 33;
        buttonText.color = Color.white;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.text = "Choice Text";

        if (!System.IO.Directory.Exists("Assets/Prefabs"))
        {
            System.IO.Directory.CreateDirectory("Assets/Prefabs");
        }

        PrefabUtility.SaveAsPrefabAsset(buttonGO, prefabPath);
        DestroyImmediate(buttonGO);
        
        Debug.Log("Created ChoiceButton prefab at: " + prefabPath);
    }
}
#endif
