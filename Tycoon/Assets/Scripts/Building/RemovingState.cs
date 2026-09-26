using System;
using UnityEngine;

public class RemovingState : iBuildingState
{
    private int gameObjectIndex = -1;
    Grid grid;
    PreviewSystem previewSystem;
    GridData floorData;
    GridData furnData;
    ObjectPlacer ObjectPlacer;
    Action<GameObject> onRemoveCallback;

    public RemovingState(Grid grid,
                         PreviewSystem previewSystem,
                         GridData floorData,
                         GridData furnData,
                         ObjectPlacer objectPlacer,
                         Action<GameObject> onRemoveCallback = null)
    {
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.floorData = floorData;
        this.furnData = furnData;
        ObjectPlacer = objectPlacer;
        this.onRemoveCallback = onRemoveCallback;

        previewSystem.StartShowingRemovePreview();
    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public bool OnAction(Vector3Int gridPos)
    {
        GridData selectedData = null;
        if (furnData.CanPlaceObjAt(gridPos, Vector2Int.one) == false)
        {
            selectedData = furnData;
        }
        else if (floorData.CanPlaceObjAt(gridPos, Vector2Int.one) == false)
        {
            selectedData = floorData;
        }

        if (selectedData == null) return false;

        gameObjectIndex = selectedData.GetRepresentationIndex(gridPos);
        if (gameObjectIndex == -1) return false;

        selectedData.RemoveObjectAt(gridPos);

        // Remove and receive reference back
        GameObject destroyedObj = ObjectPlacer.RemoveObjectAt(gameObjectIndex);
        if (destroyedObj != null)
        {
            onRemoveCallback?.Invoke(destroyedObj);
        }

        Vector3 cellPos = grid.CellToWorld(gridPos);
        previewSystem.UpdatePos(cellPos, CHeckIfSelectionValid(gridPos));

        return true;
    }

    private bool CHeckIfSelectionValid(Vector3Int gridPos)
    {
        return !(furnData.CanPlaceObjAt(gridPos, Vector2Int.one) &&
                 floorData.CanPlaceObjAt(gridPos, Vector2Int.one));
    }

    public void UpdateState(Vector3Int gridPos)
    {
        bool validity = CHeckIfSelectionValid(gridPos);
        previewSystem.UpdatePos(grid.CellToWorld(gridPos), validity);
    }
}