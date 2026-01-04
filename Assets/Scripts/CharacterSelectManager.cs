using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class CharacterSelectManager : MonoBehaviour
{
    private void Start()
    {
        CreateCharacterSelectUI();
    }

    private void CreateCharacterSelectUI()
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

        // Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        
        // Try to load background image
        Sprite bgSprite = Resources.Load<Sprite>("Images/bg selectchar");
        if (bgSprite == null) bgSprite = Resources.Load<Sprite>("GUI/main_menu");
        if (bgSprite == null) bgSprite = Resources.Load<Sprite>("Images/bg courtyard");
        
        if (bgSprite != null)
        {
            bgImg.sprite = bgSprite;
            bgImg.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Slight darkening
        }
        else
        {
            // Gradient-like dark background
            bgImg.color = new Color(0.05f, 0.05f, 0.1f, 1f);
        }

        // Title background overlay
        GameObject titleBgObj = new GameObject("TitleBackground");
        titleBgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform titleBgRect = titleBgObj.AddComponent<RectTransform>();
        titleBgRect.anchoredPosition = new Vector2(0, 400);
        titleBgRect.sizeDelta = new Vector2(1400, 120);
        Image titleBgImg = titleBgObj.AddComponent<Image>();
        titleBgImg.color = new Color(0, 0, 0, 0.7f);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(canvasObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 400);
        titleRect.sizeDelta = new Vector2(1200, 100);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "ESCOLHA SUA PERSPECTIVA";
        titleText.fontSize = 56;
        titleText.color = Color.white;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.fontStyle = FontStyle.Bold;
        Font titleFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (titleFont == null) titleFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (titleFont != null) titleText.font = titleFont;

        // Character container
        GameObject charContainer = new GameObject("CharacterContainer");
        charContainer.transform.SetParent(canvasObj.transform, false);
        RectTransform containerRect = charContainer.AddComponent<RectTransform>();
        containerRect.anchoredPosition = new Vector2(0, -50);
        containerRect.sizeDelta = new Vector2(1900, 600);
        
        HorizontalLayoutGroup layoutGroup = charContainer.AddComponent<HorizontalLayoutGroup>();
        layoutGroup.spacing = 80;
        layoutGroup.childAlignment = TextAnchor.MiddleCenter;
        layoutGroup.childControlHeight = false;
        layoutGroup.childControlWidth = false;
        layoutGroup.childForceExpandHeight = false;
        layoutGroup.childForceExpandWidth = false;

        // Mia Card
        CreateCharacterCard(charContainer, "MIA", 
            "Uma jovem lutando para reconstruir sua vida após trauma",
            new Color(0.541f, 0.169f, 0.886f, 1f), // Purple #8A2BE2
            "GameScene", "mia");

        // Fernando Card
        CreateCharacterCard(charContainer, "FERNANDO", 
            "Um homem enfrentando as consequências de suas ações",
            new Color(0f, 0.749f, 1f, 1f), // Blue #00BFFF
            "GameScene", "fernando");

        // Ellysa Card
        CreateCharacterCard(charContainer, "ELLYSA", 
            "IA adaptativa que molda a narrativa baseada em suas escolhas",
            new Color(1f, 0.078f, 0.576f, 1f), // Pink #FF1493
            "EllysaModeSelect", "ellysa");
    }

    private void CreateCharacterCard(GameObject parent, string charName, string description, Color accentColor, string sceneName, string characterId)
    {
        // Card container
        GameObject cardObj = new GameObject(charName + "_Card");
        cardObj.transform.SetParent(parent.transform, false);
        RectTransform cardRect = cardObj.AddComponent<RectTransform>();
        cardRect.sizeDelta = new Vector2(450, 600);

        // Card background
        Image cardBg = cardObj.AddComponent<Image>();
        cardBg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

        // Accent bar
        GameObject accentObj = new GameObject("Accent");
        accentObj.transform.SetParent(cardObj.transform, false);
        RectTransform accentRect = accentObj.AddComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0, 1);
        accentRect.anchorMax = new Vector2(1, 1);
        accentRect.pivot = new Vector2(0.5f, 1);
        accentRect.anchoredPosition = Vector2.zero;
        accentRect.sizeDelta = new Vector2(0, 10);
        Image accentImg = accentObj.AddComponent<Image>();
        accentImg.color = accentColor;

        // Character portrait
        GameObject portraitObj = new GameObject("Portrait");
        portraitObj.transform.SetParent(cardObj.transform, false);
        RectTransform portraitRect = portraitObj.AddComponent<RectTransform>();
        portraitRect.anchoredPosition = new Vector2(0, 50);
        portraitRect.sizeDelta = new Vector2(300, 300);
        
        Image portraitImg = portraitObj.AddComponent<Image>();
        Sprite characterSprite = Resources.Load<Sprite>("Images/" + characterId);
        if (characterSprite != null)
        {
            portraitImg.sprite = characterSprite;
            portraitImg.preserveAspect = true;
        }
        else
        {
            // Fallback: colored circle if image not found
            portraitImg.color = accentColor * 0.3f;
        }

        // Character name
        GameObject nameObj = new GameObject("Name");
        nameObj.transform.SetParent(cardObj.transform, false);
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchoredPosition = new Vector2(0, 250);
        nameRect.sizeDelta = new Vector2(450, 60);
        
        Text nameText = nameObj.AddComponent<Text>();
        nameText.text = charName;
        nameText.fontSize = 56;
        nameText.color = accentColor;
        nameText.alignment = TextAnchor.MiddleCenter;
        nameText.fontStyle = FontStyle.Bold;
        Font nameFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (nameFont == null) nameFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (nameFont != null) nameText.font = nameFont;

        // Description
        GameObject descObj = new GameObject("Description");
        descObj.transform.SetParent(cardObj.transform, false);
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchoredPosition = new Vector2(0, -100);
        descRect.sizeDelta = new Vector2(450, 150);
        
        Text descText = descObj.AddComponent<Text>();
        descText.text = description;
        descText.fontSize = 24;
        descText.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        descText.alignment = TextAnchor.MiddleCenter;
        Font descFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (descFont == null) descFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (descFont != null) descText.font = descFont;

        // Select button
        GameObject btnObj = new GameObject("SelectButton");
        btnObj.transform.SetParent(cardObj.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchoredPosition = new Vector2(0, -220);
        btnRect.sizeDelta = new Vector2(300, 80);
        
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = accentColor;
        
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        
        ColorBlock colors = btn.colors;
        colors.normalColor = accentColor;
        colors.highlightedColor = accentColor * 1.2f;
        colors.pressedColor = accentColor * 0.8f;
        btn.colors = colors;
        
        btn.onClick.AddListener(() => {
            Debug.Log($"Selected character: {characterId}");
            PlayerPrefs.SetString("SelectedCharacter", characterId);
            PlayerPrefs.Save();
            SceneManager.LoadScene(sceneName);
        });

        // Button text
        GameObject btnTextObj = new GameObject("Text");
        btnTextObj.transform.SetParent(btnObj.transform, false);
        RectTransform btnTextRect = btnTextObj.AddComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.sizeDelta = Vector2.zero;
        
        Text btnText = btnTextObj.AddComponent<Text>();
        btnText.text = "ESCOLHER";
        btnText.fontSize = 32;
        btnText.color = Color.white;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.fontStyle = FontStyle.Bold;
        Font btnFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (btnFont == null) btnFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (btnFont != null) btnText.font = btnFont;

        // Hover effect
        UnityEngine.EventSystems.EventTrigger trigger = cardObj.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        
        var pointerEnter = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerEnter.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
        pointerEnter.callback.AddListener((data) => { 
            cardBg.color = new Color(0.2f, 0.2f, 0.2f, 0.95f);
        });
        trigger.triggers.Add(pointerEnter);
        
        var pointerExit = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerExit.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
        pointerExit.callback.AddListener((data) => { 
            cardBg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);
        });
        trigger.triggers.Add(pointerExit);
    }
}
