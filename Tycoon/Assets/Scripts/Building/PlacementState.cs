using System;
using UnityEngine;

public class PlacementState : iBuildingState
{
    private int selectedObjIndex = -1;
    int ID;
    Grid grid;
    PreviewSystem previewSystem;
    ObjDataBaseSO dataBase;
    GridData floorData;
    GridData furnData;
    ObjectPlacer ObjectPlacer;
    private Collider2D gridBoundaryCollider; 

    public PlacementState(
                          int iD,
                          Grid grid,
                          PreviewSystem previewSystem,
                          ObjDataBaseSO dataBase,
                          GridData floorData,
                          GridData furnData,
                          ObjectPlacer objectPlacer,
                          Collider2D gridBoundaryCollider) 
    {
        ID = iD;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.dataBase = dataBase;
        this.floorData = floorData;
        this.furnData = furnData;
        ObjectPlacer = objectPlacer;
        this.gridBoundaryCollider = gridBoundaryCollider; 

        selectedObjIndex = dataBase.objectsData.FindIndex(data => data.ID == ID);
        if (selectedObjIndex > -1)
        {
            previewSystem.StartShowingPlacementPreview(
            dataBase.objectsData[selectedObjIndex].Prefab,
            dataBase.objectsData[selectedObjIndex].Size);
        }
        else
            throw new System.Exception($"No object with ID {ID}");
    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public bool OnAction(Vector3Int gridPos)
    {
        bool placementValidity = CheckPlacementValidity(gridPos, selectedObjIndex);
        if (placementValidity == false)
            return false;

        int index = ObjectPlacer.PlaceObject(
            dataBase.objectsData[selectedObjIndex].Prefab,
            grid.CellToWorld(gridPos),
            dataBase.objectsData[selectedObjIndex]);

        GridData selectedData = dataBase.objectsData[selectedObjIndex].ID == 0 ? floorData : furnData;
        selectedData.AddObjAt(gridPos,dataBase.objectsData[selectedObjIndex].Size,dataBase.objectsData[selectedObjIndex].ID,index);

        previewSystem.UpdatePos(grid.CellToWorld(gridPos), false);
        return true;
    }

    private bool CheckPlacementValidity(Vector3Int gridPos, int selectedObjIndex)
    {
        Vector2Int size = dataBase.objectsData[selectedObjIndex].Size;
        Vector3 worldPos = grid.CellToWorld(gridPos);

        if (gridBoundaryCollider != null && !gridBoundaryCollider.OverlapPoint(worldPos))
        {
            return false; 
        }

        GridData selectedData = dataBase.objectsData[selectedObjIndex].ID == 0 ? floorData : furnData;
        return selectedData.CanPlaceObjAt(gridPos, size);
    }

    public void UpdateState(Vector3Int gridPos)
    {
        bool placementValidity = CheckPlacementValidity(gridPos, selectedObjIndex);
        previewSystem.UpdatePos(grid.CellToWorld(gridPos), placementValidity);
    }
}