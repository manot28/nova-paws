using System;
using UnityEngine;

public class BuildingUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ObjDataBaseSO database;
    [SerializeField] private Transform content;
    [SerializeField] private BuildingButtonUI buttonPref;
    void Start()
    {
        gameManager.OnObjectAmountChanged += UpdateObj;

        CreateInitialButtons();
    }

    private void OnDestroy()
    {
        gameManager.OnObjectAmountChanged -= UpdateObj;
    }

    private void CreateInitialButtons()
    {
        foreach(ObjectData obj in database.objectsData)
        {
            if(gameManager.GetObjAmount(obj.ID) > 0)
                CreateButton(obj);
        }
    }

    private void CreateButton(ObjectData obj)
    {
        BuildingButtonUI button = Instantiate(buttonPref, content);
        button.Setup(obj.ID, obj.spriteIcon, obj.Name, gameManager.GetObjAmount(obj.ID));
    }

    private void UpdateObj(int id)
    {
        RefreshMenu();
    }

    private void RefreshMenu()
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);

        foreach(ObjectData obj in database.objectsData)
        {
            if (gameManager.GetObjAmount(obj.ID) > 0)
                CreateButton(obj);
        }
    }
}
