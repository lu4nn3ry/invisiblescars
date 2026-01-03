using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;

public class UIBuilder : EditorWindow
{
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

        // Create Canvas
        GameObject canvasGO = new GameObject("DialogueCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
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
        dialogueManager.AddComponent<AudioSource>(); // For music
        dialogueManager.AddComponent<AudioSource>(); // For SFX
        
        // Assign references
        dialogueManager.characterNameText = nameText;
        dialogueManager.dialogueText = dialogueText;
        dialogueManager.backgroundImage = bgImage;
        dialogueManager.choiceContainer = choiceContainerGO.transform;
        dialogueManager.dialogueBox = textboxGO;
        dialogueManager.musicSource = dialogueManagerGO.GetComponents<AudioSource>()[0];
        dialogueManager.sfxSource = dialogueManagerGO.GetComponents<AudioSource>()[1];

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

        // Create Canvas
        GameObject canvasGO = new GameObject("MenuCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        // Background
        GameObject bgGO = new GameObject("Background");
        bgGO.transform.SetParent(canvasGO.transform, false);
        Image bgImage = bgGO.AddComponent<Image>();
        RectTransform bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        Sprite mainMenuBG = Resources.Load<Sprite>("GUI/main_menu");
        if (mainMenuBG != null) bgImage.sprite = mainMenuBG;

        // Title
        GameObject titleGO = new GameObject("Title");
        titleGO.transform.SetParent(canvasGO.transform, false);
        TextMeshProUGUI titleText = titleGO.AddComponent<TextMeshProUGUI>();
        RectTransform titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.7f);
        titleRect.anchorMax = new Vector2(0.5f, 0.7f);
        titleRect.sizeDelta = new Vector2(800, 150);
        titleRect.anchoredPosition = Vector2.zero;
        
        titleText.text = "Invisible Scars";
        titleText.fontSize = 75;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Center;

        // Menu Panel
        GameObject menuPanelGO = new GameObject("MenuPanel");
        menuPanelGO.transform.SetParent(canvasGO.transform, false);
        RectTransform menuRect = menuPanelGO.GetComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0.5f, 0.5f);
        menuRect.anchorMax = new Vector2(0.5f, 0.5f);
        menuRect.sizeDelta = new Vector2(400, 400);
        menuRect.anchoredPosition = Vector2.zero;
        
        VerticalLayoutGroup menuLayout = menuPanelGO.AddComponent<VerticalLayoutGroup>();
        menuLayout.spacing = 20;
        menuLayout.childAlignment = TextAnchor.MiddleCenter;
        menuLayout.childControlHeight = false;
        menuLayout.childControlWidth = false;

        // Create buttons
        CreateMenuButton("New Game", menuPanelGO.transform);
        CreateMenuButton("Continue", menuPanelGO.transform);
        CreateMenuButton("Options", menuPanelGO.transform);
        CreateMenuButton("Quit", menuPanelGO.transform);

        // Create MainMenu component
        GameObject mainMenuGO = new GameObject("MainMenu");
        MainMenu mainMenu = mainMenuGO.AddComponent<MainMenu>();
        mainMenu.mainMenuPanel = menuPanelGO;
        mainMenu.AddComponent<AudioSource>(); // For music
        mainMenu.musicSource = mainMenuGO.GetComponent<AudioSource>();

        EditorUtility.DisplayDialog("Success", "Main Menu UI created successfully!", "OK");
    }

    void CreateMenuButton(string text, Transform parent)
    {
        GameObject buttonGO = new GameObject(text + "Button");
        buttonGO.transform.SetParent(parent, false);
        
        Image buttonImage = buttonGO.AddComponent<Image>();
        Button button = buttonGO.AddComponent<Button>();
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(300, 60);
        
        // Load button sprites
        Sprite idleSprite = Resources.Load<Sprite>("GUI/button/idle_background");
        Sprite hoverSprite = Resources.Load<Sprite>("GUI/button/hover_background");
        
        if (idleSprite != null) buttonImage.sprite = idleSprite;
        
        SpriteState spriteState = new SpriteState();
        if (hoverSprite != null) spriteState.highlightedSprite = hoverSprite;
        button.spriteState = spriteState;

        // Button text
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(buttonGO.transform, false);
        TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        buttonText.text = text;
        buttonText.fontSize = 36;
        buttonText.color = new Color(0.53f, 0.53f, 0.53f); // #888888
        buttonText.alignment = TextAlignmentOptions.Center;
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
