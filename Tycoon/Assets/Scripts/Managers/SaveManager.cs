
using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    [SerializeField] private PlacementSystem placementSystem;
    private string savePath;
    private bool isLoaded = false;

    public float prestigeMultiplier;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "savegame.json");
    }

    private System.Collections.IEnumerator Start()
    {
        yield return null;

        while (placementSystem == null || !placementSystem.IsReady || GameManager.Instance == null || GameController.Instance == null || BaseManager.Instance == null)
        {
            yield return null;
        }

        LoadGame();
    }

    private SaveData CollectData()
    {
        SaveData data = new SaveData();

        data.moneyCh = GameController.Instance.MoneyCh;
        data.moneyRs = GameController.Instance.MoneyRs;
        data.baseLevel = BaseManager.Instance.CurrentBaseLevel;
        
        GameManager.Instance.CollectTutorialData(data);

        GameManager.Instance.CollectInventory(data);
        placementSystem.CollectBuildings(data);

        data.lastSaveTime = DateTime.UtcNow.Ticks.ToString();

        return data;
    }

    public void SaveGame()
    {
        if (!isLoaded)
            return;

        if (GameController.Instance == null || BaseManager.Instance == null)
            return;

        try
        {
            SaveData data = CollectData();

            string json = JsonUtility.ToJson(data, true);

            File.WriteAllText(savePath, json);

            Debug.Log("game saved " + savePath);
        }
        catch (Exception e)
        {
            Debug.LogError("save failed " + e);
        }
    }

    public void LoadGame()
    {
        if (isLoaded)
            return;

        if (GameController.Instance == null || BaseManager.Instance == null)
        {
            return;
        }

        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);

                SaveData data = JsonUtility.FromJson<SaveData>(json);

                if (data == null)
                    throw new Exception("savedata null");

                ApplyData(data);

                Debug.Log("game loaded");
            }
            else
            {
                Debug.Log("No save found/ new game");
            }

            isLoaded = true;
        }
        catch (Exception e)
        {
            Debug.LogError("Load failed " + e);
        }
    }

    private void ApplyData(SaveData data)
    {
        GameController.Instance.MoneyCh = data.moneyCh;
        GameController.Instance.MoneyRs = data.moneyRs;
        GameController.Instance.RefreshMoneyUI();

        BaseManager.Instance.LoadBaseLevel(data.baseLevel);
        GameManager.Instance.RestoreTutorialData(data);
        GameManager.Instance.RestoreInventory(data);
        placementSystem.RestoreBuildings(data);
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

    public void ResetGame()
    {
        try
        {
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
                Debug.Log("Savefile deleted");
            }
            prestigeMultiplier = CalculatePrestigeMultiplier(); 

            if (GameController.Instance != null)
            {
                GameController.Instance.MoneyCh = 0;
                GameController.Instance.MoneyRs = 0;
                GameController.Instance.RefreshMoneyUI();
            }

            if (BaseManager.Instance != null)
            {
                BaseManager.Instance.LoadBaseLevel(1);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestoreInventory(new SaveData());
            }

            if (placementSystem != null)
            {
                placementSystem.ClearAllBuildings();
            }

            Debug.Log("game progress reset");
        }
        catch (Exception e)
        {
            Debug.LogError("failed to reset " + e);
        }
    }

    private float CalculatePrestigeMultiplier()
    {
        return 1;
    }
}
