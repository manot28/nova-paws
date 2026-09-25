using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UpgradePrefabUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText, levelText, incomeText, upgradeCostText;
    [SerializeField] private Button button;

    private int objID;
    public void Setup(int id, Sprite sprite, string objName, int amount)
    {
        objID = id;
        icon.sprite = sprite;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        PlacementSystem placementSystem =
           FindFirstObjectByType<PlacementSystem>();

        if (placementSystem == null)
            return;


        placementSystem.StartPlacement(objID);
    }
}