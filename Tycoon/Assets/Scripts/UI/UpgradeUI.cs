using System.Collections.Generic;
using UnityEngine;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private PlacementSystem placementSystem;
    [SerializeField] private ObjDataBaseSO database;
    [SerializeField] private Transform content;
    [SerializeField] private UpgradePrefabUI buttonPref;
    private int nextInstanceID = 0;
    private void Start()
    {
        if (placementSystem != null)
            placementSystem.OnObjectPlaced += OnBuildingPlaced;
    }

    private void OnDestroy()
    {
        if (placementSystem != null)
            placementSystem.OnObjectPlaced -= OnBuildingPlaced;
    }

    // Handles object placement
    private void OnBuildingPlaced(int objID)
    {
        ObjectData objData = database.objectsData.Find(data => data.ID == objID);

        if (objData == null)
            return;

        if (objData.GeneratesIncome)
        {
            CreateUpgradeButton(objData, nextInstanceID); 
            nextInstanceID++;
        }
    }

    private void CreateUpgradeButton(ObjectData objData, int instanceID)
    {
        UpgradePrefabUI button = Instantiate(buttonPref, content);
        button.Setup(objData, instanceID);
    }
}