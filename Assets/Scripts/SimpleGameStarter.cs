using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SimpleGameStarter : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("SimpleGameStarter: Creating basic game UI");
        CreateBasicGameUI();
    }

    private void CreateBasicGameUI()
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
        bgImg.color = new Color(0.1f, 0.05f, 0.08f, 1f); // Dark purple background

        // Title text
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(canvasObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 200);
        titleRect.sizeDelta = new Vector2(800, 100);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "INVISIBLE SCARS - GAME SCENE";
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 40;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = new Color(0.463f, 0.384f, 0.286f, 1f);
        titleText.alignment = TextAnchor.MiddleCenter;

        // Info text
        GameObject infoObj = new GameObject("Info");
        infoObj.transform.SetParent(canvasObj.transform, false);
        RectTransform infoRect = infoObj.AddComponent<RectTransform>();
        infoRect.anchoredPosition = new Vector2(0, 0);
        infoRect.sizeDelta = new Vector2(800, 200);
        
        Text infoText = infoObj.AddComponent<Text>();
        infoText.text = "Esta é a cena do jogo.\n\nO DialogueManager será implementado aqui.\n\nPor enquanto, é uma tela de placeholder.";
        infoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        infoText.fontSize = 28;
        infoText.color = Color.white;
        infoText.alignment = TextAnchor.MiddleCenter;

        // Back to menu button
        CreateBackButton(canvasObj);
        
        Debug.Log("SimpleGameStarter: UI created successfully");
    }

    private void CreateBackButton(GameObject canvas)
    {
        GameObject btnObj = new GameObject("BackToMenuButton");
        btnObj.transform.SetParent(canvas.transform, false);
        
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchoredPosition = new Vector2(0, -300);
        btnRect.sizeDelta = new Vector2(300, 80);
        
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.463f, 0.384f, 0.286f, 1f);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        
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
        text.text = "VOLTAR AO MENU";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        btn.onClick.AddListener(() => {
            Debug.Log("Loading MainMenu");
            SceneManager.LoadScene("MainMenu");
        });
    }
}
