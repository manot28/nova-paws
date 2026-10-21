using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    public int MoneyCh;
    public int MoneyRs;
    [SerializeField] private TextMeshProUGUI moneyCsText, moneyRsText;

    private Animation anim;
    public static GameController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        anim = GetComponent<Animation>();
    }

    private void OnMouseDown()
    {
        if (anim != null)
        {
            anim.Stop();
            anim.Play();
        }
        AddMoneyCh(250);
        AddMoneyRs(250);
    }

    public void AddMoneyCh(int amount)
    {
        MoneyCh += amount;
        if (moneyCsText != null) moneyCsText.text = MoneyCh.ToString();
    }

    public void AddMoneyRs(int amount)
    {
        MoneyRs += amount;
        if (moneyRsText != null) moneyRsText.text = MoneyRs.ToString();
    }

    // Checks money based on building type
    public bool HasEnoughMoney(int cost, bool isLab)
    {
        return isLab ? MoneyCh >= cost : MoneyRs >= cost;
    }

    // Spends money based on building type
    public bool TrySpendMoney(int cost, bool isLab)
    {
        if (!HasEnoughMoney(cost, isLab))
            return false;

        if (isLab)
        {
            MoneyCh -= cost;
            if (moneyCsText != null) moneyCsText.text = MoneyCh.ToString();
        }
        else
        {
            MoneyRs -= cost;
            if (moneyRsText != null) moneyRsText.text = MoneyRs.ToString();
        }

        return true;
    }

    // Checks if player has enough of BOTH currencies
    public bool HasEnoughMoneyBoth(int costCh, int costRs)
    {
        return MoneyCh >= costCh && MoneyRs >= costRs;
    }

    // Spends BOTH currencies simultaneously
    public bool TrySpendBothCurrencies(int costCh, int costRs)
    {
        if (!HasEnoughMoneyBoth(costCh, costRs))
            return false;

        MoneyCh -= costCh;
        MoneyRs -= costRs;

        if (moneyCsText != null) moneyCsText.text = MoneyCh.ToString();
        if (moneyRsText != null) moneyRsText.text = MoneyRs.ToString();

        return true;
    }
}