using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DialogueSystem : MonoBehaviour
{
    private Canvas canvas;
    private Image backgroundImage;
    private Image characterImage;
    private GameObject dialogueBox;
    private Text speakerNameText;
    private Text dialogueText;
    private GameObject choicesPanel;
    
    private List<SimpleDialogueLine> currentDialogue;
    private int currentLineIndex = 0;
    
    private void Start()
    {
        Debug.Log("DialogueSystem: Initializing");
        CreateUI();
        StartStory();
    }
    
    private void Update()
    {
        // Press Space or Click to advance
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (choicesPanel.activeSelf) return; // Don't advance if choices are showing
            AdvanceDialogue();
        }
    }
    
    private void CreateUI()
    {
        // Create Canvas
        GameObject canvasObj = new GameObject("Canvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // Create Camera
        if (Camera.main == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.backgroundColor = Color.black;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0, 0, -10);
            camObj.tag = "MainCamera";
        }

        // Background Image
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvas.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        backgroundImage = bgObj.AddComponent<Image>();
        backgroundImage.color = Color.black;

        // Character Image
        GameObject charObj = new GameObject("Character");
        charObj.transform.SetParent(canvas.transform, false);
        RectTransform charRect = charObj.AddComponent<RectTransform>();
        charRect.anchoredPosition = new Vector2(0, 50);
        charRect.sizeDelta = new Vector2(600, 800);
        characterImage = charObj.AddComponent<Image>();
        characterImage.preserveAspect = true;
        characterImage.color = new Color(1, 1, 1, 0); // Transparent initially

        // Dialogue Box
        dialogueBox = new GameObject("DialogueBox");
        dialogueBox.transform.SetParent(canvas.transform, false);
        RectTransform dialogueRect = dialogueBox.AddComponent<RectTransform>();
        dialogueRect.anchorMin = new Vector2(0.1f, 0.05f);
        dialogueRect.anchorMax = new Vector2(0.9f, 0.25f);
        dialogueRect.sizeDelta = Vector2.zero;
        
        Image dialogueBg = dialogueBox.AddComponent<Image>();
        dialogueBg.color = new Color(0, 0, 0, 0.8f);

        // Speaker Name
        GameObject nameObj = new GameObject("SpeakerName");
        nameObj.transform.SetParent(dialogueBox.transform, false);
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0.05f, 0.7f);
        nameRect.anchorMax = new Vector2(0.4f, 0.95f);
        nameRect.sizeDelta = Vector2.zero;
        
        speakerNameText = nameObj.AddComponent<Text>();
        speakerNameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        speakerNameText.fontSize = 32;
        speakerNameText.fontStyle = FontStyle.Bold;
        speakerNameText.color = Color.white;
        speakerNameText.alignment = TextAnchor.MiddleLeft;

        // Dialogue Text
        GameObject textObj = new GameObject("DialogueText");
        textObj.transform.SetParent(dialogueBox.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.05f, 0.1f);
        textRect.anchorMax = new Vector2(0.95f, 0.65f);
        textRect.sizeDelta = Vector2.zero;
        
        dialogueText = textObj.AddComponent<Text>();
        dialogueText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        dialogueText.fontSize = 28;
        dialogueText.color = Color.white;
        dialogueText.alignment = TextAnchor.UpperLeft;

        // Choices Panel
        choicesPanel = new GameObject("ChoicesPanel");
        choicesPanel.transform.SetParent(canvas.transform, false);
        RectTransform choicesRect = choicesPanel.AddComponent<RectTransform>();
        choicesRect.anchoredPosition = new Vector2(0, 0);
        choicesRect.sizeDelta = new Vector2(800, 400);
        
        VerticalLayoutGroup layout = choicesPanel.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 20;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlHeight = false;
        layout.childControlWidth = true;
        layout.padding = new RectOffset(50, 50, 50, 50);
        
        choicesPanel.SetActive(false);
    }
    
    private void StartStory()
    {
        // Start with character selection
        SetBackground("bg selectchar");
        ShowCharacterSelection();
    }
    
    private void ShowCharacterSelection()
    {
        dialogueBox.SetActive(false);
        characterImage.color = new Color(1, 1, 1, 0);
        
        // Show Ellysa's dialogue
        speakerNameText.text = "Ellysa";
        speakerNameText.color = HexToColor("#FF1493"); // Pink
        
        // Create choice buttons
        ShowChoices(new string[] { "Escolher Mia", "Escolher Fernando" });
    }
    
    private void ShowChoices(string[] choices)
    {
        // Clear existing choices
        foreach (Transform child in choicesPanel.transform)
        {
            Destroy(child.gameObject);
        }
        
        choicesPanel.SetActive(true);
        
        for (int i = 0; i < choices.Length; i++)
        {
            int index = i; // Capture for lambda
            CreateChoiceButton(choices[i], () => OnChoiceSelected(index, choices[index]));
        }
    }
    
    private void CreateChoiceButton(string text, System.Action onClick)
    {
        GameObject btnObj = new GameObject("Choice: " + text);
        btnObj.transform.SetParent(choicesPanel.transform, false);
        
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(700, 80);
        
        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.minHeight = 80;
        layoutElement.preferredHeight = 80;
        
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.463f, 0.384f, 0.286f, 1f); // Brown
        
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(() => onClick());
        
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
        
        Text btnText = textObj.AddComponent<Text>();
        btnText.text = text;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        btnText.fontSize = 32;
        btnText.fontStyle = FontStyle.Bold;
        btnText.color = Color.white;
        btnText.alignment = TextAnchor.MiddleCenter;
    }
    
    private void OnChoiceSelected(int index, string choice)
    {
        Debug.Log($"Choice selected: {choice}");
        choicesPanel.SetActive(false);
        
        if (choice == "Escolher Mia")
        {
            StartMiaStory();
        }
        else if (choice == "Escolher Fernando")
        {
            StartFernandoStory();
        }
    }
    
    private void StartMiaStory()
    {
        SetBackground("bg sunset_music_room");
        dialogueBox.SetActive(true);
        
        currentDialogue = new List<SimpleDialogueLine>
        {
            new SimpleDialogueLine("Mia", "Essa sensação de déjà-vu... Algo está errado.", "#8A2BE2", "mia"),
            new SimpleDialogueLine("Narrador", "O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", "", ""),
            new SimpleDialogueLine("Narrador", "Mia está sentada em uma sala de música abandonada, dedilhando uma melodia simples que ela compôs para Fernando.", "", ""),
            new SimpleDialogueLine("Narrador", "A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", "", ""),
            new SimpleDialogueLine("Fernando", "Você tá tocando aquela música de novo. Não cansa dela não?", "#00BFFF", "fernando normal"),
            new SimpleDialogueLine("Mia", "É pra você. Como eu poderia cansar?", "#8A2BE2", "mia normal"),
        };
        
        currentLineIndex = 0;
        ShowLine();
    }
    
    private void StartFernandoStory()
    {
        SetBackground("bg sunset_music_room");
        dialogueBox.SetActive(true);
        
        currentDialogue = new List<SimpleDialogueLine>
        {
            new SimpleDialogueLine("Fernando", "Por que parece que já vivi isso antes? Algo não está certo.", "#00BFFF", "fernando"),
            new SimpleDialogueLine("Narrador", "O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", "", ""),
            new SimpleDialogueLine("Narrador", "Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia.", "", ""),
            new SimpleDialogueLine("Narrador", "A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", "", ""),
            new SimpleDialogueLine("Mia", "Você tá tocando aquela música de novo. Não cansa dela não?", "#8A2BE2", "mia normal"),
            new SimpleDialogueLine("Fernando", "É pra você. Como eu poderia cansar?", "#00BFFF", "fernando normal"),
        };
        
        currentLineIndex = 0;
        ShowLine();
    }
    
    private void ShowLine()
    {
        if (currentLineIndex >= currentDialogue.Count)
        {
            // Story finished - return to menu for now
            SceneManager.LoadScene("MainMenu");
            return;
        }
        
        SimpleDialogueLine line = currentDialogue[currentLineIndex];
        
        speakerNameText.text = line.speaker;
        speakerNameText.color = string.IsNullOrEmpty(line.color) ? Color.white : HexToColor(line.color);
        dialogueText.text = line.text;
        
        if (!string.IsNullOrEmpty(line.characterSprite))
        {
            SetCharacter(line.characterSprite);
        }
        else
        {
            characterImage.color = new Color(1, 1, 1, 0); // Hide character
        }
    }
    
    private void AdvanceDialogue()
    {
        currentLineIndex++;
        ShowLine();
    }
    
    private void SetBackground(string imageName)
    {
        Sprite bg = Resources.Load<Sprite>("Images/" + imageName);
        if (bg != null)
        {
            backgroundImage.sprite = bg;
            backgroundImage.color = Color.white;
        }
        else
        {
            Debug.LogWarning($"Background not found: {imageName}");
            backgroundImage.color = Color.black;
        }
    }
    
    private void SetCharacter(string imageName)
    {
        Sprite character = Resources.Load<Sprite>("Images/" + imageName);
        if (character != null)
        {
            characterImage.sprite = character;
            characterImage.color = Color.white;
        }
        else
        {
            Debug.LogWarning($"Character sprite not found: {imageName}");
            characterImage.color = new Color(1, 1, 1, 0);
        }
    }
    
    private Color HexToColor(string hex)
    {
        hex = hex.Replace("#", "");
        byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
        byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
        byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
        return new Color(r / 255f, g / 255f, b / 255f);
    }
}

[System.Serializable]
public class SimpleDialogueLine
{
    public string speaker;
    public string text;
    public string color;
    public string characterSprite;
    
    public SimpleDialogueLine(string speaker, string text, string color, string characterSprite)
    {
        this.speaker = speaker;
        this.text = text;
        this.color = color;
        this.characterSprite = characterSprite;
    }
}
