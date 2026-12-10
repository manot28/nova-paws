using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradePrefabUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText, levelText, incomeText, upgradeCostText, currencyTypeText;
    [SerializeField] private GameObject researchObj, cheeseObj;
    [SerializeField] private Button button;

    private BuildingIncomeController targetBuilding;
    public BuildingIncomeController TargetBuilding => targetBuilding;


    public void Setup(BuildingIncomeController building)
    {
        targetBuilding = building;

        if (BaseManager.Instance != null)
        {
            BaseManager.Instance.OnBaseUpgraded -= RefreshUI;
            BaseManager.Instance.OnBaseUpgraded += RefreshUI;
        }

        RefreshUI();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void RefreshUI(int newBaseLevel = 0)
    {
        if (targetBuilding == null || targetBuilding.Data == null) return;

        ObjectData data = targetBuilding.Data;
        int globalMaxLevel = GameManager.Instance.GetGlobalMaxLevelForCurrentBase();

        if (icon != null) icon.sprite = data.spriteIcon;
        if (nameText != null) nameText.text = data.Name;
        if (levelText != null) levelText.text = $"Lvl {targetBuilding.CurrentLvl}/{globalMaxLevel}";
        if (incomeText != null) incomeText.text = $"Income: +{targetBuilding.GetCurrentIncome()}";

        if (targetBuilding.CurrentLvl >= data.MaxLevel)
        {
            if (upgradeCostText != null) upgradeCostText.text = "MAX";
            if (button != null) button.interactable = false;
        }
        else
        {
            if (upgradeCostText != null) 
                upgradeCostText.text = targetBuilding.GetUpgradeCost().ToString() + (targetBuilding.IsLab ? " cheese" : " research");
            if (targetBuilding.IsLab)
                researchObj.SetActive(true);
            else cheeseObj.SetActive(true);

            if (button != null) button.interactable = true;
        }

        incomeText.text = NumberFormatting.FormatNumber(targetBuilding.GetCurrentIncome());
        upgradeCostText.text = NumberFormatting.FormatNumber(targetBuilding.GetUpgradeCost());
    }

    private void OnButtonClicked()
    {
        if (targetBuilding != null)
        {
            bool success = targetBuilding.Upgrade();
            if (success)
            {
                RefreshUI();
            }
        }
    }
}