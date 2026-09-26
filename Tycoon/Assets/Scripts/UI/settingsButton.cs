using System.Collections;
using UnityEngine;

public class settingsButton : MonoBehaviour
{
    [SerializeField] private float interval = 3f;
    [SerializeField] private float rotateDegrees = 30f;
    [SerializeField] private float rotateDuration = 0.3f;

    private Coroutine rotateCoroutine;

    // Triggered every time the GameObject is activated/opened
    private void OnEnable()
    {
        rotateCoroutine = StartCoroutine(RotateEveryInterval());
    }

    // Triggered when the GameObject is disabled/closed
    private void OnDisable()
    {
        if (rotateCoroutine != null)
        {
            StopCoroutine(rotateCoroutine);
            rotateCoroutine = null;
        }
    }

    private IEnumerator RotateEveryInterval()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            Quaternion startRotation = transform.rotation;
            Quaternion targetRotation = startRotation * Quaternion.Euler(0f, 0f, rotateDegrees);

            float elapsed = 0f;
            while (elapsed < rotateDuration)
            {
                elapsed += Time.deltaTime;
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, elapsed / rotateDuration);
                yield return null;
            }

            transform.rotation = targetRotation;
        }
    }
}