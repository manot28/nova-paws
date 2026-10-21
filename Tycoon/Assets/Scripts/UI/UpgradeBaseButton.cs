using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeBaseButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lvlBig, lvl, newLvl, max, newMax, limit, newLimit, upgradeCostCh, upgradeCostRs;
    [SerializeField] private ObjDataBaseSO database;

    // Reference to the specific object/building data you are currently upgrading/inspecting
    [SerializeField] private ObjectData selectedObjectData;

    private void OnEnable()
    {
        // Subscribe to the base upgraded event so the UI updates automatically 
        // no matter where the base upgrade is triggered from!
        if (BaseManager.Instance != null)
        {
            BaseManager.Instance.OnBaseUpgraded += HandleBaseUpgraded;
        }

        UpdateUI();
    }

    private void OnDisable()
    {
        if (BaseManager.Instance != null)
        {
            BaseManager.Instance.OnBaseUpgraded -= HandleBaseUpgraded;
        }
    }

    void Start()
    {
        UpdateUI();
    }

    public void Upgrade()
    {
        BaseManager.Instance.TryUpgradeBase();
        UpdateUI();
        // UpdateUI is now also handled by the OnBaseUpgraded event, but calling it here is fine too
    }

    private void HandleBaseUpgraded(int newLevel)
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        int currentBaseLevel = BaseManager.Instance.CurrentBaseLevel;
        int nextBaseLevel = currentBaseLevel + 1;

        // Base & Max Level UI
        lvlBig.text = "_lvl_" + currentBaseLevel.ToString();
        lvl.text = "* base_lvl_: " + currentBaseLevel.ToString();
        newLvl.text = "* base_lvl_: " + nextBaseLevel.ToString();

        int levelIndex = Mathf.Clamp(currentBaseLevel - 1, 0, database.GlobalMaxLevelPerBaseLevel.Length - 1);
        int index = database.GlobalMaxLevelPerBaseLevel[levelIndex];
        int nwxtIndex = database.GlobalMaxLevelPerBaseLevel[levelIndex + 1];
        max.text = "* _max_building_lvl_: " + index.ToString();
        newMax.text = "* _max_building_lvl_: " + nwxtIndex.ToString();

        // Limit UI based on ObjectData's MaxCountPerBaseLevel array (Fixed 0-indexed offsets!)
        if (selectedObjectData != null && selectedObjectData.MaxCountPerBaseLevel != null)
        {
            int currentIndex = currentBaseLevel - 1;
            int nextIndex = nextBaseLevel - 1;

            // Get limit for current base level with bounds check
            int currentLimit = (currentIndex >= 0 && currentIndex < selectedObjectData.MaxCountPerBaseLevel.Length)
                ? selectedObjectData.MaxCountPerBaseLevel[currentIndex]
                : 0;

            // Get limit for next base level with bounds check
            int nextLimit = (nextIndex >= 0 && nextIndex < selectedObjectData.MaxCountPerBaseLevel.Length)
                ? selectedObjectData.MaxCountPerBaseLevel[nextIndex]
                : currentLimit; // Fallback to current if out of bounds

            limit.text = "* _limit_: " + currentLimit.ToString();
            newLimit.text = "* _limit_: " + nextLimit.ToString();
        }
        else
        {
            limit.text = "* _limit_: -";
            newLimit.text = "* _limit_: -";
        }

        // Cost UI
        upgradeCostCh.text = BaseManager.Instance.costCh.ToString() + "cheese";
        upgradeCostRs.text = BaseManager.Instance.costRs.ToString() + "research";
    }
}