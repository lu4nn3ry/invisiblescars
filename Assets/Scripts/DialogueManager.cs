using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public TextMeshProUGUI characterNameText;
    public TextMeshProUGUI dialogueText;
    public Image characterPortrait;
    public Image backgroundImage;
    public GameObject choiceButtonPrefab;
    public Transform choiceContainer;
    public GameObject dialogueBox;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    private AudioClip uiClickClip;
    private AudioClip uiHoverClip;
    private AudioClip uiConfirmClip;
    private AudioClip uiCancelClip;
    private AudioClip uiErrorClip;

    private AudioClip mainThemeClip;
    private AudioClip explorationClip;
    private AudioClip bossClip;

    private DialogueData currentDialogue;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool isShowingChoices = false;
    private Coroutine typingCoroutine;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // Load UI audio clips
        uiClickClip = Resources.Load<AudioClip>("Audio/UI/ui_click");
        uiHoverClip = Resources.Load<AudioClip>("Audio/UI/ui_hover");
        uiConfirmClip = Resources.Load<AudioClip>("Audio/UI/ui_confirm");
        uiCancelClip = Resources.Load<AudioClip>("Audio/UI/ui_cancel");
        uiErrorClip = Resources.Load<AudioClip>("Audio/UI/ui_error");

        // Load music clips
        mainThemeClip = Resources.Load<AudioClip>("Audio/Music/main_theme");
        explorationClip = Resources.Load<AudioClip>("Audio/Music/exploration");
        bossClip = Resources.Load<AudioClip>("Audio/Music/boss");
    }

    public void StartDialogue(DialogueData dialogueData)
    {
        currentDialogue = dialogueData;
        currentLineIndex = 0;
        isShowingChoices = false;

        if (currentDialogue.backgroundMusic != null)
            PlayMusic(currentDialogue.backgroundMusic);

        if (currentDialogue.backgroundImage != null)
        {
            backgroundImage.sprite = currentDialogue.backgroundImage;
            backgroundImage.color = Color.white;
            Debug.Log($"Background sprite applied: {currentDialogue.backgroundImage.name}");
        }
        else
        {
            Debug.LogWarning("No background image in dialogue data!");
        }

        dialogueBox.SetActive(true);
        Debug.Log($"DialogueBox activated, showing {currentDialogue.dialogueLines.Count} lines");
        DisplayNextLine();
    }

    public void DisplayNextLine()
    {
        ClearChoices();
        isShowingChoices = false;

        if (currentLineIndex >= currentDialogue.dialogueLines.Count)
        {
            if (currentDialogue.choices.Count > 0)
            {
                ShowChoices();
                isShowingChoices = true;
            }
            else if (!string.IsNullOrEmpty(currentDialogue.autoNextLabel))
            {
                // Auto-continue to next scene
                Debug.Log($"Auto-continuing to: {currentDialogue.autoNextLabel}");
                StoryDataEntry nextStory = StoryDatabase.Instance.GetScene(currentDialogue.autoNextLabel);
                if (nextStory != null)
                {
                    LoadStoryScene(nextStory);
                }
                else
                {
                    Debug.LogWarning($"Next scene not found: {currentDialogue.autoNextLabel}");
                    EndDialogue();
                }
            }
            else
            {
                EndDialogue();
            }
            return;
        }

        DialogueLine line = currentDialogue.dialogueLines[currentLineIndex];
        
        if (line.character != null)
        {
            characterNameText.text = line.character.name;
            characterNameText.color = line.character.textColor;
            
            if (line.character.portrait != null)
            {
                characterPortrait.sprite = line.character.portrait;
                characterPortrait.color = Color.white;
                Debug.Log($"Character portrait displayed: {line.character.name}");
            }
            else
            {
                characterPortrait.sprite = null;
                characterPortrait.color = new Color(1, 1, 1, 0);
            }
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            Debug.Log("Stopped previous typing coroutine");
        }

        typingCoroutine = StartCoroutine(TypeText(line));
        currentLineIndex++;
    }

    private IEnumerator TypeText(DialogueLine line)
    {
        isTyping = true;
        dialogueText.text = "";
        Debug.Log($"TypeText started for: {line.character?.name} - {line.text.Substring(0, Math.Min(50, line.text.Length))}...");
        
        int textSpeed = line.character != null ? line.character.textSpeed : 25;
        float delay = 1f / textSpeed;

        foreach (char letter in line.text)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
        Debug.Log($"TypeText finished. Final text length: {dialogueText.text.Length}");
        
        // Check if this was the last line and should auto-continue
        if (currentLineIndex >= currentDialogue.dialogueLines.Count && 
            !string.IsNullOrEmpty(currentDialogue.autoNextLabel))
        {
            yield return new WaitForSeconds(1.5f); // Wait 1.5 seconds before auto-continue
            Debug.Log($"Auto-continuing after delay to: {currentDialogue.autoNextLabel}");
            
            StoryDataEntry nextStory = StoryDatabase.Instance.GetScene(currentDialogue.autoNextLabel);
            if (nextStory != null)
            {
                LoadStoryScene(nextStory);
            }
        }
    }

    private void ShowChoices()
    {
        dialogueText.text = "";
        characterNameText.text = "";

        Debug.Log($"ShowChoices: Displaying {currentDialogue.choices.Count} choices");

        foreach (Choice choice in currentDialogue.choices)
        {
            Choice currentChoice = choice; // Capture for lambda
            GameObject button = Instantiate(choiceButtonPrefab, choiceContainer);
            button.SetActive(true);
            
            TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = currentChoice.text;
            }
            else
            {
                Debug.LogError("Button text component not found!");
            }
            
            Button btn = button.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => {
                    Debug.Log($"Button clicked: {currentChoice.text}");
                    OnChoiceSelected(currentChoice);
                });
            }
            else
            {
                Debug.LogError("Button component not found!");
            }
        }
    }

    private void OnChoiceSelected(Choice choice)
    {
        Debug.Log($"OnChoiceSelected called: {choice.text}");
        isShowingChoices = false;
        ClearChoices();
        
        // Log decision if SaveSystem exists
        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.LogDecision(choice.text);
        }
        else
        {
            Debug.LogWarning("SaveSystem not found, decision not logged");
        }
        
        // nextSceneName is actually a StoryDatabase label, not a Unity scene
        if (!string.IsNullOrEmpty(choice.nextSceneName))
        {
            // Try to load from StoryDatabase first
            StoryDataEntry nextStory = StoryDatabase.Instance.GetScene(choice.nextSceneName);
            
            if (nextStory != null)
            {
                // Continue story
                Debug.Log($"Loading next story scene: {choice.nextSceneName}");
                LoadStoryScene(nextStory);
            }
            else
            {
                // Fallback: try loading as Unity scene (for special scenes like 3D world)
                Debug.Log($"Story scene not found, trying Unity scene: {choice.nextSceneName}");
                UnityEngine.SceneManagement.SceneManager.LoadScene(choice.nextSceneName);
            }
        }
    }
    
    private void LoadStoryScene(StoryDataEntry storyData)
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
        
        // Set autoNextLabel if no choices but has nextLabel
        if (dialogueData.choices.Count == 0 && !string.IsNullOrEmpty(storyData.nextLabel))
        {
            dialogueData.autoNextLabel = storyData.nextLabel;
            Debug.Log($"Auto-continue set to: {storyData.nextLabel}");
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

        // Start the new dialogue
        StartDialogue(dialogueData);
    }

    private void ClearChoices()
    {
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }
    }

    private void EndDialogue()
    {
        dialogueBox.SetActive(false);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void PlayUIClick()
    {
        if (uiClickClip != null) sfxSource.PlayOneShot(uiClickClip);
    }

    public void PlayUIHover()
    {
        if (uiHoverClip != null) sfxSource.PlayOneShot(uiHoverClip);
    }

    public void PlayUIConfirm()
    {
        if (uiConfirmClip != null) sfxSource.PlayOneShot(uiConfirmClip);
    }

    public void PlayUICancel()
    {
        if (uiCancelClip != null) sfxSource.PlayOneShot(uiCancelClip);
    }

    public void PlayUIError()
    {
        if (uiErrorClip != null) sfxSource.PlayOneShot(uiErrorClip);
    }

    public void PlayMainTheme()
    {
        if (mainThemeClip != null)
        {
            musicSource.clip = mainThemeClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayExplorationMusic()
    {
        if (explorationClip != null)
        {
            musicSource.clip = explorationClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayBossMusic()
    {
        if (bossClip != null)
        {
            musicSource.clip = bossClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                StopCoroutine(typingCoroutine);
                dialogueText.text = currentDialogue.dialogueLines[currentLineIndex - 1].text;
                isTyping = false;
                Debug.Log($"Text completed instantly: {dialogueText.text.Substring(0, Math.Min(30, dialogueText.text.Length))}...");
            }
            else if (!isShowingChoices)
            {
                DisplayNextLine();
            }
        }
    }
}
