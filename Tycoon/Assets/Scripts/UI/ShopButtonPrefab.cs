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

        GameManager manager = GameManager.Instance;
        GameController controller = GameController.Instance;

        if (manager == null || controller == null)
        {
            Debug.LogError("Shop: Missing GameManager or GameController!");
            return;
        }

        if (!manager.CanBuildObject(id))
        {
            Debug.LogWarning($"Shop: Building {id} limit reached!");
            return;
        }

        if (!controller.TrySpendMoney(currentData.BuyCost, true))
        {
            Debug.LogWarning("Shop: Not enough cheese!");
            return;
        }

        manager.UnlockObj(id);

        Debug.Log(
            $"SHOP: Purchased ID {id}. " +
            $"Inventory amount = {manager.GetObjAmount(id)}"
        );
    }


}