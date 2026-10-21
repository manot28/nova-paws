using System.Collections.Generic;
using System;
using UnityEngine;

[CreateAssetMenu]
public class ObjDataBaseSO : ScriptableObject
{
    public List<ObjectData> objectsData;

    public int[] GlobalMaxLevelPerBaseLevel;
}

[Serializable]
public class ObjectData
{
    public string Name;
    public int ID;
    public Vector2Int Size = Vector2Int.one;
    public GameObject Prefab;

    public bool GeneratesIncome;
    public int BaseIncome;
    public Sprite spriteIcon;

    [Header("Shop & Unlocks")]
    public int BuyCost = 150;
    public int UnlockBaseLevel = 1; // Required Base Level to appear in shop

    public int MaxLevel = 10;
    public int UpgradeCost = 100;
    public float IncomeMultiplier = 1.5f;

    [Header("Limits")]
    public int[] MaxCountPerBaseLevel;
}
