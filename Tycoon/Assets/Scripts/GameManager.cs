using UnityEngine;
using System.Collections.Generic;
using System;
public class GameManager : MonoBehaviour
{
    [SerializeField] private ObjDataBaseSO database;
    private Dictionary<int, int> objAmount = new();
    public event Action<int> OnObjectAmountChanged;

    void Start()
    {
        foreach (ObjectData obj in database.objectsData)
            objAmount[obj.ID] = 0;
    }

    public void UnlockObj(int id, int amount)
    {
        if(!objAmount.ContainsKey(id))
            objAmount[id] = 0;
        objAmount[id] += amount;
        OnObjectAmountChanged?.Invoke(id);
    }

    public void UnlockObject1(int id)
    {
        UnlockObj(id, 1);
    }

    public int GetObjAmount(int id)
    {
        if (objAmount.TryGetValue(id, out var amount))
            return amount;
        return 0;
    }

    public bool HasObject(int id)
    {
        return GetObjAmount(id) > 0;
    }

    public bool UseObj(int id)
    {
        if(!HasObject(id)) 
            return false;
        objAmount[id]--;
        OnObjectAmountChanged?.Invoke(id);
        return true;
    }
}
