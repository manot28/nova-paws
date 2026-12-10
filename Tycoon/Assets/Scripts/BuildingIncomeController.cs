using System;
using TMPro;
using UnityEngine;

public class BuildingIncomeController : MonoBehaviour
{
    private ObjectData data;
    private int currentLvl = 1;
    public int CurrentLvl => currentLvl;
    private float timeRemain;

    [SerializeField] private bool isLab;
    public bool IsLab => isLab;
    public ObjectData Data => data;

    [SerializeField] private GameObject shadow;
    [SerializeField] private ParticleSystem anim;
    [SerializeField] private TextMeshProUGUI text;

    private Animator animator;
    public void Initialize(ObjectData buildingData)
    {
        if (IsLab) timeRemain = 4f;
        else timeRemain = 6f;
        data = buildingData;
        if (shadow != null) shadow.SetActive(true);
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (data == null || !data.GeneratesIncome)
            return;
        if (text == null)
            return;

        timeRemain -= Time.deltaTime;
        TimeSpan timeSpan = TimeSpan.FromSeconds(timeRemain +1);
        string formattedTime = timeSpan.ToString(@"m\:ss");
        text.text = "0:0" + formattedTime;
        if (timeRemain <= 0f)
        {
            int income = GetCurrentIncome();
            if (isLab) GameController.Instance.AddMoneyRs(income);
            else GameController.Instance.AddMoneyCh(income);
            anim.Play();
            if(animator) animator.SetTrigger("Run");
            if (IsLab) timeRemain = 4f;
            else timeRemain = 6f;
        }
    }

    public int GetCurrentIncome()
    {
        if (data == null) return 0;
        return Mathf.RoundToInt(data.BaseIncome * Mathf.Pow(3.2f, currentLvl - 1));
    }

    public int GetUpgradeCost()
    {
        if (data == null) return 0;
        return Mathf.RoundToInt(data.UpgradeCost * Mathf.Pow(3.5f, currentLvl - 1));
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
    public void LoadLevel(int level)
    {
        currentLvl = Mathf.Max(1, level);

        Debug.Log($"BUILDING: Restored level {currentLvl}");
    }
}