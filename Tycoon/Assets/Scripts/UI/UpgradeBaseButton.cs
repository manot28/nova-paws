using UnityEngine;
using UnityEngine.UI;

public class UpgradeBaseButton : MonoBehaviour
{
    Button button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void Upgrade()
    {
        GameManager.Instance.UpgradeBase();
    }
}
