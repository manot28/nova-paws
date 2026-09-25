using UnityEngine;

public interface iBuildingState
{
    void EndState();
    bool OnAction(Vector3Int gridPos);
    void UpdateState(Vector3Int gridPos);
}