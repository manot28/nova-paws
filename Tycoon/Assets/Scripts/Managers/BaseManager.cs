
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

    public void TryUpgradeBase()
    {
        int costIndex = currentBaseLevel - 1;

        if (baseUpgradeCostsCh == null ||
            costIndex >= baseUpgradeCostsCh.Length ||
            baseUpgradeCostsRs == null ||
            costIndex >= baseUpgradeCostsRs.Length)
        {
            Debug.Log("Base is already at max level or upgrade costs are not defined!");
            return;
        }

        if (GameController.Instance.TrySpendBothCurrencies(costCh, costRs))
        {
            currentBaseLevel++;

            Debug.Log("SUCCESSFULLY UPGRADED! New Base Level is now: " + currentBaseLevel);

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
    public void LoadBaseLevel(int level)
    {
        currentBaseLevel = Mathf.Max(1, level);

        UpdateCurrentUpgradeCosts();

        if (GameManager.Instance != null)
            GameManager.Instance.SetBaseLevel(currentBaseLevel);

        OnBaseUpgraded?.Invoke(currentBaseLevel);
    }
    private void UpdateCurrentUpgradeCosts()
    {
        int costIndex = currentBaseLevel - 1;

        if (baseUpgradeCostsCh != null &&
            costIndex < baseUpgradeCostsCh.Length)
        {
            costCh = baseUpgradeCostsCh[costIndex];
        }
        else
        {
            costCh = 0;
        }

        if (baseUpgradeCostsRs != null &&
            costIndex < baseUpgradeCostsRs.Length)
        {
            costRs = baseUpgradeCostsRs[costIndex];
        }
        else
        {
            costRs = 0;
        }
    }
}
