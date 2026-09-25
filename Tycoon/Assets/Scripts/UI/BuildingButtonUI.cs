using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
public class BuildingButtonUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText, amountText;
    [SerializeField] private Button button;

    private int objID;
    public void Setup(int id, Sprite sprite, string objName, int amount)
    {
        objID = id;
        icon.sprite = sprite;
        nameText.text = objName;
        amountText.text = amount.ToString();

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
