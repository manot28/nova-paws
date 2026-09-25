using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerInput : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera;

    public event Action OnClicked, OnExit;

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
            OnClicked?.Invoke();
        if(Input.GetMouseButtonDown(1))
            OnExit?.Invoke();
    }

    public bool IsPointerOverUI()
        => EventSystem.current.IsPointerOverGameObject();



    public Vector3 GetSelectedMapPos()
    {
        Vector3 pointerPosition;

#if UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount > 0)
            pointerPosition = Input.GetTouch(0).position;
        else return Vector3.zero;
#else
        pointerPosition = Input.mousePosition;
#endif

        Vector3 worldPosition = sceneCamera.ScreenToWorldPoint(new Vector3(pointerPosition.x, pointerPosition.y,-sceneCamera.transform.position.z));
        worldPosition.z = 0;
        return worldPosition;
    }
}