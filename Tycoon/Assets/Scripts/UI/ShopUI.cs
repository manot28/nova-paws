using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private ObjDataBaseSO database;

    [Header("Tab Containers")]
    [SerializeField] private Transform incomeContent;    
    [SerializeField] private Transform nonIncomeContent;

    [SerializeField] private ShopButtonPrefab shopButtonPref;

    private void OnEnable()
    {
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