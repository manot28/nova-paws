using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    private List<GameObject> placedGameObjs = new();

    // Returns int again so PlacementState stays happy
    internal int PlaceObject(GameObject prefab, Vector3 pos, ObjectData objectData)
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

    // Helper for PlacementSystem to get the last placed GameObject
    internal GameObject GetLastPlacedObject()
    {
        if (placedGameObjs.Count == 0) return null;
        return placedGameObjs[placedGameObjs.Count - 1];
    }

    internal GameObject RemoveObjectAt(int gameObjectIndex)
    {
        if (gameObjectIndex < 0 || gameObjectIndex >= placedGameObjs.Count || placedGameObjs[gameObjectIndex] == null)
            return null;

        GameObject objToRemove = placedGameObjs[gameObjectIndex];
        placedGameObjs[gameObjectIndex] = null;
        Destroy(objToRemove);

        return objToRemove;
    }
}