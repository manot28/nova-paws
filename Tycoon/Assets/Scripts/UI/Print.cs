using System.Collections;
using TMPro;
using UnityEngine;

public class Print : MonoBehaviour
{
     private TMP_Text textComponent;
    [SerializeField] private float timeBetweenChars = 0.05f;

    private void OnEnable()
    {
        textComponent = GetComponent<TMP_Text>();
        ShowText(textComponent.text);
    }
    public void ShowText(string fullText)
    {
        textComponent.text = fullText;
        StartCoroutine(TypeTextRoutine());
    }

    private IEnumerator TypeTextRoutine()
    {
        // Force text mesh layout generation to know total characters
        textComponent.ForceMeshUpdate();
        int totalChars = textComponent.textInfo.characterCount;

        textComponent.maxVisibleCharacters = 0;

        for (int i = 0; i <= totalChars; i++)
        {
            textComponent.maxVisibleCharacters = i;
            yield return new WaitForSeconds(timeBetweenChars);
        }
    }
}