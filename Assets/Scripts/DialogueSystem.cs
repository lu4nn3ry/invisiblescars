using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueSystem : MonoBehaviour
{
    private void Start()
    {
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

        // Start DialogueManager with story data
        if (DialogueManager.Instance != null)
        {
            LoadStoryIntoDialogueManager(storyData);
        }
        else
        {
            Debug.LogError("DialogueManager not found! Make sure it exists in the scene.");
        }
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

        // Load background sprite
        if (!string.IsNullOrEmpty(storyData.background))
        {
            Sprite bg = Resources.Load<Sprite>("Backgrounds/" + storyData.background);
            if (bg == null) bg = Resources.Load<Sprite>("Images/" + storyData.background);
            dialogueData.backgroundImage = bg;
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
