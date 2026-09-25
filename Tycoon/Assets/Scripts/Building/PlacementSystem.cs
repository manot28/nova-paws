using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class PlacementSystem : MonoBehaviour
{
    [SerializeField] private PointerInput pInput;
    [SerializeField] private Grid grid;
    [SerializeField] private ObjDataBaseSO database;
    [SerializeField] private GameObject gridVisial;
    private GridData floorData, furnData;

    [SerializeField] private PreviewSystem previewSys;
    private Vector3Int lastDetectedPos = Vector3Int.zero;

    [SerializeField] private ObjectPlacer objPlacer;
    [SerializeField] private GameManager gameManager;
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
        buildingState = new PlacementState(ID,
                                           grid,
                                           previewSys,
                                           database,
                                           floorData,
                                           furnData,
                                           objPlacer);
        pInput.OnClicked += PlaceStructure;
        pInput.OnExit += StopPlacement;
    }

    public void StartRemoving()
    {
        StopPlacement();
        isPlacing = false;
        gridVisial.SetActive(true);
        buildingState = new RemovingState(grid, previewSys, floorData, furnData, objPlacer);
        pInput.OnClicked += PlaceStructure;
        pInput.OnExit += StopPlacement;
    }
    public void PlaceStructure()
    {
        if (pInput.IsPointerOverUI())
            return;

        if (isPlacing && !gameManager.HasObject(currentObjID))
            return;

        Vector3 pointerPos = pInput.GetSelectedMapPos();
        Vector3Int gridPos = grid.WorldToCell(pointerPos);

        bool success = buildingState.OnAction(gridPos);
        if (success && isPlacing)
        {
            gameManager.UseObj(currentObjID);
            if (!gameManager.HasObject(currentObjID))
                StopPlacement();
        }
    }

    private void StopPlacement()
    {
        if (buildingState == null)
            return;
        gridVisial.SetActive(false);
        buildingState.EndState();
        pInput.OnClicked -= PlaceStructure;
        pInput.OnExit -= StopPlacement;
        lastDetectedPos = Vector3Int.zero;
        buildingState = null;
    }

    void Update()
    {
        if( buildingState == null)
            return;
        Vector3 pointerPos = pInput.GetSelectedMapPos();
        Vector3Int gridPos = grid.WorldToCell(pointerPos);
        if(lastDetectedPos != gridPos)
        {
            buildingState.UpdateState(gridPos);
            lastDetectedPos = gridPos;
        }
    }
} 
