using System;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    // Updated events to broadcast the GameObject placed or removed
    public event Action<GameObject> OnObjectPlacedInWorld;
    public event Action<GameObject> OnObjectRemovedFromWorld;

    [SerializeField] private PointerInput pInput;
    [SerializeField] private Grid grid;
    [SerializeField] private ObjDataBaseSO database;
    [SerializeField] private GameObject gridVisial;
    private GridData floorData, furnData;

    [SerializeField] private PreviewSystem previewSys;
    private Vector3Int lastDetectedPos = Vector3Int.zero;

    [SerializeField] private ObjectPlacer objPlacer;
    [SerializeField] private GameManager gameManager;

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

        if (isPlacing && !gameManager.HasObject(currentObjID))
            return;

        bool success = buildingState.OnAction(currentPreviewGridPos);

        if (success && isPlacing)
        {
            gameManager.UseObj(currentObjID);

            // Fetch newly placed object from ObjectPlacer
            GameObject placedObject = objPlacer.GetLastPlacedObject();
            if (placedObject != null)
            {
                OnObjectPlacedInWorld?.Invoke(placedObject);
            }

            if (!gameManager.HasObject(currentObjID))
                StopPlacement();
        }
    }

    private void OnBuildingRemoved(GameObject removedObj)
    {
        if (removedObj != null)
        {
            OnObjectRemovedFromWorld?.Invoke(removedObj);
        }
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
}