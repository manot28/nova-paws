using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    private List<GameObject> placedGameObjs = new();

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

    internal void RemoveObjectAt(int gameObjectIndex)
    {
        if (placedGameObjs.Count <= gameObjectIndex 
            || placedGameObjs[gameObjectIndex] == null)
            return;
        Destroy(placedGameObjs[gameObjectIndex]);
        placedGameObjs[gameObjectIndex] = null;
    }
}
