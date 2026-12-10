using System;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    // Updated events to broadcast the GameObject placed or removed
    public event Action<GameObject> OnObjectPlacedInWorld;
    public event Action<GameObject> OnObjectRemovedFromWorld;
    public bool IsReady { get; private set; }
    [SerializeField] private PointerInput pInput;
    [SerializeField] private Grid grid;
    [SerializeField] private ObjDataBaseSO database;
    [SerializeField] private GameObject gridVisial;
    private GridData floorData, furnData;

    [SerializeField] private PreviewSystem previewSys;
    private Vector3Int lastDetectedPos = Vector3Int.zero;

    [SerializeField] private ObjectPlacer objPlacer;
    [Header("Mobile Confirmation Controls")]
    [SerializeField] private GameObject confirmationPanel;

    private int currentObjID;
    private bool isPlacing;
    public bool IsPlacing => isPlacing;

    iBuildingState buildingState;
    private Vector3Int currentPreviewGridPos;

    private void Start()
    {
        floorData = new();
        furnData = new();
        StopPlacement();
        IsReady = true;
    }

    [Header("Grid Boundaries")]
    [SerializeField] private Collider2D gridBoundaryCollider; // Drag your custom boundary collider here in the inspector

    public void StartPlacement(int ID)
    {
        StopPlacement();
        currentObjID = ID;
        isPlacing = true;

        gridVisial.SetActive(true);
        if (confirmationPanel != null) confirmationPanel.SetActive(true);

        // Pass the collider into the PlacementState constructor here:
        buildingState = new PlacementState(ID, grid, previewSys, database, floorData, furnData, objPlacer, gridBoundaryCollider);
        pInput.OnExit += CancelPlacement;
    }

    public void StartRemoving()
    {
        StopPlacement();
        isPlacing = false;
        gridVisial.SetActive(true);
        if (confirmationPanel != null) confirmationPanel.SetActive(true);

        // Pass deletion handler to RemovingState
        buildingState = new RemovingState(grid, previewSys, floorData, furnData, objPlacer, OnBuildingRemoved);

        pInput.OnExit += CancelPlacement;
    }

    public void ConfirmPlacement()
    {
        if (buildingState == null) return;

        if (isPlacing && !GameManager.Instance.HasObject(currentObjID))
            return;

        bool success = buildingState.OnAction(currentPreviewGridPos);

        if (success && isPlacing)
        {
            GameManager.Instance.UseObj(currentObjID);
            int placedIndex = objPlacer.GetLastPlacedIndex();

            objPlacer.RegisterPlacement(
                placedIndex,
                currentObjID,
                currentPreviewGridPos
            );
            GameObject placedObject = objPlacer.GetLastPlacedObject();
            if (placedObject != null)
            {
                OnObjectPlacedInWorld?.Invoke(placedObject);
            }

            if (!GameManager.Instance.HasObject(currentObjID))
                StopPlacement();
        }
    }

    private void OnBuildingRemoved(GameObject removedObj)
    {
        if (removedObj == null)
            return;

        BuildingIncomeController income =
            removedObj.GetComponent<BuildingIncomeController>();

        if (income != null && income.Data != null)
        {
            ObjectData data = income.Data;

            GameController.Instance.AddMoneyCh(data.BuyCost / 2);
            GameManager.Instance.SellObject(data.ID);
        }

        OnObjectRemovedFromWorld?.Invoke(removedObj);
    }

    public void CancelPlacement()
    {
        StopPlacement();
    }

    private void StopPlacement()
    {
        if (buildingState == null) return;

        gridVisial.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        buildingState.EndState();
        pInput.OnExit -= CancelPlacement;
        lastDetectedPos = Vector3Int.zero;
        buildingState = null;
    }

    private void Update()
    {
        if (buildingState == null) return;

        bool isInputActive = Input.touchCount > 0 || Input.GetMouseButton(0);

        if (isInputActive && !pInput.IsPointerOverUI())
        {
            Vector3 pointerPos = pInput.GetSelectedMapPos();
            Vector3Int gridPos = grid.WorldToCell(pointerPos);

            if (lastDetectedPos != gridPos)
            {
                buildingState.UpdateState(gridPos);
                lastDetectedPos = gridPos;
                currentPreviewGridPos = gridPos;
            }
        }
    }


    public void RestoreBuildings(SaveData data)
    {
        if (!IsReady)
        {
            Debug.LogError("Cannot restore: Grid is not ready!");
            return;
        }

        if (data.placedBuildings == null)
            return;

        foreach (SavedBuildingData saved in data.placedBuildings)
        {
            ObjectData buildingData = database.objectsData.Find(
                obj => obj.ID == saved.buildingId
            );

            if (buildingData == null || buildingData.Prefab == null)
            {
                Debug.LogWarning(
                    $"Missing building ID {saved.buildingId}"
                );
                continue;
            }

            Vector3Int gridPos = new Vector3Int(
                saved.gridX,
                saved.gridY,
                saved.gridZ
            );

            GridData selectedData = buildingData.ID == 0
                ? floorData
                : furnData;

            if (!selectedData.CanPlaceObjAt(
                gridPos, buildingData.Size))
            {
                Debug.LogWarning(
                    $"Cannot restore building {saved.buildingId} " +
                    $"at {gridPos}: cells occupied."
                );
                continue;
            }

            // Create the building without spending inventory
            int index = objPlacer.PlaceObject(
                buildingData.Prefab,
                grid.CellToWorld(gridPos),
                buildingData
            );

            // Rebuild grid occupancy
            selectedData.AddObjAt(
                gridPos,
                buildingData.Size,
                buildingData.ID,
                index
            );

            // Register for future saving
            objPlacer.RegisterPlacement(
                index,
                buildingData.ID,
                gridPos
            );

            GameObject restoredObject =
    objPlacer.GetLastPlacedObject();

            if (restoredObject != null)
            {
                BuildingIncomeController income =
                    restoredObject.GetComponent<BuildingIncomeController>();

                if (income != null)
                {
                    income.LoadLevel(saved.buildingLevel);
                }

                // NEW: Notify UI about restored building
                OnObjectPlacedInWorld?.Invoke(restoredObject);
            }

            GameManager.Instance.RegisterRestoredBuilding(
                buildingData.ID
            );
        }

        Debug.Log("Finished restoring placed buildings!");
    }
    public void CollectBuildings(SaveData data)
    {
        objPlacer.CollectBuildings(data);
    }

    public void ClearAllBuildings()
    {
        objPlacer.ClearAllBuildings();
    }

}