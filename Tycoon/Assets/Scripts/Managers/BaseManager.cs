using UnityEngine;
using System;

public class BaseManager : MonoBehaviour
{
    private int currentBaseLevel = 1;
    public int CurrentBaseLevel => currentBaseLevel;

    [Header("Base Upgrade Costs")]
    [SerializeField] private int[] baseUpgradeCostsCh;
    [SerializeField] private int[] baseUpgradeCostsRs;

    public event Action<int> OnBaseUpgraded;
    public static BaseManager Instance { get; private set; }

    public int costCh;
    public int costRs;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        UpdateCurrentUpgradeCosts();
    }

    // Call this from your Base Upgrade UI Button
    public void TryUpgradeBase()
    {
        int costIndex = currentBaseLevel - 1;

        if (baseUpgradeCostsCh == null || costIndex >= baseUpgradeCostsCh.Length ||
            baseUpgradeCostsRs == null || costIndex >= baseUpgradeCostsRs.Length)
        {
            Debug.Log("Base is already at max level or upgrade costs are not defined!");
            return;
        }

        if (GameController.Instance.TrySpendBothCurrencies(costCh, costRs))
        {
            currentBaseLevel++;
            Debug.LogError("SUCCESSFULLY UPGRADED! New Base Level is now: " + currentBaseLevel);

            // TELL GAMEMANAGER ABOUT THE NEW LEVEL DIRECTLY:
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetBaseLevel(currentBaseLevel);
            }

            UpdateCurrentUpgradeCosts();
            OnBaseUpgraded?.Invoke(currentBaseLevel);
        }
        else
        {
            Debug.Log("Not enough resources to upgrade the Base!");
        }
    }

    private void UpdateCurrentUpgradeCosts()
    {
        int costIndex = currentBaseLevel - 1;

        if (baseUpgradeCostsCh != null && costIndex < baseUpgradeCostsCh.Length)
        {
            costCh = baseUpgradeCostsCh[costIndex];
        }
        else
        {
            costCh = 0; // Fallback if max level reached
        }

        if (baseUpgradeCostsRs != null && costIndex < baseUpgradeCostsRs.Length)
        {
            costRs = baseUpgradeCostsRs[costIndex];
        }
        else
        {
            costRs = 0; // Fallback if max level reached
        }
    }
}