using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogueSystem : MonoBehaviour
{
    private void Start()
    {
        // Ensure SaveSystem exists
        if (SaveSystem.Instance == null)
        {
            GameObject saveObj = new GameObject("SaveSystem");
            saveObj.AddComponent<SaveSystem>();
            Debug.Log("SaveSystem created");
        }
        
        // Ensure GameStats exists
        if (GameStats.Instance == null)
        {
            GameObject statsObj = new GameObject("GameStats");
            statsObj.AddComponent<GameStats>();
            Debug.Log("GameStats created");
        }
        
        StartStory();
    }

    private void StartStory()
    {
        // Get selected character from PlayerPrefs or GameStats
        string selectedChar = PlayerPrefs.GetString("SelectedCharacter", "");
        
        if (string.IsNullOrEmpty(selectedChar) && GameStats.Instance != null)
        {
            selectedChar = GameStats.Instance.selectedCharacter;
        }

        // Set character in GameStats
        if (GameStats.Instance != null)
        {
            GameStats.Instance.selectedCharacter = selectedChar;
        }

        Debug.Log($"DialogueSystem: Starting story for character: {selectedChar}");

        // Initialize StoryDatabase
        StoryDatabase storyDB = StoryDatabase.Instance;
        if (storyDB == null)
        {
            Debug.LogError("StoryDatabase not found!");
            return;
        }

        // Get initial scene label based on character
        string initialLabel = "";
        switch (selectedChar.ToLower())
        {
            case "mia":
                initialLabel = "cena1_mia";
                break;
            case "fernando":
                initialLabel = "cena1_fernando";
                break;
            case "ellysa":
                initialLabel = "start";
                break;
            default:
                Debug.LogWarning($"Unknown character: {selectedChar}, defaulting to Mia");
                initialLabel = "cena1_mia";
                selectedChar = "mia";
                if (GameStats.Instance != null)
                {
                    GameStats.Instance.selectedCharacter = "mia";
                }
                break;
        }

        // Get story data
        StoryDataEntry storyData = storyDB.GetScene(initialLabel);
        if (storyData == null)
        {
            Debug.LogError($"Story scene not found: {initialLabel}");
            return;
        }

        Debug.Log($"Found story scene: {initialLabel} with {storyData.dialogues.Count} dialogues");

        // Ensure DialogueManager exists and is configured
        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("DialogueManager not found, creating one...");
            CreateDialogueManager();
        }

        // Start DialogueManager with story data
        if (DialogueManager.Instance != null)
        {
            LoadStoryIntoDialogueManager(storyData);
        }
        else
        {
            Debug.LogError("Failed to create DialogueManager!");
        }
    }

    private void CreateDialogueManager()
    {
        // Create DialogueManager GameObject
        GameObject dmObj = new GameObject("DialogueManager");
        DialogueManager dm = dmObj.AddComponent<DialogueManager>();

        // Create Canvas
        GameObject canvasObj = new GameObject("DialogueCanvas");
        canvasObj.transform.SetParent(dmObj.transform);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        
        UnityEngine.UI.CanvasScaler scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        // Create EventSystem if not exists
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            Debug.Log("EventSystem created for DialogueManager");
        }

        // Background Image
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = Color.black;
        dm.backgroundImage = bgImg;

        // Character Portrait
        GameObject portraitObj = new GameObject("CharacterPortrait");
        portraitObj.transform.SetParent(canvasObj.transform, false);
        RectTransform portraitRect = portraitObj.AddComponent<RectTransform>();
        portraitRect.anchoredPosition = new Vector2(0, 50);
        portraitRect.sizeDelta = new Vector2(600, 800);
        Image portraitImg = portraitObj.AddComponent<Image>();
        portraitImg.preserveAspect = true;
        portraitImg.color = new Color(1, 1, 1, 0);
        dm.characterPortrait = portraitImg;

        // Dialogue Box
        GameObject dialogueBoxObj = new GameObject("DialogueBox");
        dialogueBoxObj.transform.SetParent(canvasObj.transform, false);
        RectTransform dialogueBoxRect = dialogueBoxObj.AddComponent<RectTransform>();
        dialogueBoxRect.anchorMin = new Vector2(0.1f, 0.05f);
        dialogueBoxRect.anchorMax = new Vector2(0.9f, 0.3f);
        dialogueBoxRect.sizeDelta = Vector2.zero;
        Image dialogueBoxImg = dialogueBoxObj.AddComponent<Image>();
        
        // Load textbox sprite
        Sprite textboxSprite = Resources.Load<Sprite>("GUI/textbox");
        if (textboxSprite != null)
        {
            dialogueBoxImg.sprite = textboxSprite;
            dialogueBoxImg.type = Image.Type.Sliced; // Usa 9-slice se disponível
            dialogueBoxImg.color = Color.white;
            Debug.Log("Textbox sprite loaded successfully");
        }
        else
        {
            dialogueBoxImg.color = new Color(0, 0, 0, 0.8f);
            Debug.LogWarning("Textbox sprite not found, using solid color");
        }
        
        dm.dialogueBox = dialogueBoxObj;

        // Character Name
        GameObject nameObj = new GameObject("CharacterName");
        nameObj.transform.SetParent(dialogueBoxObj.transform, false);
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0.05f, 0.7f);
        nameRect.anchorMax = new Vector2(0.5f, 0.95f);
        nameRect.sizeDelta = Vector2.zero;
        TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
        nameText.fontSize = 32;
        nameText.fontStyle = TMPro.FontStyles.Bold;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.MidlineLeft;
        dm.characterNameText = nameText;

        // Dialogue Text
        GameObject textObj = new GameObject("DialogueText");
        textObj.transform.SetParent(dialogueBoxObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.05f, 0.1f);
        textRect.anchorMax = new Vector2(0.95f, 0.65f);
        textRect.sizeDelta = Vector2.zero;
        TextMeshProUGUI dialogueTextComp = textObj.AddComponent<TextMeshProUGUI>();
        dialogueTextComp.fontSize = 28;
        dialogueTextComp.color = Color.white;
        dialogueTextComp.alignment = TextAlignmentOptions.TopLeft;
        dm.dialogueText = dialogueTextComp;

        // Choice Container
        GameObject choiceContainerObj = new GameObject("ChoiceContainer");
        choiceContainerObj.transform.SetParent(canvasObj.transform, false);
        RectTransform choiceRect = choiceContainerObj.AddComponent<RectTransform>();
        choiceRect.anchoredPosition = new Vector2(0, 0);
        choiceRect.sizeDelta = new Vector2(800, 400);
        UnityEngine.UI.VerticalLayoutGroup layout = choiceContainerObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.spacing = 20;
        layout.childAlignment = TextAnchor.MiddleCenter;
        dm.choiceContainer = choiceContainerObj.transform;

        // Create choice button prefab
        GameObject prefab = new GameObject("ChoiceButtonPrefab");
        RectTransform prefabRect = prefab.AddComponent<RectTransform>();
        prefabRect.sizeDelta = new Vector2(700, 80);
        Image prefabImg = prefab.AddComponent<Image>();
        prefabImg.color = new Color(0.463f, 0.384f, 0.286f, 1f);
        UnityEngine.UI.Button prefabBtn = prefab.AddComponent<UnityEngine.UI.Button>();
        prefabBtn.targetGraphic = prefabImg; // IMPORTANTE: Define a imagem como alvo
        
        // Button colors
        ColorBlock colors = prefabBtn.colors;
        colors.normalColor = new Color(0.463f, 0.384f, 0.286f, 1f);
        colors.highlightedColor = new Color(0.6f, 0.5f, 0.4f, 1f);
        colors.pressedColor = new Color(0.3f, 0.25f, 0.2f, 1f);
        colors.selectedColor = new Color(0.5f, 0.4f, 0.3f, 1f);
        prefabBtn.colors = colors;
        
        GameObject prefabText = new GameObject("Text");
        prefabText.transform.SetParent(prefab.transform, false);
        RectTransform prefabTextRect = prefabText.AddComponent<RectTransform>();
        prefabTextRect.anchorMin = Vector2.zero;
        prefabTextRect.anchorMax = Vector2.one;
        prefabTextRect.sizeDelta = Vector2.zero;
        TextMeshProUGUI prefabTMP = prefabText.AddComponent<TextMeshProUGUI>();
        prefabTMP.fontSize = 32;
        prefabTMP.alignment = TextAlignmentOptions.Center;
        prefabTMP.color = Color.white;
        prefab.SetActive(false);
        dm.choiceButtonPrefab = prefab;

        // Audio Sources
        GameObject audioObj = new GameObject("AudioSources");
        audioObj.transform.SetParent(dmObj.transform);
        dm.musicSource = audioObj.AddComponent<AudioSource>();
        dm.musicSource.loop = true;
        dm.musicSource.playOnAwake = false;
        dm.sfxSource = audioObj.AddComponent<AudioSource>();
        dm.sfxSource.playOnAwake = false;

        Debug.Log("DialogueManager created and configured");
    }

    private void LoadStoryIntoDialogueManager(StoryDataEntry storyData)
    {
        // Create DialogueData from StoryDataEntry
        DialogueData dialogueData = ScriptableObject.CreateInstance<DialogueData>();
        
        // Convert story dialogues to dialogue lines
        foreach (StoryDialogue storyDialogue in storyData.dialogues)
        {
            DialogueLine line = new DialogueLine();
            
            Character character = new Character();
            character.name = storyDialogue.speaker;
            character.textSpeed = 25;
            
            // Parse color
            if (!string.IsNullOrEmpty(storyDialogue.color))
            {
                if (ColorUtility.TryParseHtmlString(storyDialogue.color, out Color color))
                {
                    character.textColor = color;
                }
            }
            else
            {
                character.textColor = Color.white;
            }
            
            // Load character sprite
            if (!string.IsNullOrEmpty(storyDialogue.sprite))
            {
                Sprite charSprite = Resources.Load<Sprite>("Images/" + storyDialogue.sprite);
                if (charSprite == null) charSprite = Resources.Load<Sprite>("Characters/" + storyDialogue.sprite);
                
                if (charSprite != null)
                {
                    character.portrait = charSprite;
                    Debug.Log($"Character sprite loaded: {storyDialogue.sprite}");
                }
                else
                {
                    Debug.LogWarning($"Character sprite not found: {storyDialogue.sprite}");
                }
            }
            
            line.character = character;
            line.text = storyDialogue.text;
            
            dialogueData.dialogueLines.Add(line);
        }

        // Convert story choices to dialogue choices
        foreach (StoryChoiceEntry storyChoice in storyData.choices)
        {
            Choice choice = new Choice();
            choice.text = storyChoice.text;
            choice.nextSceneName = storyChoice.nextLabel;
            
            dialogueData.choices.Add(choice);
        }
        
        // If no choices but has nextLabel, create auto-continue choice
        if (dialogueData.choices.Count == 0 && !string.IsNullOrEmpty(storyData.nextLabel))
        {
            Choice autoContinue = new Choice();
            autoContinue.text = "[Continuar]";
            autoContinue.nextSceneName = storyData.nextLabel;
            dialogueData.choices.Add(autoContinue);
            Debug.Log($"Auto-continue added to: {storyData.nextLabel}");
        }

        // Load background sprite
        if (!string.IsNullOrEmpty(storyData.background))
        {
            // Remove "Images/" prefix if present since Resources.Load already starts from Resources folder
            string bgPath = storyData.background.Replace("Images/", "");
            bgPath = bgPath.Replace("Backgrounds/", "");
            
            Sprite bg = Resources.Load<Sprite>("Images/" + bgPath);
            if (bg == null) bg = Resources.Load<Sprite>("Backgrounds/" + bgPath);
            if (bg == null) bg = Resources.Load<Sprite>(storyData.background); // Try original path
            
            if (bg != null)
            {
                dialogueData.backgroundImage = bg;
                Debug.Log($"Background loaded: {storyData.background}");
            }
            else
            {
                Debug.LogWarning($"Background not found: {storyData.background}");
            }
        }

        // Load background music
        if (!string.IsNullOrEmpty(storyData.music))
        {
            AudioClip music = Resources.Load<AudioClip>("Audio/Music/" + storyData.music);
            if (music == null) music = Resources.Load<AudioClip>("Audio/" + storyData.music);
            dialogueData.backgroundMusic = music;
        }

        // Start dialogue
        DialogueManager.Instance.StartDialogue(dialogueData);
        
        Debug.Log($"Started dialogue with {dialogueData.dialogueLines.Count} lines and {dialogueData.choices.Count} choices");
    }
}
