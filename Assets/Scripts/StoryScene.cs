using UnityEngine;

[CreateAssetMenu(fileName = "NewStoryScene", menuName = "Visual Novel/Story Scene")]
public class StoryScene : ScriptableObject
{
    public string sceneName;
    public Sprite backgroundImage;
    public AudioClip backgroundMusic;
    public DialogueLine[] dialogueLines;
    public StoryChoice[] choices;
}

[System.Serializable]
public class StoryChoice
{
    public string choiceText;
    public StoryScene nextScene;
    public string decisionTag;
}
