
using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    public int MoneyCh;
    public int MoneyRs;

    [SerializeField] private TextMeshProUGUI moneyCsText;
    [SerializeField] private TextMeshProUGUI moneyRsText;

    private Animation anim;

    public static GameController Instance { get; private set; }

    public bool clickable;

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

    private void Start()
    {
        clickable = true;
        anim = GetComponent<Animation>();

        RefreshMoneyUI();
    }

    private void Update()
    {
        moneyRsText.text = NumberFormatting.FormatNumber(MoneyRs);
        moneyCsText.text = NumberFormatting.FormatNumber(MoneyCh);
    }
    private void OnMouseDown()
    {
        if (!clickable)
            return;

        if (anim != null)
        {
            anim.Stop();
            anim.Play();
        }

        AddMoneyCh(5);
    }

    public void AddMoneyCh(int amount)
    {
        MoneyCh += amount;
        RefreshMoneyUI();
    }

    public void AddMoneyRs(int amount)
    {
        MoneyRs += amount;
        RefreshMoneyUI();
    }

    public bool HasEnoughMoney(int cost, bool isLab)
    {
        return isLab ? MoneyCh >= cost : MoneyRs >= cost;
    }

    public bool TrySpendMoney(int cost, bool isLab)
    {
        if (!HasEnoughMoney(cost, isLab))
            return false;

        if (isLab)
        {
            MoneyCh -= cost;
        }
        else
        {
            MoneyRs -= cost;
        }

        RefreshMoneyUI();
        return true;
    }

    public bool HasEnoughMoneyBoth(int costCh, int costRs)
    {
        return MoneyCh >= costCh && MoneyRs >= costRs;
    }

    public bool TrySpendBothCurrencies(int costCh, int costRs)
    {
        if (!HasEnoughMoneyBoth(costCh, costRs))
            return false;

        MoneyCh -= costCh;
        MoneyRs -= costRs;

        RefreshMoneyUI();
        return true;
    }

    public void RefreshMoneyUI()
    {
        if (moneyCsText != null)
            moneyCsText.text = MoneyCh.ToString();

        if (moneyRsText != null)
            moneyRsText.text = MoneyRs.ToString();
    }

    public void IsClickable(bool click)
    {
        clickable = click;
    }
}
