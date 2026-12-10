using UnityEngine;
using System;
using System.IO;

public class SaveManager : MonoBehaviour
{
    /* Handles saving and loading game data to a local file, including mobile auto-saves */

    public ClickerController clickerController;
    public UpgradesManager upgradesManager;
    public LevelManager levelManager;
    public float autoSaveInterval = 15f;        // seconds between automatic saves

    private bool loaded = false;                // stops player saving default values over a real save before loading finishes
    private float timer;
    private float lastSaveTime = -10f;

    private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    private string TempPath => Path.Combine(Application.persistentDataPath, "save.tmp");
    private string BackupPath => Path.Combine(Application.persistentDataPath, "save.bak");

    void Start()
    {
        Load();
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;        // unscaled so it still ticks while the game is paused
        if (timer >= autoSaveInterval)
        {
            timer = 0f;
            Save();
        }
    }

    // --- mobile auto-save triggers ---

    void OnApplicationPause(bool paused)
    {
        if (paused) Save();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) Save();
    }

    void OnApplicationQuit()
    {
        Save();
    }

    // ---- REMINDER: add variables from SaveData.cs to CaptureData() and ApplyData() when adding new things to the game that need saving!!!! ---- 

    private SaveData CaptureData()      // grab the data that needs saving
    {
        SaveData data = new SaveData();

        data.potions = clickerController.gameData.potions;
        data.clickUpgradeLevel = clickerController.gameData.clickUpgradeLevel;
        data.orbUpgradeLevel = clickerController.gameData.orbUpgradeLevel;
        data.totalUpgradesPurchased = clickerController.gameData.totalUpgradesPurchased;
        data.totalCauldronTaps = clickerController.gameData.totalCauldronTaps;
        data.totalPotionsMade = clickerController.gameData.totalPotionsMade;
        data.totalTimesOverheated = clickerController.gameData.totalTimesOverheated;
        data.iceSpellUpgradeLevel = clickerController.gameData.iceSpellUpgradeLevel;
        data.heat = clickerController.heatManager.heat;
        data.playerLevel = clickerController.gameData.playerLevel;
        data.currentEXP = clickerController.gameData.currentEXP;
        data.skillPoints = clickerController.gameData.skillPoints;
        data.totalSkillPointsSpent = clickerController.gameData.totalSkillPointsSpent;

        return data;
    }

    private void ApplyData(SaveData data)
    {
        clickerController.gameData.potions = data.potions;
        clickerController.gameData.clickUpgradeLevel = data.clickUpgradeLevel;
        clickerController.gameData.orbUpgradeLevel = data.orbUpgradeLevel;
        clickerController.gameData.totalUpgradesPurchased = data.totalUpgradesPurchased;
        clickerController.gameData.totalCauldronTaps = data.totalCauldronTaps;
        clickerController.gameData.totalPotionsMade = data.totalPotionsMade;
        clickerController.gameData.totalTimesOverheated = data.totalTimesOverheated;
        clickerController.heatManager.heat = data.heat;
        clickerController.gameData.iceSpellUpgradeLevel = data.iceSpellUpgradeLevel;
        clickerController.gameData.playerLevel = data.playerLevel;
        clickerController.gameData.currentEXP = data.currentEXP;
        clickerController.gameData.skillPoints = data.skillPoints;
        clickerController.gameData.totalSkillPointsSpent = data.totalSkillPointsSpent;

        upgradesManager.UpdateUpgradeUI();
        clickerController.UpdateUI();
        levelManager.RefreshUI();
    }

    public void Save()
    {
        if (!loaded) return;
        if (Time.realtimeSinceStartup - lastSaveTime < 0.5f) return;    // only save once
        lastSaveTime = Time.realtimeSinceStartup;

        try
        {
            SaveData data = CaptureData();
            data.lastSavedUtc = DateTime.UtcNow.ToString("o");

            File.WriteAllText(TempPath, JsonUtility.ToJson(data));

            if (File.Exists(SavePath))
                File.Replace(TempPath, SavePath, BackupPath);
            else
                File.Move(TempPath, SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
        }
    }

    public void Load()
    {
        SaveData data = ReadFile(SavePath) ?? ReadFile(BackupPath);     // fall back to the backup if the main file is bad
        clickerController.heatManager.RefreshOnLoad();      // workaround for manually adjusting heat value on load

        if (data != null)
            ApplyData(data);
        // else: no save found = new game

        loaded = true;
    }

    private SaveData ReadFile(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (Exception e)     // error handling
        {
            Debug.LogWarning("Could not read " + path + ": " + e.Message);
            return null;
        }
    }

    public void DeleteSave()        // mostly for testing, unsure if i should let the player delete their save at whim
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
        if (File.Exists(BackupPath)) File.Delete(BackupPath);
        if (File.Exists(TempPath)) File.Delete(TempPath);

        ApplyData(new SaveData());      // reset the live game to a fresh state, otherwise autosave rewrites the old values
        timer = 0f;
        Debug.Log("Save deleted and game reset");
    }
}