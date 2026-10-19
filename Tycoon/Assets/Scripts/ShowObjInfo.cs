using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ShowObjInfo : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float holdDuration = 0.5f; // Time in seconds required to trigger long press
    [SerializeField] private float cancelThreshold = 30f; // Max pixel movement allowed before canceling hold

    [Header("Events")]
    public UnityEvent OnLongPress;
    public UnityEvent OnPressCanceled;

    [SerializeField] private GameObject menu;

    private bool isPressed = false;
    private float pressTimer = 0f;
    private Vector2 startPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        // Check for 1 finger or left mouse click
        if (Input.touchCount > 1) return; // Ignore if more than 1 finger is down

        isPressed = true;
        pressTimer = 0f;
        startPosition = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetHold();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetHold();
    }

    private void Update()
    {
        if (!isPressed) return;

        // Check current pointer position (Touch or Mouse)
        Vector2 currentPos = startPosition;
        if (Input.touchCount > 0)
        {
            currentPos = Input.GetTouch(0).position;
        }
        else
        {
            currentPos = Input.mousePosition;
        }

        // If the player drags their finger too far, cancel the hold
        if (Vector2.Distance(startPosition, currentPos) > cancelThreshold)
        {
            ResetHold();
            OnPressCanceled?.Invoke();
            return;
        }

        // Count up the timer
        pressTimer += Time.deltaTime;

        // If timer reaches the required duration, trigger the long press!
        if (pressTimer >= holdDuration)
        {
            isPressed = false; // Prevent triggering multiple times
            OnLongPress?.Invoke();
        }
    }

    private void ResetHold()
    {
        if (isPressed)
        {
            OnPressCanceled?.Invoke();
        }
        isPressed = false;
        pressTimer = 0f;
    }
}
