using UnityEngine;
using System.Collections.Generic;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;

public class JSONStoryImporter : EditorWindow
{
    [MenuItem("Tools/Import Story from JSON")]
    static void Init()
    {
        JSONStoryImporter window = (JSONStoryImporter)GetWindow(typeof(JSONStoryImporter));
        window.Show();
    }

    void OnGUI()
    {
        GUILayout.Label("JSON Story Importer", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Import All Story Scenes"))
        {
            ImportStory();
        }
        
        EditorGUILayout.HelpBox(
            "This will import the converted story from:\n" +
            "Assets/StoryData/Converted/combined_story.json\n\n" +
            "Creates DialogueData assets in:\n" +
            "Assets/StoryData/Scenes/",
            MessageType.Info);
    }

    void ImportStory()
    {
        string jsonPath = "Assets/StoryData/Converted/combined_story.json";
        string outputPath = "Assets/StoryData/Scenes/";
        
        if (!File.Exists(jsonPath))
        {
            EditorUtility.DisplayDialog("Error", "JSON file not found at: " + jsonPath, "OK");
            return;
        }
        
        // Create output directory
        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }
        
        // Load JSON
        string jsonText = File.ReadAllText(jsonPath);
        StoryData storyData = JsonUtility.FromJson<StoryData>(jsonText);
        
        int imported = 0;
        
        foreach (SceneData sceneData in storyData.scenes)
        {
            // Create DialogueData asset
            DialogueData dialogueData = ScriptableObject.CreateInstance<DialogueData>();
            dialogueData.dialogueLines = new List<DialogueLine>();
            dialogueData.choices = new List<Choice>();
            
            // Add narrator lines first
            foreach (string narrator in sceneData.narrator)
            {
                DialogueLine line = new DialogueLine
                {
                    character = null, // Narrator has no character
                    text = narrator
                };
                dialogueData.dialogueLines.Add(line);
            }
            
            // Add character dialogues
            foreach (DialogueEntry entry in sceneData.dialogues)
            {
                Character character = CreateCharacter(entry.character);
                
                DialogueLine line = new DialogueLine
                {
                    character = character,
                    text = entry.text
                };
                dialogueData.dialogueLines.Add(line);
            }
            
            // Add choices
            foreach (ChoiceData choiceData in sceneData.choices)
            {
                Choice choice = new Choice
                {
                    text = choiceData.text,
                    nextSceneName = choiceData.jump ?? ""
                };
                dialogueData.choices.Add(choice);
            }
            
            // Try to load background
            if (!string.IsNullOrEmpty(sceneData.background))
            {
                Sprite bg = Resources.Load<Sprite>("Images/" + sceneData.background);
                if (bg != null)
                {
                    dialogueData.backgroundImage = bg;
                }
            }
            
            // Try to load music
            if (!string.IsNullOrEmpty(sceneData.music))
            {
                AudioClip music = Resources.Load<AudioClip>("Audio/" + sceneData.music);
                if (music != null)
                {
                    dialogueData.backgroundMusic = music;
                }
            }
            
            // Save asset
            string assetPath = $"{outputPath}{sceneData.label}.asset";
            AssetDatabase.CreateAsset(dialogueData, assetPath);
            imported++;
            
            Debug.Log($"Created: {assetPath}");
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        EditorUtility.DisplayDialog("Import Complete", 
            $"Successfully imported {imported} scenes!\n\n" +
            $"Total dialogues: {storyData.metadata.total_dialogues}\n" +
            $"Total choices: {storyData.metadata.total_choices}",
            "OK");
    }

    Character CreateCharacter(string name)
    {
        Character character = new Character();
        character.name = name;
        
        switch (name)
        {
            case "Mia":
                character.textColor = HexToColor("#8A2BE2");
                character.textSpeed = 25;
                character.portrait = Resources.Load<Sprite>("Images/mia");
                break;
            case "Fernando":
                character.textColor = HexToColor("#00BFFF");
                character.textSpeed = 25;
                character.portrait = Resources.Load<Sprite>("Images/fernando");
                break;
            case "Ellysa":
                character.textColor = HexToColor("#FF1493");
                character.textSpeed = 10;
                character.portrait = Resources.Load<Sprite>("Images/ellysa");
                break;
        }
        
        return character;
    }

    Color HexToColor(string hex)
    {
        hex = hex.Replace("#", "");
        byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
        byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
        byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
        return new Color32(r, g, b, 255);
    }
}

// JSON data structures
[System.Serializable]
public class StoryData
{
    public List<SceneData> scenes;
    public StoryMetadata metadata;
}

[System.Serializable]
public class StoryMetadata
{
    public int total_scenes;
    public int total_dialogues;
    public int total_choices;
}

[System.Serializable]
public class SceneData
{
    public string label;
    public string background;
    public string music;
    public List<DialogueEntry> dialogues;
    public List<ChoiceData> choices;
    public List<string> jumps;
    public List<string> narrator;
}

[System.Serializable]
public class DialogueEntry
{
    public string character;
    public string text;
}

[System.Serializable]
public class ChoiceData
{
    public string text;
    public string jump;
    public List<VariableData> variables;
}

[System.Serializable]
public class VariableData
{
    public string name;
    public string value;
}

#endif
