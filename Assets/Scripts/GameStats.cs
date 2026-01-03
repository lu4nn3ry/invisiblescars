using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameStats : MonoBehaviour
{
    private static GameStats instance;
    public static GameStats Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("GameStats");
                instance = go.AddComponent<GameStats>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    // Stats
    public int relationshipLevel = 50;
    public int freedomMeter = 50;
    public int resistanceLevel = 0;
    public int ellysaIntervention = 0;
    public int loopCount = 0;

    // Player choice
    public string selectedCharacter = ""; // "Mia" or "Fernando"
    public List<string> choiceHistory = new List<string>();

    private GameObject hudPanel;
    private Text relationshipText;
    private Text freedomText;
    private Text resistanceText;
    private Text loopText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ModifyStat(string stat, int value)
    {
        switch (stat.ToLower())
        {
            case "relationship":
                relationshipLevel = Mathf.Clamp(relationshipLevel + value, 0, 100);
                Debug.Log($"Relationship: {relationshipLevel}");
                break;
            case "freedom":
                freedomMeter = Mathf.Clamp(freedomMeter + value, 0, 100);
                Debug.Log($"Freedom: {freedomMeter}");
                CheckEllysaIntervention();
                break;
            case "resistance":
                resistanceLevel = Mathf.Clamp(resistanceLevel + value, 0, 100);
                Debug.Log($"Resistance: {resistanceLevel}");
                break;
            case "loop":
                loopCount++;
                Debug.Log($"Loop Count: {loopCount}");
                break;
        }
        UpdateHUD();
    }

    public void LogChoice(string choice)
    {
        choiceHistory.Add(choice);
        Debug.Log($"Choice logged: {choice}");
    }

    private void CheckEllysaIntervention()
    {
        // If freedom drops too low, Ellysa might intervene
        if (freedomMeter < 30 && Random.value > 0.7f)
        {
            ellysaIntervention++;
            Debug.Log("⚠️ ELLYSA INTERVENTION TRIGGERED!");
            // Could trigger special scenes here
        }
    }

    public void CreateHUD(Canvas canvas)
    {
        // HUD Panel (top-right corner)
        hudPanel = new GameObject("StatsHUD");
        hudPanel.transform.SetParent(canvas.transform, false);
        
        RectTransform hudRect = hudPanel.AddComponent<RectTransform>();
        hudRect.anchorMin = new Vector2(1, 1);
        hudRect.anchorMax = new Vector2(1, 1);
        hudRect.pivot = new Vector2(1, 1);
        hudRect.anchoredPosition = new Vector2(-20, -20);
        hudRect.sizeDelta = new Vector2(300, 200);
        
        Image hudBg = hudPanel.AddComponent<Image>();
        hudBg.color = new Color(0, 0, 0, 0.7f);

        // Create stat texts
        CreateStatText(hudPanel, "Relacionamento", relationshipLevel, new Vector2(0, -30), out relationshipText, new Color(1f, 0.4f, 0.4f));
        CreateStatText(hudPanel, "Liberdade", freedomMeter, new Vector2(0, -70), out freedomText, new Color(0.4f, 0.8f, 1f));
        CreateStatText(hudPanel, "Resistência", resistanceLevel, new Vector2(0, -110), out resistanceText, new Color(0.4f, 1f, 0.4f));
        CreateStatText(hudPanel, "Loops", loopCount, new Vector2(0, -150), out loopText, new Color(1f, 0.4f, 1f));
        
        UpdateHUD();
    }

    private void CreateStatText(GameObject parent, string label, int value, Vector2 position, out Text textComponent, Color color)
    {
        GameObject statObj = new GameObject(label + "Stat");
        statObj.transform.SetParent(parent.transform, false);
        
        RectTransform rect = statObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(280, 30);
        
        Text text = statObj.AddComponent<Text>();
        text.text = $"{label}: {value}";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 18;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleLeft;
        
        textComponent = text;
    }

    public void UpdateHUD()
    {
        if (relationshipText != null) relationshipText.text = $"Relacionamento: {relationshipLevel}";
        if (freedomText != null) freedomText.text = $"Liberdade: {freedomMeter}";
        if (resistanceText != null) resistanceText.text = $"Resistência: {resistanceLevel}";
        if (loopText != null) loopText.text = $"Loops: {loopCount}";
    }

    public void HideHUD()
    {
        if (hudPanel != null) hudPanel.SetActive(false);
    }

    public void ShowHUD()
    {
        if (hudPanel != null) hudPanel.SetActive(true);
    }

    public void ResetStats()
    {
        relationshipLevel = 50;
        freedomMeter = 50;
        resistanceLevel = 0;
        ellysaIntervention = 0;
        loopCount = 0;
        choiceHistory.Clear();
        UpdateHUD();
    }
}
