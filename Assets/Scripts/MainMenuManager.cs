using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    private GameObject optionsPanel;
    private GameObject helpPanel;
    private GameObject aboutPanel;
    
    private void Start()
    {
        CreateRenpyMainMenu();
    }

    private void CreateRenpyMainMenu()
    {
        // Create Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create EventSystem if not exists
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // Create Camera if not exists
        if (Camera.main == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.backgroundColor = Color.black;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0, 0, -10);
            camObj.tag = "MainCamera";
        }

        // Background Frame (overlay/main_menu.png)
        GameObject bgFrame = new GameObject("BackgroundFrame");
        bgFrame.transform.SetParent(canvasObj.transform, false);
        Image bgFrameImg = bgFrame.AddComponent<Image>();
        Sprite bgFrameSprite = Resources.Load<Sprite>("GUI/overlay/main_menu");
        if (bgFrameSprite != null)
        {
            bgFrameImg.sprite = bgFrameSprite;
        }
        else
        {
            bgFrameImg.color = new Color(0.3f, 0.25f, 0.2f, 1f);
        }
        RectTransform bgRect = bgFrame.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Main Menu Background (gui/main_menu.png) - base layer
        GameObject mainBg = new GameObject("MainMenuBackground");
        mainBg.transform.SetParent(canvasObj.transform, false);
        Image mainBgImg = mainBg.AddComponent<Image>();
        Sprite mainBgSprite = Resources.Load<Sprite>("GUI/main_menu");
        if (mainBgSprite != null)
        {
            mainBgImg.sprite = mainBgSprite;
        }
        RectTransform mainBgRect = mainBg.GetComponent<RectTransform>();
        mainBgRect.anchorMin = Vector2.zero;
        mainBgRect.anchorMax = Vector2.one;
        mainBgRect.sizeDelta = Vector2.zero;
        mainBg.transform.SetSiblingIndex(0);

        // Logo (overlay/main_menu_logo.png)
        GameObject logo = new GameObject("Logo");
        logo.transform.SetParent(canvasObj.transform, false);
        Image logoImg = logo.AddComponent<Image>();
        Sprite logoSprite = Resources.Load<Sprite>("GUI/overlay/main_menu_logo");
        if (logoSprite != null)
        {
            logoImg.sprite = logoSprite;
            logoImg.SetNativeSize();
        }
        RectTransform logoRect = logo.GetComponent<RectTransform>();
        logoRect.anchoredPosition = Vector2.zero;

        // Game Title Text - positioned at xpos 501 ypos 225 (from top)
        GameObject titleObj = new GameObject("GameTitle");
        titleObj.transform.SetParent(canvasObj.transform, false);
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "INVISIBLE SCARS";
        titleText.fontSize = 50;
        titleText.color = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.fontStyle = FontStyle.Bold;
        Font titleFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (titleFont == null) titleFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (titleFont != null) titleText.font = titleFont;
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(501 - 960, 540 - 225); // Convert to Unity coords
        titleRect.sizeDelta = new Vector2(400, 100);

        // Button Container - positioned at xpos 280 ypos 330
        GameObject buttonContainer = new GameObject("ButtonContainer");
        buttonContainer.transform.SetParent(canvasObj.transform, false);
        RectTransform containerRect = buttonContainer.AddComponent<RectTransform>();
        containerRect.anchoredPosition = new Vector2(280 - 960, 540 - 330); // Convert from Ren'Py coords
        containerRect.sizeDelta = new Vector2(400, 700);
        containerRect.pivot = new Vector2(0, 1); // Top-left pivot like Ren'Py

        VerticalLayoutGroup layout = buttonContainer.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 10; // Positive spacing so buttons don't overlap
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlHeight = false;
        layout.childControlWidth = false;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = false;
        layout.padding = new RectOffset(0, 0, 0, 0);

        // Create buttons matching Ren'Py specs with fade-in animation
        CreateMenuButton(buttonContainer, "Start", "Start", 0.2f);
        CreateMenuButton(buttonContainer, "Load", "Load", 0.4f);
        CreateMenuButton(buttonContainer, "Options", "Options", 0.6f);
        CreateMenuButton(buttonContainer, "Help", "Help", 0.8f);
        CreateMenuButton(buttonContainer, "About", "About", 1.0f);
        CreateMenuButton(buttonContainer, "Quit", "Quit", 1.2f);
    }

    private void CreateMenuButton(GameObject parent, string buttonText, string action, float animDelay)
    {
        GameObject btnObj = new GameObject("Button_" + buttonText);
        btnObj.transform.SetParent(parent.transform, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(400, 80);
        
        // Add LayoutElement to prevent collapse
        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.minHeight = 80;
        layoutElement.preferredHeight = 80;

        // Button visual - needs to receive raycasts even when transparent
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(1, 1, 1, 0.01f); // Almost transparent but receives clicks
        btnImg.raycastTarget = true;
        
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.interactable = true;

        // Button text with Ren'Py styling
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        Text text = textObj.AddComponent<Text>();
        text.text = buttonText;
        text.fontSize = 45;
        text.alignment = TextAnchor.MiddleLeft;
        text.fontStyle = FontStyle.Bold;
        Font btnFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (btnFont == null) btnFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (btnFont != null) text.font = btnFont;
        text.raycastTarget = false;
        
        // Ren'Py idle color: #4e4e4e (cinza escuro)
        text.color = new Color(0.306f, 0.306f, 0.306f, 1f);

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.offsetMin = new Vector2(10, 0);
        textRect.offsetMax = new Vector2(-10, 0);

        // NO COLOR TRANSITIONS - keep image transparent always
        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0f);
        colors.highlightedColor = new Color(1f, 1f, 1f, 0f);
        colors.pressedColor = new Color(1f, 1f, 1f, 0f);
        colors.selectedColor = new Color(1f, 1f, 1f, 0f);
        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0f;
        btn.colors = colors;

        // Button actions - ADD DIRECTLY, not via variable
        switch (action)
        {
            case "Start":
                btn.onClick.AddListener(() => {
                    Debug.Log("=== START BUTTON CLICKED - Going to Character Select ===");
                    SceneManager.LoadScene("CharacterSelect");
                });
                break;
            case "Load":
                btn.onClick.AddListener(() => {
                    Debug.Log("=== LOAD BUTTON CLICKED ===");
                    // Check if save exists first
                    string savePath = System.IO.Path.Combine(Application.persistentDataPath, "savegame.json");
                    if (System.IO.File.Exists(savePath))
                    {
                        Debug.Log("Save file found, loading...");
                        try {
                            SaveSystem.Instance.LoadGame();
                            SceneManager.LoadScene("GameScene");
                        } catch (System.Exception e) {
                            Debug.LogError($"Failed to load save: {e.Message}");
                            Debug.Log("Starting new game instead");
                            SceneManager.LoadScene("GameScene");
                        }
                    }
                    else
                    {
                        Debug.Log("No save file found - starting new game");
                        SceneManager.LoadScene("GameScene");
                    }
                });
                break;
            case "Options":
                btn.onClick.AddListener(() => {
                    Debug.Log("=== OPTIONS CLICKED ===");
                    OpenOptions();
                });
                break;
            case "Help":
                btn.onClick.AddListener(() => {
                    Debug.Log("=== HELP CLICKED ===");
                    ShowHelp();
                });
                break;
            case "About":
                btn.onClick.AddListener(() => {
                    Debug.Log("=== ABOUT CLICKED ===");
                    ShowAbout();
                });
                break;
            case "Quit":
                btn.onClick.AddListener(() => {
                    Debug.Log("=== QUIT CLICKED ===");
                    QuitGame();
                });
                break;
        }
        
        Debug.Log($"Button '{buttonText}' created with action '{action}'");

        // Simple hover effect for text color using EventTrigger
        UnityEngine.EventSystems.EventTrigger trigger = btnObj.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        
        var pointerEnter = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerEnter.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
        pointerEnter.callback.AddListener((data) => { 
            text.color = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249 hover
        });
        trigger.triggers.Add(pointerEnter);
        
        var pointerExit = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerExit.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
        pointerExit.callback.AddListener((data) => { 
            text.color = new Color(0.306f, 0.306f, 0.306f, 1f); // #4e4e4e idle
        });
        trigger.triggers.Add(pointerExit);

        // Add fade-in animation like Ren'Py
        if (animDelay > 0)
        {
            StartCoroutine(FadeInButton(btnObj, animDelay));
        }
    }

    private System.Collections.IEnumerator FadeInButton(GameObject button, float delay)
    {
        CanvasGroup canvasGroup = button.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        yield return new WaitForSeconds(delay);

        float elapsed = 0f;
        float duration = 0.3f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private void StartGame()
    {
        Debug.Log("StartGame() called - Loading CharacterSelect scene");
        try
        {
            if (Application.CanStreamedLevelBeLoaded("CharacterSelect"))
            {
                Debug.Log("CharacterSelect scene is available in build");
                SceneManager.LoadScene("CharacterSelect");
            }
            else
            {
                Debug.LogError("CharacterSelect scene is NOT in build settings!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error loading CharacterSelect: {e.Message}");
        }
    }

    private void LoadGame()
    {
        Debug.Log("LoadGame() called - Loading saved game");
        try
        {
            SaveSystem.Instance.LoadGame();
            if (Application.CanStreamedLevelBeLoaded("GameScene"))
            {
                Debug.Log("GameScene is available in build");
                SceneManager.LoadScene("GameScene");
            }
            else
            {
                Debug.LogError("GameScene is NOT in build settings!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error loading GameScene: {e.Message}");
        }
    }

    private void OpenOptions()
    {
        if (optionsPanel == null)
        {
            CreateOptionsPanel();
        }
        optionsPanel.SetActive(true);
    }

    private void ShowHelp()
    {
        if (helpPanel == null)
        {
            CreateHelpPanel();
        }
        helpPanel.SetActive(true);
    }

    private void ShowAbout()
    {
        if (aboutPanel == null)
        {
            CreateAboutPanel();
        }
        aboutPanel.SetActive(true);
    }

    private void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    private void CreateOptionsPanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        
        // Background overlay
        optionsPanel = new GameObject("OptionsPanel");
        optionsPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = optionsPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        Image panelBg = optionsPanel.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.8f);
        
        // Content box
        GameObject contentBox = new GameObject("ContentBox");
        contentBox.transform.SetParent(optionsPanel.transform, false);
        RectTransform contentRect = contentBox.AddComponent<RectTransform>();
        contentRect.sizeDelta = new Vector2(800, 600);
        
        Image contentBg = contentBox.AddComponent<Image>();
        contentBg.color = new Color(0.2f, 0.15f, 0.1f, 0.95f);
        
        // Title
        CreatePanelTitle(contentBox, "OPTIONS");
        
        // Options content
        GameObject optionsContent = new GameObject("OptionsContent");
        optionsContent.transform.SetParent(contentBox.transform, false);
        RectTransform optionsRect = optionsContent.AddComponent<RectTransform>();
        optionsRect.anchoredPosition = new Vector2(0, -50);
        optionsRect.sizeDelta = new Vector2(700, 400);
        
        VerticalLayoutGroup layoutGroup = optionsContent.AddComponent<VerticalLayoutGroup>();
        layoutGroup.spacing = 30;
        layoutGroup.childAlignment = TextAnchor.UpperLeft;
        layoutGroup.padding = new RectOffset(50, 50, 50, 50);
        layoutGroup.childControlHeight = false;
        layoutGroup.childControlWidth = true;
        
        // Music Volume
        CreateVolumeSlider(optionsContent, "Music Volume", "MusicVolume", 0.7f);
        
        // SFX Volume
        CreateVolumeSlider(optionsContent, "SFX Volume", "SFXVolume", 0.7f);
        
        // Fullscreen toggle
        CreateToggle(optionsContent, "Fullscreen", Screen.fullScreen, (value) => {
            Screen.fullScreen = value;
        });
        
        // Close button
        CreateCloseButton(contentBox, () => optionsPanel.SetActive(false));
        
        optionsPanel.SetActive(false);
    }

    private void CreateHelpPanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        
        // Background overlay
        helpPanel = new GameObject("HelpPanel");
        helpPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = helpPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        Image panelBg = helpPanel.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.8f);
        
        // Content box
        GameObject contentBox = new GameObject("ContentBox");
        contentBox.transform.SetParent(helpPanel.transform, false);
        RectTransform contentRect = contentBox.AddComponent<RectTransform>();
        contentRect.sizeDelta = new Vector2(800, 600);
        
        Image contentBg = contentBox.AddComponent<Image>();
        contentBg.color = new Color(0.2f, 0.15f, 0.1f, 0.95f);
        
        // Title
        CreatePanelTitle(contentBox, "HELP");
        
        // Help content
        GameObject helpContent = new GameObject("HelpContent");
        helpContent.transform.SetParent(contentBox.transform, false);
        RectTransform helpRect = helpContent.AddComponent<RectTransform>();
        helpRect.anchoredPosition = new Vector2(0, -50);
        helpRect.sizeDelta = new Vector2(700, 450);
        
        Text helpText = helpContent.AddComponent<Text>();
        helpText.text = @"COMO JOGAR

