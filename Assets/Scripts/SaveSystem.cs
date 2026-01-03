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

    public void LogDecision(string decision)
    {
        currentSave.ellysaHistory.Add($"{DateTime.Now}: {decision}");
        SaveGame();
    }

    public CharacterStatus GetMiaStatus() => currentSave.miaStatus;
    public CharacterStatus GetFernandoStatus() => currentSave.fernandoStatus;
    public List<string> GetEllysaHistory() => currentSave.ellysaHistory;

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
