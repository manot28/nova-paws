using System;
using UnityEngine;

public class BuildingUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ObjDataBaseSO database;

    [Header("Tab Containers")]
    [SerializeField] private Transform incomeContent;    // Container for GeneratesIncome == true
    [SerializeField] private Transform nonIncomeContent; // Container for GeneratesIncome == false

    [SerializeField] private BuildingButtonUI buttonPref;

    void Start()
    {
        gameManager.OnObjectAmountChanged += UpdateObj;
        CreateInitialButtons();
    }

    private void OnDestroy()
    {
        gameManager.OnObjectAmountChanged -= UpdateObj;
    }

    private void CreateInitialButtons()
    {
        foreach (ObjectData obj in database.objectsData)
        {
            if (gameManager.GetObjAmount(obj.ID) > 0)
                CreateButton(obj);
        }
    }

    private void CreateButton(ObjectData obj)
    {
        // Choose target parent container based on GeneratesIncome
        Transform parentContainer = obj.GeneratesIncome ? incomeContent : nonIncomeContent;

        if (parentContainer == null) return;

        BuildingButtonUI button = Instantiate(buttonPref, parentContainer);
        button.Setup(obj.ID, obj.spriteIcon, obj.Name, gameManager.GetObjAmount(obj.ID));
    }

    private void UpdateObj(int id)
    {
        RefreshMenu();
    }

    private void RefreshMenu()
    {
        // Clear both tab contents
        if (incomeContent != null)
        {
            foreach (Transform child in incomeContent)
                Destroy(child.gameObject);
        }

        if (nonIncomeContent != null)
        {
            foreach (Transform child in nonIncomeContent)
                Destroy(child.gameObject);
        }

        foreach (ObjectData obj in database.objectsData)
        {
            if (gameManager.GetObjAmount(obj.ID) > 0)
                CreateButton(obj);
        }
    }
}