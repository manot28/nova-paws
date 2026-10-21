using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopButtonPrefab : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Button buyButton;

    private ObjectData currentData;

    public void Setup(ObjectData data)
    {
        currentData = data;

        if (icon != null) icon.sprite = data.spriteIcon;
        if (nameText != null) nameText.text = data.Name;
        if (costText != null) costText.text = data.BuyCost.ToString() + " CH";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => BuyObj(data.ID));
    }

    public void BuyObj(int id)
    {
        if (currentData == null) return;

        if (!GameManager.Instance.CanBuildObject(id))
            return;

        // Try spending the cost specified in ObjectData
        if (!GameController.Instance.TrySpendMoney(currentData.BuyCost, true))
            return;

        GameManager.Instance.UnlockObj(id);
    }
}