
using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private string savePath;
    private bool isLoaded = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(
            Application.persistentDataPath,
            "savegame.json"
        );
    }

    private void Start()
    {
        LoadGame();
    }

    // 1. Collect game data
    private SaveData CollectData()
    {
        SaveData data = new SaveData();

        data.moneyCh = GameController.Instance.MoneyCh;
        data.moneyRs = GameController.Instance.MoneyRs;

        data.baseLevel = BaseManager.Instance.CurrentBaseLevel;
        GameManager.Instance.CollectInventory(data);
        data.lastSaveTime = DateTime.UtcNow.Ticks.ToString();

        return data;
    }

    // 2. Save data to JSON
    public void SaveGame()
    {
        if (!isLoaded)
        {
            Debug.LogWarning("Cannot save before loading!");
            return;
        }

        if (GameController.Instance == null ||
            BaseManager.Instance == null)
        {
            Debug.LogWarning("Managers are not ready!");
            return;
        }

        try
        {
            SaveData data = CollectData();

            string json = JsonUtility.ToJson(data, true);

            File.WriteAllText(savePath, json);

            Debug.Log("Game saved successfully: " + savePath);
        }
        catch (Exception e)
        {
            Debug.LogError("Save failed: " + e);
        }
    }

    // 3. Load JSON data
    public void LoadGame()
    {
        if (isLoaded)
            return;

        if (GameController.Instance == null ||
            BaseManager.Instance == null)
        {
            Debug.LogError("Cannot load: Managers are missing!");
            return;
        }

        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);

                SaveData data = JsonUtility.FromJson<SaveData>(json);

                if (data == null)
                    throw new Exception("Save data is null!");

                ApplyData(data);

                Debug.Log("Game loaded successfully!");
            }
            else
            {
                Debug.Log("No save found. Starting a new game!");
            }

            isLoaded = true;
        }
        catch (Exception e)
        {
            Debug.LogError("Load failed: " + e);
        }
    }

    // 4. Apply loaded data to game managers
    private void ApplyData(SaveData data)
    {
        GameController.Instance.MoneyCh = data.moneyCh;
        GameController.Instance.MoneyRs = data.moneyRs;

        GameController.Instance.RefreshMoneyUI();

        BaseManager.Instance.LoadBaseLevel(data.baseLevel); 
        GameManager.Instance.RestoreInventory(data);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
}
