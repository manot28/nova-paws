using UnityEngine;

public class BuildingIncomeController : MonoBehaviour
{
    private ObjectData data;
    private int currentLvl = 1;
    public int CurrentLvl => currentLvl;
    private float timeRemain = 5f;

    [SerializeField] private bool isLab;
    public bool IsLab => isLab;
    public ObjectData Data => data;

    [SerializeField] private GameObject shadow;

    public void Initialize(ObjectData buildingData)
    {
        data = buildingData;
        if (shadow != null) shadow.SetActive(true);
    }

    private void Update()
    {
        if (data == null || !data.GeneratesIncome)
            return;

        timeRemain -= Time.deltaTime;

        if (timeRemain <= 0f)
        {
            int income = GetCurrentIncome();
            if (isLab) GameController.Instance.AddMoneyRs(income);
            else GameController.Instance.AddMoneyCh(income);

            timeRemain = 5f;
        }
    }

    public int GetCurrentIncome()
    {
        if (data == null) return 0;
        return Mathf.RoundToInt(data.BaseIncome * Mathf.Pow(data.IncomeMultiplier, currentLvl - 1));
    }

    public int GetUpgradeCost()
    {
        if (data == null) return 0;
        return Mathf.RoundToInt(data.UpgradeCost * Mathf.Pow(data.IncomeMultiplier, currentLvl - 1));
    }

    public bool Upgrade()
    {
        if (data == null || currentLvl >= data.MaxLevel)
            return false;

        int cost = GetUpgradeCost();

        if (GameController.Instance.TrySpendMoney(cost, isLab))
        {
            currentLvl++;
            return true;
        }

        Debug.Log("Not enough money to upgrade!");
        return false;
    }
}