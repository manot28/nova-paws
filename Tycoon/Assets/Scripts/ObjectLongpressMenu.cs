using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectLongpressMenu : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Settings")]
    [SerializeField] private float holdDuration = 0.5f; // Time in seconds required to trigger long press
    [SerializeField] private float cancelThreshold = 30f; // Max pixel movement allowed before canceling hold

    [Header("UI Menu")]
    [SerializeField] private GameObject infoMenu; // Drag your info menu panel here
    [SerializeField] private TextMeshProUGUI TMProShown;
    [SerializeField] private string textShown;
    private bool isPressed = false;
    private bool isMenuOpen = false;
    private float pressTimer = 0f;
    private Vector2 startPosition;

    private void Start()
    {
        if (infoMenu != null)
            infoMenu.SetActive(false);
    }

    // Triggered when mouse down or first finger touch begins on this object
    public void OnPointerDown(PointerEventData eventData)
    {
        if (isMenuOpen) return; // If menu is already open, ignore new presses here

        // Ignore if more than 1 finger is down (prevents multi-touch bugs)
        if (Input.touchCount > 1) return;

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
        // 1. HANDLE CLOSING THE MENU WHEN CLICKING/TAPPING ANYWHERE ELSE
        if (isMenuOpen)
        {
            // Check for Mouse Click (PC) or Touch (Mobile)
            bool clickedOutside = false;

            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log("yay");
                clickedOutside = true;
            }
            else if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                Debug.Log("yay");
                clickedOutside = true;
            }

            if (clickedOutside)
            {
                // Optional: If you clicked *on* the info menu itself, you might want to keep it open.
                // But for a simple click-anywhere-to-close, this closes it instantly:
                CloseMenu();
            }
            return; // Skip holding logic while menu is open
        }

        // 2. HANDLE HOLDING TO OPEN THE MENU
        if (!isPressed) return;

        Vector2 currentPos = startPosition;
        if (Input.touchCount > 0)
        {
            currentPos = Input.GetTouch(0).position;
        }
        else
        {
            currentPos = Input.mousePosition;
        }

        // If the player drags their finger or mouse too far, cancel the hold
        if (Vector2.Distance(startPosition, currentPos) > cancelThreshold)
        {
            ResetHold();
            return;
        }

        // Count up the timer
        pressTimer += Time.deltaTime;

        // If timer reaches required duration, open the menu!
        if (pressTimer >= holdDuration)
        {
            Debug.Log("yay");
            isPressed = false;
            OpenMenu();
        }
    }

    private void OpenMenu()
    {
        TMProShown.text = textShown;
        isMenuOpen = true;
        if (infoMenu != null)
        {
            Debug.Log("yay");
            infoMenu.SetActive(true);
        }
    }

    private void CloseMenu()
    {
        isMenuOpen = false;
        if (infoMenu != null)
        {
            infoMenu.SetActive(false);
        }
    }

    private void ResetHold()
    {
        isPressed = false;
        pressTimer = 0f;
    }
}