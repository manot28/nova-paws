
using UnityEngine;

public class BuildingUI : MonoBehaviour
{
    [SerializeField] private ObjDataBaseSO database;

    [Header("Tab Containers")]
    [SerializeField] private Transform incomeContent;
    [SerializeField] private Transform nonIncomeContent;

    [Header("Placeholders")]
    [SerializeField] private GameObject incomePlaceholderText;
    [SerializeField] private GameObject nonIncomePlaceholderText;

    [SerializeField] private BuildingButtonUI buttonPref;

    private void OnEnable()
    {
        GameManager.Instance.OnObjectAmountChanged += UpdateObj;
        RefreshMenu();
    }

    private void OnDisable()
    {
        GameManager.Instance.OnObjectAmountChanged -= UpdateObj;
    }

    private void UpdateObj(int id)
    {
        RefreshMenu();
    }

    private void RefreshMenu()
    {
        if (database == null)
            return;

        ClearContainer(incomeContent);
        ClearContainer(nonIncomeContent);

        bool hasIncome = false;
        bool hasNonIncome = false;

        foreach (ObjectData obj in database.objectsData)
        {
            int amount = GameManager.Instance.GetObjAmount(obj.ID);

            if (amount <= 0)
                continue;

            CreateButton(obj, amount);

            if (obj.GeneratesIncome)
                hasIncome = true;
            else
                hasNonIncome = true;
        }

        if (incomePlaceholderText != null)
            incomePlaceholderText.SetActive(!hasIncome);

        if (nonIncomePlaceholderText != null)
            nonIncomePlaceholderText.SetActive(!hasNonIncome);
    }

    private void ClearContainer(Transform container)
    {
        if (container == null)
            return;

        foreach (Transform child in container)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    private void CreateButton(ObjectData obj, int amount)
    {
        Transform parent = obj.GeneratesIncome
            ? incomeContent
            : nonIncomeContent;

        if (parent == null || buttonPref == null)
            return;

        BuildingButtonUI button = Instantiate(buttonPref, parent);

        button.Setup(
            obj.ID,
            obj.spriteIcon,
            obj.Name,
            amount
        );
    }
}
