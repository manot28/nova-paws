using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradePrefabUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText, levelText, incomeText, upgradeCostText;
    [SerializeField] private Button button;

    private int objID;
    private int instanceID; 

    public void Setup(ObjectData data, int instanceID)
    {
        this.objID = data.ID;
        this.instanceID = instanceID;

        if (icon != null) icon.sprite = data.spriteIcon;
        if (nameText != null) nameText.text = $"{data.Name}_{instanceID}";
        if (levelText != null) levelText.text = "Lvl 1";
        if (incomeText != null) incomeText.text = $"Income: +{data.BaseIncome}";
        if (upgradeCostText != null) upgradeCostText.text = data.UpgradeCost.ToString();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        Debug.Log($"Upgrading placed structure #{instanceID} (Object Type ID: {objID})");
    }
}