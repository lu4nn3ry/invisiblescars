using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class CharacterStatus
{
    public int progresso;
    public List<string> decisoes = new List<string>();
}

[System.Serializable]
public class SaveData
{
    public CharacterStatus miaStatus;
    public CharacterStatus fernandoStatus;
    public List<string> ellysaHistory = new List<string>();
    
    // Core stats
    public int relationshipLevel = 50;
    public int freedomMeter = 50;
    public int resistanceLevel = 0;
    public int ellysaIntervention = 0;
    public int loopCount = 0;
    
    // Advanced stats
    public int allianceStrength = 0;
    public int empathyLevel = 0;
    public int globalImpact = 0;
    public int sacrificeWillingness = 50;
    public int collaborationStat = 0;
    public int jealousyLevel = 0;
    public int dependencyLevel = 50;
    public int abuseLevel = 0;
    public int moralWeight = 0;
    public int secretsCount = 0;
    public int ellysaMemoryFragments = 0;
    public int entitiesAwareness = 0;
    
    // Route tracking
    public string ato2Ending = "";
    public string ato3Stance = "";
    public string ato3Choice = "";
    public string selectedCharacter = "";
    
    // ===== SISTEMA DE PERFIL COMPORTAMENTAL =====
    public int impulsiveScore = 0;
    public int reflectiveScore = 0;
    public int evasiveScore = 0;
    public string dominantProfile = "neutral";
    
    // History tracking
    public List<string> choiceHistory = new List<string>();
    public int totalPlaythroughs = 0;
    public List<string> unlockedEndings = new List<string>();
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private SaveData currentSave;
    private string savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        savePath = Path.Combine(Application.persistentDataPath, "savegame.json");
        LoadGame();
    }

    public void SaveGame()
    {
        // Sync stats from GameStats if it exists
        if (GameStats.Instance != null)
        {
            SyncFromGameStats();
        }
        
        string json = JsonUtility.ToJson(currentSave, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Game saved to: " + savePath);
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            currentSave = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Game loaded from: " + savePath);
            
            // Sync to GameStats if it exists
            if (GameStats.Instance != null)
            {
                SyncToGameStats();
            }
        }
        else
        {
            currentSave = new SaveData
            {
                miaStatus = new CharacterStatus(),
                fernandoStatus = new CharacterStatus()
            };
            Debug.Log("No save file found, created new save data");
        }
    }

    private void SyncFromGameStats()
    {
        var stats = GameStats.Instance;
        currentSave.relationshipLevel = stats.relationshipLevel;
        currentSave.freedomMeter = stats.freedomMeter;
        currentSave.resistanceLevel = stats.resistanceLevel;
        currentSave.ellysaIntervention = stats.ellysaIntervention;
        currentSave.loopCount = stats.loopCount;
        currentSave.allianceStrength = stats.allianceStrength;
        currentSave.empathyLevel = stats.empathyLevel;
        currentSave.globalImpact = stats.globalImpact;
        currentSave.sacrificeWillingness = stats.sacrificeWillingness;
        currentSave.collaborationStat = stats.collaborationStat;
        currentSave.jealousyLevel = stats.jealousyLevel;
        currentSave.dependencyLevel = stats.dependencyLevel;
        currentSave.abuseLevel = stats.abuseLevel;
        currentSave.moralWeight = stats.moralWeight;
        currentSave.secretsCount = stats.secretsCount;
        currentSave.ellysaMemoryFragments = stats.ellysaMemoryFragments;
        currentSave.entitiesAwareness = stats.entitiesAwareness;
        currentSave.ato2Ending = stats.ato2Ending;
        currentSave.ato3Stance = stats.ato3Stance;
        currentSave.ato3Choice = stats.ato3Choice;
        currentSave.selectedCharacter = stats.selectedCharacter;
        currentSave.choiceHistory = new List<string>(stats.choiceHistory);
        // Perfil comportamental
        currentSave.impulsiveScore = stats.impulsiveScore;
        currentSave.reflectiveScore = stats.reflectiveScore;
        currentSave.evasiveScore = stats.evasiveScore;
        currentSave.dominantProfile = stats.dominantProfile;
    }

    private void SyncToGameStats()
    {
        var stats = GameStats.Instance;
        stats.relationshipLevel = currentSave.relationshipLevel;
        stats.freedomMeter = currentSave.freedomMeter;
        stats.resistanceLevel = currentSave.resistanceLevel;
        stats.ellysaIntervention = currentSave.ellysaIntervention;
        stats.loopCount = currentSave.loopCount;
        stats.allianceStrength = currentSave.allianceStrength;
        stats.empathyLevel = currentSave.empathyLevel;
        stats.globalImpact = currentSave.globalImpact;
        stats.sacrificeWillingness = currentSave.sacrificeWillingness;
        stats.collaborationStat = currentSave.collaborationStat;
        stats.jealousyLevel = currentSave.jealousyLevel;
        stats.dependencyLevel = currentSave.dependencyLevel;
        stats.abuseLevel = currentSave.abuseLevel;
        stats.moralWeight = currentSave.moralWeight;
        stats.secretsCount = currentSave.secretsCount;
        stats.ellysaMemoryFragments = currentSave.ellysaMemoryFragments;
        stats.entitiesAwareness = currentSave.entitiesAwareness;
        stats.ato2Ending = currentSave.ato2Ending;
        stats.ato3Stance = currentSave.ato3Stance;
        stats.ato3Choice = currentSave.ato3Choice;
        stats.selectedCharacter = currentSave.selectedCharacter;
        stats.choiceHistory = new List<string>(currentSave.choiceHistory);
        // Perfil comportamental
        stats.impulsiveScore = currentSave.impulsiveScore;
        stats.reflectiveScore = currentSave.reflectiveScore;
        stats.evasiveScore = currentSave.evasiveScore;
        stats.dominantProfile = currentSave.dominantProfile;
    }

    public void LogDecision(string decision)
    {
        currentSave.ellysaHistory.Add($"{DateTime.Now}: {decision}");
        currentSave.choiceHistory.Add(decision);
        SaveGame();
    }

    public void UnlockEnding(string endingName)
    {
        if (!currentSave.unlockedEndings.Contains(endingName))
        {
            currentSave.unlockedEndings.Add(endingName);
            Debug.Log($"🏆 Ending Unlocked: {endingName}");
            SaveGame();
        }
    }

    public void IncrementPlaythrough()
    {
        currentSave.totalPlaythroughs++;
        SaveGame();
    }

    public CharacterStatus GetMiaStatus() => currentSave.miaStatus;
    public CharacterStatus GetFernandoStatus() => currentSave.fernandoStatus;
    public List<string> GetEllysaHistory() => currentSave.ellysaHistory;
    public int GetTotalPlaythroughs() => currentSave.totalPlaythroughs;
    public List<string> GetUnlockedEndings() => currentSave.unlockedEndings;
    public SaveData GetCurrentSave() => currentSave;

    public void UpdateMiaProgress(int progress)
    {
        currentSave.miaStatus.progresso = progress;
        SaveGame();
    }

    public void UpdateFernandoProgress(int progress)
    {
        currentSave.fernandoStatus.progresso = progress;
        SaveGame();
    }
}
