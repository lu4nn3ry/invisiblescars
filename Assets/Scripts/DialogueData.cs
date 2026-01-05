using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Character
{
    public string name;
    public Color textColor;
    public Sprite portrait;
    public int textSpeed = 25;
}

[System.Serializable]
public class DialogueLine
{
    public Character character;
    public string text;
    public AudioClip voiceClip;
}

[System.Serializable]
public class Choice
{
    public string text;
    public string nextSceneName;
}

[CreateAssetMenu(fileName = "NewDialogueData", menuName = "Visual Novel/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();
    public List<Choice> choices = new List<Choice>();
    public AudioClip backgroundMusic;
    public Sprite backgroundImage;
    public string autoNextLabel; // For automatic continuation when no choices
}
