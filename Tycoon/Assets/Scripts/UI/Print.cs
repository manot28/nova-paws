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
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeTextRoutine(fullText));
    }

    private IEnumerator TypeTextRoutine(string fullText)
    {
        textComponent.text = fullText;

        textComponent.SetText(fullText);
        textComponent.ForceMeshUpdate();

        yield return null; 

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