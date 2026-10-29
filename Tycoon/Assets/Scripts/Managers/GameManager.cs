
using UnityEngine;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ObjDataBaseSO database;

    // Unplaced inventory
    private Dictionary<int, int> objInventoryAmount = new();

    // Total owned objects: inventory + placed
    private Dictionary<int, int> totalObjCount = new();

    public event Action<int> OnObjectAmountChanged;

    private int currentBaseLevel = 1;
    public int CurrentBaseLevel => currentBaseLevel;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (ObjectData obj in database.objectsData)
        {
            objInventoryAmount[obj.ID] = 0;
            totalObjCount[obj.ID] = 0;
        }
    }

    public void SetBaseLevel(int newLevel)
    {
        currentBaseLevel = newLevel;
        Debug.Log("GameManager successfully updated to Base Level: " + currentBaseLevel);
    }

    public void UnlockObj(int id)
    {
        if (!CanBuildObject(id))
        {
            Debug.LogWarning("Building limit reached for ID: " + id);
            return;
        }

        if (!objInventoryAmount.ContainsKey(id))
            objInventoryAmount[id] = 0;

        if (!totalObjCount.ContainsKey(id))
            totalObjCount[id] = 0;

        objInventoryAmount[id]++;
        totalObjCount[id]++;

        OnObjectAmountChanged?.Invoke(id);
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
        if (totalObjCount.ContainsKey(id) &&
            totalObjCount[id] > 0)
        {
            totalObjCount[id]--;
            OnObjectAmountChanged?.Invoke(id);
        }
    }

    public int GetGlobalMaxLevelForCurrentBase()
    {
        if (database.GlobalMaxLevelPerBaseLevel == null ||
            database.GlobalMaxLevelPerBaseLevel.Length == 0)
            return 2;

        int levelIndex = Mathf.Clamp(
            currentBaseLevel - 1,
            0,
            database.GlobalMaxLevelPerBaseLevel.Length - 1
        );

        return database.GlobalMaxLevelPerBaseLevel[levelIndex];
    }

    public bool CanBuildObject(int id)
    {
        ObjectData data = database.objectsData.Find(x => x.ID == id);

        if (data == null ||
            data.MaxCountPerBaseLevel == null ||
            data.MaxCountPerBaseLevel.Length == 0)
            return false;

        int levelIndex = Mathf.Clamp(
            currentBaseLevel - 1,
            0,
            data.MaxCountPerBaseLevel.Length - 1
        );

        int maxAllowed = data.MaxCountPerBaseLevel[levelIndex];
        int currentTotalCount = GetTotalObjCount(id);

        Debug.Log(
            $"Checking Limit for ID {id}: " +
            $"Base Level = {currentBaseLevel}, " +
            $"Max Allowed = {maxAllowed}, " +
            $"Current Total = {currentTotalCount}"
        );

        return currentTotalCount < maxAllowed;
    }

    public void SellObject(int id)
    {
        if (totalObjCount.ContainsKey(id) &&
            totalObjCount[id] > 0)
        {
            totalObjCount[id]--;
        }

        if (objInventoryAmount.ContainsKey(id) &&
            objInventoryAmount[id] > 0)
        {
            objInventoryAmount[id]--;
        }

        OnObjectAmountChanged?.Invoke(id);

        Debug.Log(
            $"Sold object ID {id}. " +
            $"New Total Count: {GetTotalObjCount(id)}"
        );
    }
    public void CollectInventory(SaveData data)
    {
        data.inventory.Clear();

        foreach (var item in objInventoryAmount)
        {
            data.inventory.Add(new SavedInventoryItem
            {
                id = item.Key,
                amount = item.Value
            });
        }
    }

    public void RestoreInventory(SaveData data)
    {
        // Reset inventory before restoring
        foreach (ObjectData obj in database.objectsData)
        {
            objInventoryAmount[obj.ID] = 0;
            totalObjCount[obj.ID] = 0;
        }

        if (data.inventory != null)
        {
            foreach (var item in data.inventory)
            {
                if (!objInventoryAmount.ContainsKey(item.id))
                    continue;

                int amount = Mathf.Max(0, item.amount);

                objInventoryAmount[item.id] = amount;
                totalObjCount[item.id] = amount;
            }
        }

        // Notify the building UI
        foreach (ObjectData obj in database.objectsData)
        {
            OnObjectAmountChanged?.Invoke(obj.ID);
        }
    }

}
