using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private ObjDataBaseSO database;

    [Header("Tab Containers")]
    [SerializeField] private Transform incomeContent;    // Container for GeneratesIncome == true
    [SerializeField] private Transform nonIncomeContent; // Container for GeneratesIncome == false

    [SerializeField] private ShopButtonPrefab shopButtonPref;

    private void OnEnable()
    {
        // Listen to BaseManager's upgrade event to dynamically reveal new shop items!
        if (BaseManager.Instance != null)
        {
            BaseManager.Instance.OnBaseUpgraded += HandleBaseUpgraded;
        }

        RefreshShop();
    }

    private void OnDisable()
    {
        if (BaseManager.Instance != null)
        {
            BaseManager.Instance.OnBaseUpgraded -= HandleBaseUpgraded;
        }
    }

    private void HandleBaseUpgraded(int newLevel)
    {
        RefreshShop();
    }

    private void RefreshShop()
    {
        // Clear old shop buttons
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

        int currentBaseLevel = BaseManager.Instance.CurrentBaseLevel;

        // Instantiate shop buttons for objects unlocked at or below the current Base Level
        foreach (ObjectData obj in database.objectsData)
        {
            if (currentBaseLevel >= obj.UnlockBaseLevel)
            {
                CreateShopButton(obj);
            }
        }
    }

    private void CreateShopButton(ObjectData obj)
    {
        Transform parentContainer = obj.GeneratesIncome ? incomeContent : nonIncomeContent;
        if (parentContainer == null) return;

        ShopButtonPrefab button = Instantiate(shopButtonPref, parentContainer);
        button.Setup(obj);
    }
}