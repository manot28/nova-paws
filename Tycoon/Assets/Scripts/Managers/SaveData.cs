
using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // Save format version
    public int saveVersion = 1;

    // Economy
    public int moneyCh = 0;
    public int moneyRs = 0;

    // Base
    public int baseLevel = 1;

    // Offline earnings
    public string lastSaveTime = "";

    // Tutorial
    public bool hasCompletedTutorial = false;

    // Inventory
    public List<SavedInventoryItem> inventory =
        new List<SavedInventoryItem>();

    // Buildings
    public List<SavedBuildingData> placedBuildings =
        new List<SavedBuildingData>();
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

    public float posX;
    public float posY;
    public float posZ;

    public int buildingLevel;
}