• Use o MOUSE para clicar nas escolhas
• Pressione ESPAÇO para avançar o diálogo
• Suas escolhas afetam a história

CONTROLES:

ESPAÇO - Avançar texto
MOUSE - Selecionar opções
ESC - Menu de pausa (em jogo)

DICAS:

• Explore diferentes escolhas
• Preste atenção nas reações dos personagens
• Cada personagem tem sua própria perspectiva
• Ellysa aprende com suas decisões";
        
        helpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (helpText.font == null) helpText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        helpText.fontSize = 22;
        helpText.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        helpText.alignment = TextAnchor.UpperLeft;
        
        // Close button
        CreateCloseButton(contentBox, () => helpPanel.SetActive(false));
        
        helpPanel.SetActive(false);
    }

    private void CreateAboutPanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        
        // Background overlay
        aboutPanel = new GameObject("AboutPanel");
        aboutPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = aboutPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        Image panelBg = aboutPanel.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.8f);
        
        // Content box
        GameObject contentBox = new GameObject("ContentBox");
        contentBox.transform.SetParent(aboutPanel.transform, false);
        RectTransform contentRect = contentBox.AddComponent<RectTransform>();
        contentRect.sizeDelta = new Vector2(800, 600);
        
        Image contentBg = contentBox.AddComponent<Image>();
        contentBg.color = new Color(0.2f, 0.15f, 0.1f, 0.95f);
        
        // Title
        CreatePanelTitle(contentBox, "ABOUT");
        
        // About content
        GameObject aboutContent = new GameObject("AboutContent");
        aboutContent.transform.SetParent(contentBox.transform, false);
        RectTransform aboutRect = aboutContent.AddComponent<RectTransform>();
        aboutRect.anchoredPosition = new Vector2(0, -50);
        aboutRect.sizeDelta = new Vector2(700, 450);
        
        Text aboutText = aboutContent.AddComponent<Text>();
        aboutText.text = @"INVISIBLE SCARS

