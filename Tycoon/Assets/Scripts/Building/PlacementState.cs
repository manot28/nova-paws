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

    public PlacementState(
                          int iD,
                          Grid grid,
                          PreviewSystem previewSystem,
                          ObjDataBaseSO dataBase,
                          GridData floorData,
                          GridData furnData,
                          ObjectPlacer objectPlacer)
    {
        ID = iD;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.dataBase = dataBase;
        this.floorData = floorData;
        this.furnData = furnData;
        ObjectPlacer = objectPlacer;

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
        selectedData.AddObjAt(gridPos,
            dataBase.objectsData[selectedObjIndex].Size,
            dataBase.objectsData[selectedObjIndex].ID,
            index);

        previewSystem.UpdatePos(grid.CellToWorld(gridPos), false);
        return true;
    }
    private bool CheckPlacementValidity(Vector3Int gridPos, int selectedObjIndex)
    {
        GridData selectedData = dataBase.objectsData[selectedObjIndex].ID == 0 ? floorData : furnData;
        return selectedData.CanPlaceObjAt(gridPos, dataBase.objectsData[selectedObjIndex].Size);
    }

    public void UpdateState(Vector3Int gridPos)
    {
        bool placementValidity = CheckPlacementValidity(gridPos, selectedObjIndex);
        previewSystem.UpdatePos(grid.CellToWorld(gridPos), placementValidity);
    }
}
