using System;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    public event Action<int> OnObjectPlaced;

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
    [SerializeField] private GameObject confirmationPanel; // Panel containing Confirm and Cancel buttons

    private int currentObjID;
    private bool isPlacing;

    iBuildingState buildingState;

    private void Start()
    {
        floorData = new();
        furnData = new();
        StopPlacement();
    }

    public void StartPlacement(int ID)
    {
        StopPlacement();
        currentObjID = ID;
        isPlacing = true;

        gridVisial.SetActive(true);
        if (confirmationPanel != null) confirmationPanel.SetActive(true);

        buildingState = new PlacementState(ID,
                                           grid,
                                           previewSys,
                                           database,
                                           floorData,
                                           furnData,
                                           objPlacer);

        // Mobile adjustment: Removed pInput.OnClicked binding so tapping doesn't auto-place
        pInput.OnExit += CancelPlacement;
    }

    public void StartRemoving()
    {
        StopPlacement();
        isPlacing = false;
        gridVisial.SetActive(true);
        if (confirmationPanel != null) confirmationPanel.SetActive(true);

        buildingState = new RemovingState(grid, previewSys, floorData, furnData, objPlacer);

        pInput.OnExit += CancelPlacement;
    }

    public void ConfirmPlacement()
    {
        if (buildingState == null) return;

        if (isPlacing && !gameManager.HasObject(currentObjID))
            return;

        // Place at the saved preview coordinate instead of reading current touch position
        bool success = buildingState.OnAction(currentPreviewGridPos);

        if (success && isPlacing)
        {
            int placedID = currentObjID;
            gameManager.UseObj(currentObjID);
            OnObjectPlaced?.Invoke(placedID);

            if (!gameManager.HasObject(currentObjID))
                StopPlacement();
        }
    }

    // Call this public method from your UI "Cancel / Close" Button OnClick() event
    public void CancelPlacement()
    {
        StopPlacement();
    }

    private void StopPlacement()
    {
        if (buildingState == null)
            return;

        gridVisial.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);

        buildingState.EndState();
        pInput.OnExit -= CancelPlacement;
        lastDetectedPos = Vector3Int.zero;
        buildingState = null;
    }

    private Vector3Int currentPreviewGridPos; // Stores the active placement coordinate

  void Update()
{
    if (buildingState == null)
        return;

    // Check if the screen is actively being touched/clicked
    bool isInputActive = Input.touchCount > 0 || Input.GetMouseButton(0);

    // Only update preview position while actively dragging/touching outside UI
    if (isInputActive && !pInput.IsPointerOverUI())
    {
        Vector3 pointerPos = pInput.GetSelectedMapPos();
        Vector3Int gridPos = grid.WorldToCell(pointerPos);

        if (lastDetectedPos != gridPos)
        {
            buildingState.UpdateState(gridPos);
            lastDetectedPos = gridPos;
            currentPreviewGridPos = gridPos; // Keep track of last dragged location
        }
    }
}
}