Uma história interativa sobre trauma,
relacionamentos e as cicatrizes invisíveis
que carregamos.

Versão: 1.0 (Unity Edition)
Convertido de Ren'Py para Unity 2022.3

PERSONAGENS:
• Mia - Protagonista feminina
• Fernando - Protagonista masculino
• Ellysa - IA adaptativa

FEATURES:
• Narrativa com múltiplas perspectivas
• IA que aprende com suas escolhas
• Sistema de save/load persistente
• História ramificada baseada em decisões

© 2024 Invisible Scars
Todos os direitos reservados.";
        
        aboutText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (aboutText.font == null) aboutText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        aboutText.fontSize = 22;
        aboutText.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        aboutText.alignment = TextAnchor.UpperLeft;
        
        // Close button
        CreateCloseButton(contentBox, () => aboutPanel.SetActive(false));
        
        aboutPanel.SetActive(false);
    }

    private void CreatePanelTitle(GameObject parent, string titleText)
    {
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(parent.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 250);
        titleRect.sizeDelta = new Vector2(700, 60);
        
        Text title = titleObj.AddComponent<Text>();
        title.text = titleText;
        title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (title.font == null) title.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        title.fontSize = 48;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249
        title.alignment = TextAnchor.MiddleCenter;
    }

    private void CreateCloseButton(GameObject parent, System.Action onClose)
    {
        GameObject btnObj = new GameObject("CloseButton");
        btnObj.transform.SetParent(parent.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchoredPosition = new Vector2(0, -250);
        btnRect.sizeDelta = new Vector2(200, 60);
        
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.463f, 0.384f, 0.286f, 1f);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => onClose());
        
        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.463f, 0.384f, 0.286f, 1f);
        colors.highlightedColor = new Color(0.6f, 0.5f, 0.4f, 1f);
        colors.pressedColor = new Color(0.3f, 0.25f, 0.2f, 1f);
        btn.colors = colors;
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        Text text = textObj.AddComponent<Text>();
        text.text = "CLOSE";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
    }

    private void CreateVolumeSlider(GameObject parent, string label, string prefKey, float defaultValue)
    {
        GameObject sliderContainer = new GameObject(label + "Container");
        sliderContainer.transform.SetParent(parent.transform, false);
        RectTransform containerRect = sliderContainer.AddComponent<RectTransform>();
        containerRect.sizeDelta = new Vector2(700, 60);
        
        LayoutElement layoutElement = sliderContainer.AddComponent<LayoutElement>();
        layoutElement.minHeight = 60;
        layoutElement.preferredHeight = 60;
        
        // Label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(sliderContainer.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchoredPosition = new Vector2(-250, 15);
        labelRect.sizeDelta = new Vector2(200, 30);
        
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = label;
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (labelText.font == null) labelText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        labelText.fontSize = 24;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleLeft;
        
        // Slider
        GameObject sliderObj = new GameObject("Slider");
        sliderObj.transform.SetParent(sliderContainer.transform, false);
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchoredPosition = new Vector2(100, 15);
        sliderRect.sizeDelta = new Vector2(400, 30);
        
        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat(prefKey, defaultValue);
        
        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        RectTransform bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        
        // Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = Vector2.zero;
        
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.463f, 0.384f, 0.286f, 1f);
        
        // Handle Slide Area
        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.sizeDelta = Vector2.zero;
        
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(20, 30);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        
        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImg;
        
        slider.onValueChanged.AddListener((value) => {
            PlayerPrefs.SetFloat(prefKey, value);
            PlayerPrefs.Save();
        });
    }

    private void CreateToggle(GameObject parent, string label, bool defaultValue, UnityEngine.Events.UnityAction<bool> onChange)
    {
        GameObject toggleContainer = new GameObject(label + "Container");
        toggleContainer.transform.SetParent(parent.transform, false);
        RectTransform containerRect = toggleContainer.AddComponent<RectTransform>();
        containerRect.sizeDelta = new Vector2(700, 60);
        
        LayoutElement layoutElement = toggleContainer.AddComponent<LayoutElement>();
        layoutElement.minHeight = 60;
        layoutElement.preferredHeight = 60;
        
        // Label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(toggleContainer.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchoredPosition = new Vector2(-200, 0);
        labelRect.sizeDelta = new Vector2(300, 30);
        
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = label;
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (labelText.font == null) labelText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        labelText.fontSize = 24;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleLeft;
        
        // Toggle
        GameObject toggleObj = new GameObject("Toggle");
        toggleObj.transform.SetParent(toggleContainer.transform, false);
        RectTransform toggleRect = toggleObj.AddComponent<RectTransform>();
        toggleRect.anchoredPosition = new Vector2(200, 0);
        toggleRect.sizeDelta = new Vector2(60, 40);
        
        Toggle toggle = toggleObj.AddComponent<Toggle>();
        toggle.isOn = defaultValue;
        
        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(toggleObj.transform, false);
        RectTransform bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        
        // Checkmark
        GameObject checkmark = new GameObject("Checkmark");
        checkmark.transform.SetParent(toggleObj.transform, false);
        RectTransform checkRect = checkmark.AddComponent<RectTransform>();
        checkRect.anchorMin = Vector2.zero;
        checkRect.anchorMax = Vector2.one;
        checkRect.sizeDelta = new Vector2(-10, -10);
        Image checkImg = checkmark.AddComponent<Image>();
        checkImg.color = new Color(0.463f, 0.384f, 0.286f, 1f);
        
        toggle.graphic = checkImg;
        toggle.onValueChanged.AddListener(onChange);
    }
}
