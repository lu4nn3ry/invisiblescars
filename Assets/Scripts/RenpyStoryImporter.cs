using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;

#if UNITY_EDITOR
using UnityEditor;

public class RenpyStoryImporter : EditorWindow
{
    private TextAsset renpyScript;
    private string outputPath = "Assets/StoryData/Scenes/";

    [MenuItem("Tools/Import Ren'Py Story")]
    static void Init()
    {
        RenpyStoryImporter window = (RenpyStoryImporter)EditorWindow.GetWindow(typeof(RenpyStoryImporter));
        window.Show();
    }

    void OnGUI()
    {
        GUILayout.Label("Ren'Py Story Importer", EditorStyles.boldLabel);
        
        renpyScript = (TextAsset)EditorGUILayout.ObjectField("Ren'Py Script", renpyScript, typeof(TextAsset), false);
        outputPath = EditorGUILayout.TextField("Output Path", outputPath);
        
        if (GUILayout.Button("Import Story"))
        {
            if (renpyScript != null)
            {
                ImportStory();
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Please assign a Ren'Py script file", "OK");
            }
        }
        
        EditorGUILayout.HelpBox(
            "Instructions:\n" +
            "1. Drag a .rpy file from Assets/StoryData/ into the field above\n" +
            "2. Click 'Import Story' to parse and create DialogueData assets\n" +
            "3. Manual adjustments may be needed for complex branching",
            MessageType.Info);
    }

    void ImportStory()
    {
        string content = renpyScript.text;
        string[] lines = content.Split('\n');
        
        List<DialogueData> scenes = new List<DialogueData>();
        DialogueData currentScene = null;
        string currentLabel = "";
        
        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            
            // Parse labels (scene markers)
            if (trimmed.StartsWith("label "))
            {
                if (currentScene != null)
                {
                    SaveScene(currentScene, currentLabel);
                }
                
                currentLabel = Regex.Match(trimmed, @"label\s+(\w+)").Groups[1].Value;
                currentScene = ScriptableObject.CreateInstance<DialogueData>();
                currentScene.dialogueLines = new List<DialogueLine>();
            }
            
            // Parse dialogue lines
            if (trimmed.StartsWith("m \"") || trimmed.StartsWith("f \"") || trimmed.StartsWith("e \""))
            {
                if (currentScene != null)
                {
                    Character character = GetCharacter(trimmed[0]);
                    string text = ExtractDialogue(trimmed);
                    
                    DialogueLine dialogueLine = new DialogueLine
                    {
                        character = character,
                        text = text
                    };
                    currentScene.dialogueLines.Add(dialogueLine);
                }
            }
            
            // Parse scene commands
            if (trimmed.StartsWith("scene "))
            {
                string bgName = Regex.Match(trimmed, @"scene\s+(\w+)").Groups[1].Value;
                if (currentScene != null)
                {
                    // Try to load background sprite
                    Sprite bg = Resources.Load<Sprite>("Images/" + bgName);
                    if (bg != null)
                    {
                        currentScene.backgroundImage = bg;
                    }
                }
            }
        }
        
        // Save last scene
        if (currentScene != null)
        {
            SaveScene(currentScene, currentLabel);
        }
        
        EditorUtility.DisplayDialog("Import Complete", $"Imported {scenes.Count} scenes", "OK");
        AssetDatabase.Refresh();
    }

    Character GetCharacter(char charCode)
    {
        // This would ideally load from project character assets
        Character character = new Character();
        switch (charCode)
        {
            case 'm':
                character.name = "Mia";
                character.textColor = new Color(0.54f, 0.17f, 0.89f); // #8A2BE2
                character.textSpeed = 25;
                break;
            case 'f':
                character.name = "Fernando";
                character.textColor = new Color(0f, 0.75f, 1f); // #00BFFF
                character.textSpeed = 25;
                break;
            case 'e':
                character.name = "Ellysa";
                character.textColor = new Color(1f, 0.08f, 0.58f); // #FF1493
                character.textSpeed = 10;
                break;
        }
        return character;
    }

    string ExtractDialogue(string line)
    {
        Match match = Regex.Match(line, @"""(.+?)""");
        return match.Success ? match.Groups[1].Value : "";
    }

    void SaveScene(DialogueData scene, string label)
    {
        if (!System.IO.Directory.Exists(outputPath))
        {
            System.IO.Directory.CreateDirectory(outputPath);
        }
        
        string path = $"{outputPath}{label}.asset";
        AssetDatabase.CreateAsset(scene, path);
        Debug.Log($"Created scene: {path}");
    }
}
#endif
