using UnityEngine;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ObjDataBaseSO database;

    // Tracks unplaced inventory count (available to place)
    private Dictionary<int, int> objInventoryAmount = new();

    // Tracks total count of objects bought/built (Inventory + Placed in world)
    private Dictionary<int, int> totalObjCount = new();

    public event Action<int> OnObjectAmountChanged;

    private int currentBaseLevel = 1;
    public int CurrentBaseLevel => currentBaseLevel;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        // Ensure only one GameManager exists and persists across scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        foreach (ObjectData obj in database.objectsData)
        {
            objInventoryAmount[obj.ID] = 0;
            totalObjCount[obj.ID] = 0;
        }
    }

    public void UnlockObj(int id, int amount)
    {
        if (!CanBuildObject(id) && amount > 0)
        {
            Debug.LogWarning("Building limit reached for ID: " + id);
            return;
        }

        if (!objInventoryAmount.ContainsKey(id))
            objInventoryAmount[id] = 0;

        if (!totalObjCount.ContainsKey(id))
            totalObjCount[id] = 0;

        objInventoryAmount[id] += amount;
        totalObjCount[id] += amount;

        OnObjectAmountChanged?.Invoke(id);
    }

    public void UnlockObject1(int id)
    {
        UnlockObj(id, 1);
    }

    public int GetObjAmount(int id)
    {
        if (objInventoryAmount.TryGetValue(id, out var amount))
            return amount;
        return 0;
    }

    public int GetTotalObjCount(int id)
    {
        if (totalObjCount.TryGetValue(id, out var amount))
            return amount;
        return 0;
    }

    public bool HasObject(int id)
    {
        return GetObjAmount(id) > 0;
    }

    public bool UseObj(int id)
    {
        if (!HasObject(id))
            return false;

        objInventoryAmount[id]--;
        OnObjectAmountChanged?.Invoke(id);
        return true;
    }

    public void RefundOrRemoveObj(int id)
    {
        if (totalObjCount.ContainsKey(id) && totalObjCount[id] > 0)
        {
            totalObjCount[id]--;
            OnObjectAmountChanged?.Invoke(id);
        }
    }

    public int GetGlobalMaxLevelForCurrentBase()
    {
        if (database.GlobalMaxLevelPerBaseLevel == null || database.GlobalMaxLevelPerBaseLevel.Length == 0)
            return 2; // Fallback default

        int levelIndex = Mathf.Clamp(currentBaseLevel - 1, 0, database.GlobalMaxLevelPerBaseLevel.Length - 1);
        return database.GlobalMaxLevelPerBaseLevel[levelIndex];
    }

    public void UpgradeBase()
    {
        currentBaseLevel++;
        Debug.Log("Base successfully upgraded! Current Base Level is now: " + currentBaseLevel);
    }

    public bool CanBuildObject(int id)
    {
        ObjectData data = database.objectsData.Find(x => x.ID == id);
        if (data == null || data.MaxCountPerBaseLevel == null || data.MaxCountPerBaseLevel.Length == 0)
            return false;

        // Clamp the level index so if your base level exceeds your array length, 
        // it defaults to using the last available limit instead of throwing an error or blocking you.
        int levelIndex = Mathf.Clamp(currentBaseLevel - 1, 0, data.MaxCountPerBaseLevel.Length - 1);

        int maxAllowed = data.MaxCountPerBaseLevel[levelIndex];
        int currentTotalCount = GetTotalObjCount(id);

        Debug.Log($"Checking Limit for ID {id}: Base Level = {currentBaseLevel} (Index {levelIndex}), Max Allowed = {maxAllowed}, Current Total = {currentTotalCount}");

        return currentTotalCount < maxAllowed;
    }
}