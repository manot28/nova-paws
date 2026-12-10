
using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int saveVersion = 1;
    public int moneyCh = 0;
    public int moneyRs = 0;
    public int hardCurrency = 0;
    public int baseLevel = 1;

    public string lastSaveTime = "";

    public bool hasCompletedTutorial = false;

    public List<SavedInventoryItem> inventory = new List<SavedInventoryItem>();

    public List<SavedBuildingData> placedBuildings = new List<SavedBuildingData>();
}

[Serializable]
public class SavedInventoryItem
{
    public int id;
    public int amount;
}

[Serializable]
public struct SavedBuildingData
{
    public int buildingId;

    public int gridX;
    public int gridY;
    public int gridZ;

    public int buildingLevel;
}
