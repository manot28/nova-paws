using UnityEngine;
using System.Collections.Generic;
using System;
public class GridData
{
    Dictionary<Vector3Int, PlacementData> placedObjData = new();

    public void AddObjAt(Vector3Int gridPos, Vector2Int objSize, int ID, int objIndex)
    {
        List<Vector3Int> posToOccupy = CalcPositions(gridPos, objSize);
        PlacementData data = new PlacementData(posToOccupy, ID, objIndex);
        foreach(var pos in posToOccupy)
        {
            if (placedObjData.ContainsKey(pos))
                throw new Exception("Dictionary contains " + pos);
            placedObjData[pos] = data;
        }
    }

    private List<Vector3Int> CalcPositions(Vector3Int gridPos, Vector2Int objSize)
    {
        List<Vector3Int> returnVal = new();
        for(int x = 0; x < objSize.x; x++)
        {
            for (int y = 0; y < objSize.y; y++)
            {
                returnVal.Add(gridPos + new Vector3Int(x, y, 0));
            }
        }
        return returnVal;
    }

    public bool CanPlaceObjAt(Vector3Int gridPos, Vector2Int objSize)
    {
        List<Vector3Int> posToOccupy = CalcPositions(gridPos, objSize);
        foreach(var pos in posToOccupy)
        {
            if (placedObjData.ContainsKey(pos))
                return false;
        }
        return true;
    }

    internal int GetRepresentationIndex(Vector3Int gridPos)
    {
        if (placedObjData.ContainsKey(gridPos) == false)
            return -1;
        return placedObjData[gridPos].PlacedObjIndex;
    }

    internal void RemoveObjectAt(Vector3Int gridPos)
    {
        foreach (var pos in placedObjData[gridPos].occupiedPositions)
        {
            placedObjData.Remove(pos);
        }
    }
}
public class PlacementData
{
    public List<Vector3Int> occupiedPositions;
    public int ID;
    public int PlacedObjIndex;

    public PlacementData(List<Vector3Int> occupiedPositions, int iD, int placedObjIndex)
    {
        this.occupiedPositions = occupiedPositions;
        ID = iD;
        PlacedObjIndex = placedObjIndex;
    }
}