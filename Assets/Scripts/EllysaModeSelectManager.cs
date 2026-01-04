using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EllysaModeSelectManager : MonoBehaviour
{
    void Start()
    {
        CreateModeSelectUI();
    }

    void CreateModeSelectUI()
    {
        // Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();
        
        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = new Color(0.05f, 0.05f, 0.1f, 1f);

        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(canvasObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 350);
        titleRect.sizeDelta = new Vector2(1200, 100);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "ESCOLHA O MODO DE JOGO";
        titleText.fontSize = 60;
        titleText.color = new Color(1f, 0.078f, 0.576f, 1f); // Pink Ellysa
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.fontStyle = FontStyle.Bold;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null) titleText.font = font;

        // Container for mode cards
        GameObject container = new GameObject("ModeContainer");
        container.transform.SetParent(canvasObj.transform, false);
        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchoredPosition = new Vector2(0, 0);
        containerRect.sizeDelta = new Vector2(1600, 600);
        
        HorizontalLayoutGroup layout = container.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 100;
        layout.childAlignment = TextAnchor.MiddleCenter;

        // Visual Novel Mode Card
        CreateModeCard(container, 
            "VISUAL NOVEL", 
            "História interativa com escolhas narrativas",
            "GameScene",
            new Color(0.541f, 0.169f, 0.886f, 1f)); // Purple

        // 3D Colossus Mode Card
        CreateModeCard(container, 
            "SHADOW OF THE COLOSSUS", 
            "Explore e derrote o colosso Ellysa em 3D",
            "start3d",
            new Color(1f, 0.078f, 0.576f, 1f)); // Pink

        // Back button
        CreateBackButton(canvasObj);
    }

    void CreateModeCard(GameObject parent, string title, string description, string sceneName, Color accentColor)
    {
        GameObject cardObj = new GameObject(title + "_Card");
        cardObj.transform.SetParent(parent.transform, false);
        RectTransform cardRect = cardObj.AddComponent<RectTransform>();
        cardRect.sizeDelta = new Vector2(550, 550);

        // Card background
        Image cardBg = cardObj.AddComponent<Image>();
        cardBg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

        Button cardBtn = cardObj.AddComponent<Button>();
        ColorBlock colors = cardBtn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = accentColor;
        colors.pressedColor = accentColor * 0.8f;
        cardBtn.colors = colors;

        cardBtn.onClick.AddListener(() => {
            Debug.Log($"Loading mode: {title} -> {sceneName}");
            PlayerPrefs.SetString("SelectedCharacter", "ellysa");
            PlayerPrefs.Save();
            SceneManager.LoadScene(sceneName);
        });

        // Accent bar
        GameObject accentObj = new GameObject("AccentBar");
        accentObj.transform.SetParent(cardObj.transform, false);
        RectTransform accentRect = accentObj.AddComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0, 1);
        accentRect.anchorMax = new Vector2(1, 1);
        accentRect.pivot = new Vector2(0.5f, 1);
        accentRect.anchoredPosition = Vector2.zero;
        accentRect.sizeDelta = new Vector2(0, 10);
        Image accentImg = accentObj.AddComponent<Image>();
        accentImg.color = accentColor;

        // Title text
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(cardObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 200);
        titleRect.sizeDelta = new Vector2(500, 80);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = title;
        titleText.fontSize = 36;
        titleText.color = accentColor;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.fontStyle = FontStyle.Bold;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null) titleText.font = font;

        // Description text
        GameObject descObj = new GameObject("Description");
        descObj.transform.SetParent(cardObj.transform, false);
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchoredPosition = new Vector2(0, 0);
        descRect.sizeDelta = new Vector2(480, 300);
        
        Text descText = descObj.AddComponent<Text>();
        descText.text = description;
        descText.fontSize = 24;
        descText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
        descText.alignment = TextAnchor.MiddleCenter;
        descText.horizontalOverflow = HorizontalWrapMode.Wrap;
        descText.verticalOverflow = VerticalWrapMode.Overflow;
        if (font != null) descText.font = font;

        // Icon placeholder
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(cardObj.transform, false);
        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchoredPosition = new Vector2(0, -150);
        iconRect.sizeDelta = new Vector2(100, 100);
        Image iconImg = iconObj.AddComponent<Image>();
        iconImg.color = accentColor;
    }

    void CreateBackButton(GameObject canvas)
    {
        GameObject btnObj = new GameObject("BackButton");
        btnObj.transform.SetParent(canvas.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0, 0);
        btnRect.anchorMax = new Vector2(0, 0);
        btnRect.pivot = new Vector2(0, 0);
        btnRect.anchoredPosition = new Vector2(50, 50);
        btnRect.sizeDelta = new Vector2(200, 60);

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => {
            SceneManager.LoadScene("CharacterSelect");
        });

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Text text = textObj.AddComponent<Text>();
        text.text = "← VOLTAR";
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null) text.font = font;
    }
}
