using UnityEngine;
using UnityEngine.EventSystems;

public class GameCamera : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float panSensitivity = 1f;

    [Header("Zoom")]
    [SerializeField] private float minZoom = 1f;
    [SerializeField] private float maxZoom = 9f;
    [SerializeField] private float pinchZoomSensitivity = 0.01f;

    [Header("Placement")]
    [SerializeField] private PlacementSystem placementSystem;

    public bool CanMoveCamera = true;
    private Camera cam;
    private Vector3 dragStartWorldPosition;
    private bool touchStartedOverUI;
    private bool wasPinching;

    private void Awake()
    {
        cam = Camera.main;
    }



    private void Update()
    {
        if (!CanUseCamera())
        {
            ResetInputState();
            return;
        }

        // Mobile/touch input
        if (Input.touchCount > 0)
        {
            HandleTouchInput();
        }

        ClampCameraPosition();
    }
    public void SetCameraMovement(bool canMove)
    {
        CanMoveCamera = canMove;
        if (!canMove)
        {
            ResetInputState(); // Clears any stuck touch states immediately
        }
    }
    private bool CanUseCamera()
    {
        if (!CanMoveCamera)
            return false;

        return true;
    }

    private void HandleTouchInput()
    {
        // PINCH ZOOM
        if (Input.touchCount >= 2)
        {
            HandlePinchZoom();
            wasPinching = true;
            return;
        }

        if (wasPinching)
        {
            wasPinching = false;
            return;
        }

        // ONE FINGER PAN
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            touchStartedOverUI = IsTouchOverUI(touch.fingerId);

            if (touchStartedOverUI)
                return;

            dragStartWorldPosition =
                cam.ScreenToWorldPoint(touch.position);
        }

        if (touchStartedOverUI)
            return;

        if (touch.phase == TouchPhase.Moved)
        {
            Vector3 currentWorldPosition =
                cam.ScreenToWorldPoint(touch.position);

            Vector3 direction =
                dragStartWorldPosition - currentWorldPosition;

            cam.transform.position += direction * panSensitivity;

            // Important:
            // recalculate after moving the camera.
            dragStartWorldPosition =
                cam.ScreenToWorldPoint(touch.position);
        }

        if (touch.phase == TouchPhase.Ended ||
            touch.phase == TouchPhase.Canceled)
        {
            touchStartedOverUI = false;
        }
    }

    private void HandlePinchZoom()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        // If either finger is interacting with UI,
        // don't zoom the world.
        if (IsTouchOverUI(touch0.fingerId) ||
            IsTouchOverUI(touch1.fingerId))
        {
            return;
        }

        Vector2 previous0 =
            touch0.position - touch0.deltaPosition;

        Vector2 previous1 =
            touch1.position - touch1.deltaPosition;

        float previousDistance =
            Vector2.Distance(previous0, previous1);

        float currentDistance =
            Vector2.Distance(touch0.position, touch1.position);

        float difference =
            currentDistance - previousDistance;

        cam.orthographicSize = Mathf.Clamp(
            cam.orthographicSize -
            difference * pinchZoomSensitivity,
            minZoom,
            maxZoom
        );
    }

    private bool IsTouchOverUI(int fingerId)
    {
        if (EventSystem.current == null)
            return false;

        return EventSystem.current
            .IsPointerOverGameObject(fingerId);
    }

    private void ClampCameraPosition()
    {
        Vector3 position = cam.transform.position;
        position.x = Mathf.Clamp(position.x, -3,3);
        position.y = Mathf.Clamp(position.y, -3,3);
        cam.transform.position = position;
    }

    private void ResetInputState()
    {
        touchStartedOverUI = false;
        wasPinching = false;
    }
}