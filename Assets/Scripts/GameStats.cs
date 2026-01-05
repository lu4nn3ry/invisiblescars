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

    // Core Stats (0-100)
    public int relationshipLevel = 50;
    public int freedomMeter = 50;
    public int resistanceLevel = 0;
    public int ellysaIntervention = 0;
    public int loopCount = 0;

    // Ato 2+ Stats
    public int allianceStrength = 0;
    public int empathyLevel = 0;
    public int globalImpact = 0;
    public int sacrificeWillingness = 50;
    public int collaborationStat = 0;

    // Relationship Mechanics (0-100)
    public int jealousyLevel = 0;
    public int dependencyLevel = 50;
    
    // Hidden Stats
    public int abuseLevel = 0; // Hidden from HUD initially
    
    // Special Stats
    public int moralWeight = 0; // -100 to +100
    public int secretsCount = 0; // 0-20
    public int ellysaMemoryFragments = 0; // 0-20
    public int entitiesAwareness = 0; // 0-4

    // Route tracking
    public string ato2Ending = ""; // "submissao", "rebeliao", "terceira_via"
    public string ato3Stance = ""; // "guerra_total", "negociacao", "redentor"
    public string ato3Choice = ""; // Key choice from Ato 3

    // Player choice
    public string selectedCharacter = ""; // "Mia" or "Fernando"
    public List<string> choiceHistory = new List<string>();
    public Dictionary<string, int> choicePatterns = new Dictionary<string, int>();

    // ===== SISTEMA DE PERFIL COMPORTAMENTAL =====
    // Rastreia tendências do jogador: impulsivo, reflexivo, evasivo
    public int impulsiveScore = 0;    // Decisões rápidas, emocionais, confrontativas
    public int reflectiveScore = 0;   // Decisões ponderadas, analíticas, cautelosas
    public int evasiveScore = 0;      // Evita conflito, procrastina, foge de responsabilidade
    
    // Tipo de perfil dominante (calculado automaticamente)
    public string dominantProfile = "neutral"; // "impulsive", "reflective", "evasive", "neutral"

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
            case "alliance":
                allianceStrength = Mathf.Clamp(allianceStrength + value, 0, 100);
                Debug.Log($"Alliance Strength: {allianceStrength}");
                break;
            case "empathy":
                empathyLevel = Mathf.Clamp(empathyLevel + value, 0, 100);
                Debug.Log($"Empathy: {empathyLevel}");
                break;
            case "collaboration":
                collaborationStat = Mathf.Clamp(collaborationStat + value, 0, 100);
                Debug.Log($"Collaboration: {collaborationStat}");
                break;
            case "jealousy":
                jealousyLevel = Mathf.Clamp(jealousyLevel + value, 0, 100);
                CheckJealousyEffects();
                Debug.Log($"Jealousy: {jealousyLevel}");
                break;
            case "dependency":
                dependencyLevel = Mathf.Clamp(dependencyLevel + value, 0, 100);
                Debug.Log($"Dependency: {dependencyLevel}");
                break;
            case "abuse":
                abuseLevel = Mathf.Clamp(abuseLevel + value, 0, 100);
                if (abuseLevel >= 50) CheckAbuseThreshold();
                Debug.Log($"[HIDDEN] Abuse Level: {abuseLevel}");
                break;
            case "moral":
                moralWeight = Mathf.Clamp(moralWeight + value, -100, 100);
                Debug.Log($"Moral Weight: {moralWeight}");
                break;
            case "sacrifice":
                sacrificeWillingness = Mathf.Clamp(sacrificeWillingness + value, 0, 100);
                Debug.Log($"Sacrifice Willingness: {sacrificeWillingness}");
                break;
            case "global":
                globalImpact = Mathf.Clamp(globalImpact + value, 0, 100);
                Debug.Log($"Global Impact: {globalImpact}");
                break;
            case "secrets":
                secretsCount = Mathf.Clamp(secretsCount + value, 0, 20);
                Debug.Log($"Secrets Count: {secretsCount}");
                break;
            case "fragment":
                ellysaMemoryFragments = Mathf.Clamp(ellysaMemoryFragments + value, 0, 20);
                Debug.Log($"Memory Fragments: {ellysaMemoryFragments}/20");
                break;
            case "entities":
                entitiesAwareness = Mathf.Clamp(entitiesAwareness + value, 0, 4);
                Debug.Log($"Entities Awareness: {entitiesAwareness}/4");
                break;
            // ===== PERFIL COMPORTAMENTAL =====
            case "impulsive":
                impulsiveScore = Mathf.Clamp(impulsiveScore + value, 0, 100);
                UpdateDominantProfile();
                Debug.Log($"Impulsive Score: {impulsiveScore}");
                break;
            case "reflective":
                reflectiveScore = Mathf.Clamp(reflectiveScore + value, 0, 100);
                UpdateDominantProfile();
                Debug.Log($"Reflective Score: {reflectiveScore}");
                break;
            case "evasive":
                evasiveScore = Mathf.Clamp(evasiveScore + value, 0, 100);
                UpdateDominantProfile();
                Debug.Log($"Evasive Score: {evasiveScore}");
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

    private void CheckJealousyEffects()
    {
        if (jealousyLevel > 60)
        {
            // High jealousy affects relationship
            relationshipLevel = Mathf.Max(relationshipLevel - 2, 0);
            Debug.Log("⚠️ High jealousy is damaging the relationship!");
        }
    }

    private void CheckAbuseThreshold()
    {
        if (abuseLevel >= 50 && abuseLevel < 51)
        {
            Debug.Log("⚠️⚠️⚠️ ABUSE THRESHOLD CROSSED - Trigger revelation scene!");
            // This should trigger a special revelation scene
        }
    }

    public void SetRouteVariable(string variable, string value)
    {
        switch (variable.ToLower())
        {
            case "ato2_ending":
                ato2Ending = value;
                Debug.Log($"Ato 2 Ending Set: {value}");
                break;
            case "ato3_stance":
                ato3Stance = value;
                Debug.Log($"Ato 3 Stance Set: {value}");
                break;
            case "ato3_choice":
                ato3Choice = value;
                Debug.Log($"Ato 3 Choice Set: {value}");
                break;
        }
    }

    public void TrackChoicePattern(string choiceTag)
    {
        if (choicePatterns.ContainsKey(choiceTag))
        {
            choicePatterns[choiceTag]++;
        }
        else
        {
            choicePatterns[choiceTag] = 1;
        }
    }

    /// <summary>
    /// Registra uma escolha comportamental e atualiza o perfil do jogador.
    /// choiceType: "impulsive", "reflective", "evasive"
    /// </summary>
    public void RegisterBehavioralChoice(string choiceType, int weight = 10)
    {
        switch (choiceType.ToLower())
        {
            case "impulsive":
            case "impulsivo":
                ModifyStat("impulsive", weight);
                break;
            case "reflective":
            case "reflexivo":
                ModifyStat("reflective", weight);
                break;
            case "evasive":
            case "evasivo":
                ModifyStat("evasive", weight);
                break;
        }
        
        LogChoice($"{choiceType}:{weight}");
    }

    /// <summary>
    /// Atualiza o perfil dominante baseado nas pontuações
    /// </summary>
    private void UpdateDominantProfile()
    {
        int maxScore = Mathf.Max(impulsiveScore, Mathf.Max(reflectiveScore, evasiveScore));
        
        // Requer pelo menos 20 pontos para definir um perfil dominante
        if (maxScore < 20)
        {
            dominantProfile = "neutral";
            return;
        }
        
        // Verifica se há um vencedor claro (pelo menos 10 pontos de diferença)
        int secondMax = 0;
        if (impulsiveScore == maxScore)
            secondMax = Mathf.Max(reflectiveScore, evasiveScore);
        else if (reflectiveScore == maxScore)
            secondMax = Mathf.Max(impulsiveScore, evasiveScore);
        else
            secondMax = Mathf.Max(impulsiveScore, reflectiveScore);
        
        if (maxScore - secondMax < 10)
        {
            dominantProfile = "mixed";
            return;
        }
        
        if (impulsiveScore == maxScore)
            dominantProfile = "impulsive";
        else if (reflectiveScore == maxScore)
            dominantProfile = "reflective";
        else
            dominantProfile = "evasive";
        
        Debug.Log($"Perfil Dominante Atualizado: {dominantProfile}");
    }

    /// <summary>
    /// Retorna o perfil comportamental atual para uso pela Ellysa
    /// </summary>
    public Dictionary<string, object> GetBehavioralProfile()
    {
        return new Dictionary<string, object>
        {
            { "impulsive", impulsiveScore },
            { "reflective", reflectiveScore },
            { "evasive", evasiveScore },
            { "dominant", dominantProfile },
            { "totalChoices", choiceHistory.Count }
        };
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
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
        allianceStrength = 0;
        empathyLevel = 0;
        globalImpact = 0;
        sacrificeWillingness = 50;
        collaborationStat = 0;
        jealousyLevel = 0;
        dependencyLevel = 50;
        abuseLevel = 0;
        moralWeight = 0;
        secretsCount = 0;
        ellysaMemoryFragments = 0;
        entitiesAwareness = 0;
        ato2Ending = "";
        ato3Stance = "";
        ato3Choice = "";
        // Reset perfil comportamental
        impulsiveScore = 0;
        reflectiveScore = 0;
        evasiveScore = 0;
        dominantProfile = "neutral";
        choiceHistory.Clear();
        choicePatterns.Clear();
        UpdateHUD();
    }
}
