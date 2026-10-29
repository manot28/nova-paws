using System;
using TMPro;
using UnityEngine;

public class BuildingIncomeController : MonoBehaviour
{
    private ObjectData data;
    private int currentLvl = 1;
    public int CurrentLvl => currentLvl;
    private float timeRemain = 6f;

    [SerializeField] private bool isLab;
    public bool IsLab => isLab;
    public ObjectData Data => data;

    [SerializeField] private GameObject shadow;
    [SerializeField] private ParticleSystem anim;
    [SerializeField] private TextMeshProUGUI text;

    public void Initialize(ObjectData buildingData)
    {
        data = buildingData;
        if (shadow != null) shadow.SetActive(true);
    }

    private void Update()
    {
        if (data == null || !data.GeneratesIncome)
            return;
        if (text == null)
            return;

        timeRemain -= Time.deltaTime;
        TimeSpan timeSpan = TimeSpan.FromSeconds(timeRemain);
        string formattedTime = timeSpan.ToString(@"m\:ss");
        text.text = "0:0" + formattedTime;
        if (timeRemain <= 0f)
        {
            int income = GetCurrentIncome();
            if (isLab) GameController.Instance.AddMoneyRs(income);
            else GameController.Instance.AddMoneyCh(income);
            anim.Play();
            timeRemain = 6f;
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
        if (data == null)
            return false;

        // Get the global max level allowed based on the current base level
        int globalMaxLevel = GameManager.Instance.GetGlobalMaxLevelForCurrentBase();

        // Check if we have hit the global limit for this base tier
        if (currentLvl >= globalMaxLevel)
        {
            Debug.Log("Max level reached for the current Base Level! Upgrade your base to go higher.");
            return false;
        }

        int cost = GetUpgradeCost();

        if (GameController.Instance.TrySpendMoney(cost, isLab))
        {
            currentLvl++;
            return true;
        }

        Debug.Log("Not enough money to upgrade!");
        return false;
    }

    private void OnDestroy()
    {
        // If the game is quitting, don't refund money
        if (!gameObject.scene.isLoaded) return;

        if (Data != null)
        {
            int refund = Data.BuyCost / 2;
            GameController.Instance.AddMoneyCh(refund);
            GameManager.Instance.SellObject(data.ID);
        }
    }
}