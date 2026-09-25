using UnityEngine;
using UnityEngine.EventSystems;

public class GameCamera : MonoBehaviour
{
    private Vector3 _touchStart;

    public float MinZ = 1f;
    public float MaxZ = 9f;
    public float Sensitivity = 0.3f;
    public float ZoomSensitivity = 0.1f;

    void Update()
    {
        // 1. PINCH ZOOM (Two Fingers)
        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            // Block zoom if either finger is over a UI element (e.g., ScrollView)
            if (EventSystem.current.IsPointerOverGameObject(touch0.fingerId) ||
                EventSystem.current.IsPointerOverGameObject(touch1.fingerId))
            {
                return;
            }

            Vector2 touchZeroPrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touchOnePrevPos = touch1.position - touch1.deltaPosition;

            float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float currentMagnitude = (touch0.position - touch1.position).magnitude;
            float difference = currentMagnitude - prevMagnitude;

            Zoom(difference);
            return; // Skip drag logic when pinching
        }

        // 2. PAN CAMERA (Single Mouse Click / Single Touch)
        if (Input.GetMouseButtonDown(0))
        {
            // Do not begin dragging if pointer starts over UI
            if (IsPointerOverUI())
                return;

            _touchStart = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0))
        {
            // Do not update drag if pointer originated over UI
            if (IsPointerOverUI())
                return;

            Vector3 direction = _touchStart - Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Camera.main.transform.position += direction * Sensitivity;
        }
    }

    private void Zoom(float increment)
    {
        Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize - increment * ZoomSensitivity, MinZ, MaxZ);
    }

    // Helper method handling both standalone mouse and mobile touches
    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            return EventSystem.current.IsPointerOverGameObject(touch.fingerId);
        }

        return EventSystem.current.IsPointerOverGameObject();
    }
}