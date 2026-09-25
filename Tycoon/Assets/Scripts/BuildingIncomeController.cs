using UnityEngine;

public class BuildingIncomeController : MonoBehaviour
{
    private ObjectData data;
    private int currentLvl = 1;
    public int CurrentLvl => currentLvl;
    private float timeRemain = 5f;

    [SerializeField] private bool isLab;
    public void Initialize(ObjectData buildinData)
    {
        data = buildinData;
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
            else if (isLab == false) GameController.Instance.AddMoneyCh(income);
            timeRemain = 5f;
        }
    }

    private int GetCurrentIncome()
    {
        return Mathf.RoundToInt(data.BaseIncome * Mathf.Pow(data.IncomeMultiplier, currentLvl - 1));
    }
    public bool Upgrade()
    {
        if (currentLvl >= data.MaxLevel)
            return false;
        currentLvl++;
        return true;
    }

}
