using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlowManager : MonoBehaviour
{
    private static SceneFlowManager instance;
    public static SceneFlowManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("SceneFlowManager");
                instance = go.AddComponent<SceneFlowManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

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

    // Determine which Ato 3 route to take based on Ato 2 ending
    public string GetAto3Route()
    {
        string ato2Ending = GameStats.Instance.ato2Ending;
        
        switch (ato2Ending)
        {
            case "submissao":
                return "ato3_submissao_vida_perfeita";
            case "rebeliao":
                return "ato3_rebeliao_guerra";
            case "terceira_via":
                return "ato3_terceira_via_busca";
            default:
                Debug.LogWarning("No Ato 2 ending set, defaulting to submissao route");
                return "ato3_submissao_vida_perfeita";
        }
    }

    // Check if scene should be unlocked based on stats
    public bool IsSceneUnlocked(string sceneLabel)
    {
        var stats = GameStats.Instance;

        // Empathy-gated scenes
        if (sceneLabel.Contains("ellysa_backstory") && stats.empathyLevel < 40)
        {
            Debug.Log("Scene locked: Need empathy >= 40");
            return false;
        }

        // Memory fragment requirements
        if (sceneLabel.Contains("transcendence") && stats.ellysaMemoryFragments < 20)
        {
            Debug.Log("Scene locked: Need all 20 memory fragments");
            return false;
        }

        // Entity awareness requirements
        if (sceneLabel.Contains("entity_reveal") && stats.entitiesAwareness < 2)
        {
            Debug.Log("Scene locked: Need entities awareness >= 2");
            return false;
        }

        return true;
    }

    // Determine final ending based on all stats
    public string DetermineEnding()
    {
        var stats = GameStats.Instance;

        Debug.Log("=== ENDING CALCULATION ===");
        Debug.Log($"Relationship: {stats.relationshipLevel}");
        Debug.Log($"Freedom: {stats.freedomMeter}");
        Debug.Log($"Resistance: {stats.resistanceLevel}");
        Debug.Log($"Empathy: {stats.empathyLevel}");
        Debug.Log($"Alliance: {stats.allianceStrength}");
        Debug.Log($"Moral Weight: {stats.moralWeight}");
        Debug.Log($"Memory Fragments: {stats.ellysaMemoryFragments}");
        Debug.Log($"Entities Awareness: {stats.entitiesAwareness}");
        Debug.Log($"Ato 2 Ending: {stats.ato2Ending}");
        Debug.Log($"Ato 3 Stance: {stats.ato3Stance}");
        Debug.Log($"Ato 3 Choice: {stats.ato3Choice}");

        // Priority order: Rarest endings first

        // Final 6: Transcendência (TRUE ENDING)
        if (stats.ellysaMemoryFragments == 20 && stats.empathyLevel >= 80 && stats.entitiesAwareness == 4)
        {
            Debug.Log(">>> ENDING: Transcendência (TRUE ENDING)");
            return "final_transcendencia";
        }

        // Final 7: Recomeço (SECRET ENDING)
        if (stats.loopCount >= 3 && CheckSpecificChoicePattern())
        {
            Debug.Log(">>> ENDING: Recomeço (SECRET)");
            return "final_recomeco";
        }

        // Final 3: Sacrifício Redentor
        if (stats.sacrificeWillingness >= 80 && stats.empathyLevel >= 60 && stats.ato3Choice == "sacrificio_humanidade")
        {
            Debug.Log(">>> ENDING: Sacrifício Redentor");
            return "final_sacrificio_redentor";
        }

        // Final 5: Destruição Mútua (BAD ENDING)
        if (stats.moralWeight < -50 && stats.ato3Stance == "guerra_total" && stats.resistanceLevel >= 70)
        {
            Debug.Log(">>> ENDING: Destruição Mútua (BAD)");
            return "final_destruicao_mutua";
        }

        // Final 1: Liberdade Total
        if (stats.resistanceLevel >= 80 && stats.freedomMeter >= 80 && stats.empathyLevel < 40)
        {
            Debug.Log(">>> ENDING: Liberdade Total");
            return "final_liberdade_total";
        }

        // Final 4: Amor Eterno Aprisionado
        if (stats.relationshipLevel >= 90 && stats.freedomMeter < 30 && stats.ato2Ending == "submissao")
        {
            Debug.Log(">>> ENDING: Amor Eterno Aprisionado");
            return "final_amor_aprisionado";
        }

        // Final 2: Harmonia Negociada (DEFAULT GOOD ENDING)
        if (stats.empathyLevel >= 70 && stats.allianceStrength >= 60 && stats.ato3Stance == "negociacao")
        {
            Debug.Log(">>> ENDING: Harmonia Negociada");
            return "final_harmonia_negociada";
        }

        // Fallback: Harmonia Negociada (if player didn't trigger any specific ending)
        Debug.Log(">>> ENDING: Harmonia Negociada (Default)");
        return "final_harmonia_negociada";
    }

    private bool CheckSpecificChoicePattern()
    {
        // Check for specific pattern across loops
        // For now, simplified check
        var patterns = GameStats.Instance.choicePatterns;
        
        // Example: player must choose "trust partner" at least 3 times across loops
        if (patterns.ContainsKey("trust_partner") && patterns["trust_partner"] >= 3)
        {
            return true;
        }

        return false;
    }

    // Navigate to next scene based on choice
    public void NavigateToScene(string sceneLabel)
    {
        if (IsSceneUnlocked(sceneLabel))
        {
            Debug.Log($"Navigating to scene: {sceneLabel}");
            // TODO: Implement actual scene loading
            // For now, just log
        }
        else
        {
            Debug.LogWarning($"Scene {sceneLabel} is locked!");
        }
    }

    // Get appropriate scene based on character perspective
    public string GetPerspectiveScene(string baseLabel, string character)
    {
        if (character == "Mia")
        {
            return baseLabel + "_mia";
        }
        else if (character == "Fernando")
        {
            return baseLabel + "_fernando";
        }
        return baseLabel;
    }

    // Check if we're at a major branching point
    public bool IsBranchingPoint(string sceneLabel)
    {
        return sceneLabel.Contains("cena8") || 
               sceneLabel.Contains("decisao") || 
               sceneLabel.Contains("teste_supremo");
    }

    // Get stat requirements for scene (for UI display)
    public string GetSceneRequirements(string sceneLabel)
    {
        if (sceneLabel.Contains("ellysa_backstory"))
        {
            return "Requires: Empathy ≥ 40";
        }
        if (sceneLabel.Contains("transcendence"))
        {
            return "Requires: All 20 Memory Fragments";
        }
        if (sceneLabel.Contains("entity_reveal"))
        {
            return "Requires: Entity Awareness ≥ 2";
        }
        return "";
    }
}
