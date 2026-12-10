
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    private List<GameObject> placedGameObjs = new();

    private class PlacedObjectInfo
    {
        public int buildingId;
        public Vector3Int gridPosition;
    }

    private Dictionary<int, PlacedObjectInfo> placedInfo = new();

    // Creates a building and returns its index
    internal int PlaceObject(
        GameObject prefab,
        Vector3 pos,
        ObjectData objectData)
    {
        GameObject newObject = Instantiate(prefab);

        BuildingIncomeController incomeController =
            newObject.GetComponent<BuildingIncomeController>();

        if (incomeController != null)
            incomeController.Initialize(objectData);

        newObject.transform.position = pos;

        placedGameObjs.Add(newObject);

        return placedGameObjs.Count - 1;
    }

    // Called after a building is successfully placed
    public void RegisterPlacement(
        int index,
        int buildingId,
        Vector3Int gridPosition)
    {
        placedInfo[index] = new PlacedObjectInfo
        {
            buildingId = buildingId,
            gridPosition = gridPosition
        };
    }

    // Collect all placed buildings for saving
    public void CollectBuildings(SaveData data)
    {
        data.placedBuildings.Clear();

        foreach (var item in placedInfo)
        {
            int index = item.Key;

            if (index < 0 || index >= placedGameObjs.Count)
                continue;

            GameObject obj = placedGameObjs[index];

            if (obj == null)
                continue;

            BuildingIncomeController income =
                obj.GetComponent<BuildingIncomeController>();

            int level = income != null? income.CurrentLvl: 1;
            Debug.Log($"SAVING BUILDING: ID = {item.Value.buildingId}, " +$"Level = {level}");
            Vector3Int pos = item.Value.gridPosition;

            data.placedBuildings.Add(new SavedBuildingData
            {
                buildingId = item.Value.buildingId,
                gridX = pos.x,
                gridY = pos.y,
                gridZ = pos.z,
                buildingLevel = level
            });
        }
    }
    public int GetLastPlacedIndex()
    {
        return placedGameObjs.Count - 1;
    }
    internal GameObject GetLastPlacedObject()
    {
        if (placedGameObjs.Count == 0)
            return null;

        return placedGameObjs[placedGameObjs.Count - 1];
    }

    internal GameObject RemoveObjectAt(int gameObjectIndex)
    {
        if (gameObjectIndex < 0 ||
            gameObjectIndex >= placedGameObjs.Count ||
            placedGameObjs[gameObjectIndex] == null)
            return null;

        GameObject objToRemove = placedGameObjs[gameObjectIndex];

        placedGameObjs[gameObjectIndex] = null;

        placedInfo.Remove(gameObjectIndex);

        Destroy(objToRemove);

        return objToRemove;
    }
    public void ClearAllBuildings()
    {
        foreach (GameObject obj in placedGameObjs)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        placedGameObjs.Clear();
        placedInfo.Clear();
    }
}
