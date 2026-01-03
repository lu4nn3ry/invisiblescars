using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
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
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "INVISIBLE SCARS";
        titleText.fontSize = 60;
        titleText.color = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.font = Resources.Load<TMP_FontAsset>("Fonts/Jost-Light SDF");
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(501 - 960, 540 - 225); // Convert to Unity coords
        titleRect.sizeDelta = new Vector2(400, 100);

        // Button Container - positioned at xpos 280 ypos 330
        GameObject buttonContainer = new GameObject("ButtonContainer");
        buttonContainer.transform.SetParent(canvasObj.transform, false);
        RectTransform containerRect = buttonContainer.AddComponent<RectTransform>();
        containerRect.anchoredPosition = new Vector2(280 - 960, 540 - 330); // Convert from Ren'Py coords
        containerRect.sizeDelta = new Vector2(400, 600);

        VerticalLayoutGroup layout = buttonContainer.AddComponent<VerticalLayoutGroup>();
        layout.spacing = -28; // bottom_margin from Ren'Py
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlHeight = false;
        layout.childControlWidth = false;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = false;

        // Create buttons matching Ren'Py specs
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

        Button btn = btnObj.AddComponent<Button>();
        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(400, 100);

        // Button visual (transparent, text only like Ren'Py)
        Image btnImg = btnObj.GetComponent<Image>();
        if (btnImg == null) btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0, 0, 0, 0);

        // Button text with Ren'Py styling
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = buttonText;
        text.fontSize = 70; // size 70 from screens.rpy
        text.alignment = TextAlignmentOptions.Left;
        text.font = Resources.Load<TMP_FontAsset>("Fonts/Jost-Light SDF");
        
        // Color states from Ren'Py: idle=#4e4e4e, hover=#766249
        text.color = new Color(0.306f, 0.306f, 0.306f, 1f); // #4e4e4e idle

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        // Add hover color change
        ButtonColorChanger colorChanger = btnObj.AddComponent<ButtonColorChanger>();
        colorChanger.textComponent = text;
        colorChanger.normalColor = new Color(0.306f, 0.306f, 0.306f, 1f); // #4e4e4e
        colorChanger.hoverColor = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249

        // Button actions
        switch (action)
        {
            case "Start":
                btn.onClick.AddListener(StartGame);
                break;
            case "Load":
                btn.onClick.AddListener(LoadGame);
                break;
            case "Options":
                btn.onClick.AddListener(OpenOptions);
                break;
            case "Help":
                btn.onClick.AddListener(ShowHelp);
                break;
            case "About":
                btn.onClick.AddListener(ShowAbout);
                break;
            case "Quit":
                btn.onClick.AddListener(QuitGame);
                break;
        }

        // Add fade-in animation (Ren'Py uses @button1, @button2, etc)
        StartCoroutine(FadeInButton(btnObj, animDelay));
    }

    private System.Collections.IEnumerator FadeInButton(GameObject button, float delay)
    {
        CanvasGroup canvasGroup = button.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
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
        SceneManager.LoadScene("CharacterSelect");
    }

    private void LoadGame()
    {
        SaveSystem.Instance.LoadGame();
        SceneManager.LoadScene("GameScene");
    }

    private void OpenOptions()
    {
        Debug.Log("Options menu not yet implemented");
    }

    private void ShowHelp()
    {
        Debug.Log("Help screen not yet implemented");
    }

    private void ShowAbout()
    {
        Debug.Log("About screen not yet implemented");
    }

    private void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
