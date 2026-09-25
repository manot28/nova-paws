using UnityEngine;
using TMPro;
public class GameController : MonoBehaviour
{
    int n = 0;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animation>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        anim.Stop();
        anim.Play();
        n++;
        Debug.Log("meoewwewew" + n);
        AddMoneyCh(5);
    }

    public void AddMoneyCh(int amount)
    {
        MoneyCh += amount;
        moneyCsText.text = MoneyCh.ToString();
    }
    public void AddMoneyRs(int amount)
    {
        MoneyRs += amount;
        moneyRsText.text = MoneyRs.ToString();
    }
    
    public bool HasEnoughMoney(int cost)
    {
        if (cost < MoneyCh)
            return true;
        return false;
    }
    public void SpendMoney(int cost)
    {
        MoneyCh -= cost;
    }
}
