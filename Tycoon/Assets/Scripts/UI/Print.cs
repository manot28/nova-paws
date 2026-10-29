using System.Collections;
using TMPro;
using UnityEngine;

public class Print : MonoBehaviour
{
    private TMP_Text textComponent;
    [SerializeField] private float timeBetweenChars = 0.05f;
    private Coroutine typingCoroutine;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (textComponent != null && !string.IsNullOrEmpty(textComponent.text))
        {
            textComponent.maxVisibleCharacters = 0;
            ShowText(textComponent.text);
        }
    }

    public void ShowText(string fullText)
    {
        // Stop any currently running typing effect so they don't overlap
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeTextRoutine(fullText));
    }

    private IEnumerator TypeTextRoutine(string fullText)
    {
        // 1. Assign the text first
        textComponent.text = fullText;

        // 2. Wait a frame (or use ForceMeshUpdate after a small delay) 
        // to let TextMeshPro fully build the text layout and character array.
        textComponent.SetText(fullText);
        textComponent.ForceMeshUpdate();

        yield return null; // Let TMP finish internal geometry generation

        int totalChars = textComponent.textInfo.characterCount;
        textComponent.maxVisibleCharacters = 0;

        for (int i = 0; i <= totalChars; i++)
        {
            textComponent.maxVisibleCharacters = i;
            yield return new WaitForSeconds(timeBetweenChars);
        }

        typingCoroutine = null;
    }
}