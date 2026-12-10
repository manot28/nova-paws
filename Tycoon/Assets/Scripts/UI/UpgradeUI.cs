using System.Collections.Generic;
using UnityEngine;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private PlacementSystem placementSystem;
    [SerializeField] private Transform content;
    [SerializeField] private UpgradePrefabUI buttonPref;

    [SerializeField] private GameObject PlaceholderText;

    private Dictionary<GameObject, UpgradePrefabUI> activeUpgradeButtons = new();

    private void Start()
    {
        if (placementSystem != null)
        {
            placementSystem.OnObjectPlacedInWorld += OnBuildingPlaced;
            placementSystem.OnObjectRemovedFromWorld += OnBuildingRemoved;
        }
    }

    private void OnDestroy()
    {
        if (placementSystem != null)
        {
            placementSystem.OnObjectPlacedInWorld -= OnBuildingPlaced;
            placementSystem.OnObjectRemovedFromWorld -= OnBuildingRemoved;
        }
    }

    private void OnBuildingPlaced(GameObject buildingObj)
    {
        if (buildingObj == null) return;

        BuildingIncomeController incomeController = buildingObj.GetComponent<BuildingIncomeController>();

        if (incomeController != null && incomeController.Data != null && incomeController.Data.GeneratesIncome)
        {
            UpgradePrefabUI buttonInstance = Instantiate(buttonPref, content);
            buttonInstance.Setup(incomeController);

            activeUpgradeButtons.Add(buildingObj, buttonInstance);
        }
        UpdatePlaceholders();
    }

    private void OnBuildingRemoved(GameObject buildingObj)
    {
        if (buildingObj == null) return;

        if (activeUpgradeButtons.TryGetValue(buildingObj, out UpgradePrefabUI uiPrefab))
        {
            Destroy(uiPrefab.gameObject);
            activeUpgradeButtons.Remove(buildingObj);
        }
        UpdatePlaceholders();
    }

    public void UpdatePlaceholders()
    {
        
        int incomeCount = 0;
        if (content != null)
        {
            foreach (Transform child in content)
            {
                if (child.gameObject.activeSelf) incomeCount++;
            }
        }
            
        if (PlaceholderText != null)
            PlaceholderText.SetActive(incomeCount == 0);
        }
}