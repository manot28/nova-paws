using UnityEngine;
using UnityEngine.EventSystems;
public class GameCamera : MonoBehaviour
{
    private Vector3 _touchStart;
    private bool _isDragging;

    public float MinZ = 1f;
    public float MaxZ = 9f;
    public float Sensitivity = 0.3f;
    public float ZoomSensitivity = 0.1f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _touchStart = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }


        if (Input.touchCount == 2 )
        {
            Touch touch0 = (Touch)Input.GetTouch(0);
            Touch touch1 = (Touch)Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touchOnePrevPos = touch1.position - touch1.deltaPosition;

            float prevMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float currentMagnitude = (touch0.position - touch1.position).magnitude; 
            float difference = currentMagnitude - prevMagnitude;
            Zoom(difference);

        }
        if (Input.GetMouseButton(0))
        {
            Vector3 direction = _touchStart - Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Camera.main.transform.position += direction * Sensitivity;
        }
    }

    void Zoom(float increment)
    {
        Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize - increment * ZoomSensitivity, MinZ, MaxZ);
    }
}