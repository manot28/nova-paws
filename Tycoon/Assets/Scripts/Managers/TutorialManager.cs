using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private List<TutorialStep> steps;

    [Header("UI References")]
    [SerializeField] private GameObject tutorialCanvasObject;       // The parent panel holding the blocker & dialogue box
    [SerializeField] private TextMeshProUGUI instructionTextUI;     // TMP text displaying instructions
    [SerializeField] private Transform spotlightParent;             // A panel above the blocker where active buttons move

    private int currentStepIndex = 0;

    // Store original parents and sibling indices so we can put buttons back when done
    private Dictionary<Button, Transform> originalParents = new Dictionary<Button, Transform>();
    private Dictionary<Button, int> originalSiblingIndices = new Dictionary<Button, int>();

    private void Start()
    {
        // Cache original button locations
        foreach (var step in steps)
        {
            if (step.targetButton != null)
            {
                originalParents[step.targetButton] = step.targetButton.transform.parent;
                originalSiblingIndices[step.targetButton] = step.targetButton.transform.GetSiblingIndex();
            }
        }

        // Optional: Auto-start if it's a new game
        StartTutorial();
    }

    public void StartTutorial()
    {
        currentStepIndex = 0;
        tutorialCanvasObject.SetActive(true);
        ShowStep(currentStepIndex);
    }

    private void ShowStep(int index)
    {
        // Check if tutorial is finished
        if (index >= steps.Count)
        {
            EndTutorial();
            return;
        }

        // Restore previous button if it exists
        if (index > 0 && steps[index - 1].targetButton != null)
        {
            RestoreButton(steps[index - 1].targetButton);
        }

        var currentStep = steps[index];

        // 1. Update Dialogue Text
        instructionTextUI.text = currentStep.instructionText;

        // 2. Isolate and highlight the target button
        if (currentStep.targetButton != null)
        {
            HighlightButton(currentStep.targetButton);

            // Listen for the click to advance the tutorial
            currentStep.targetButton.onClick.RemoveListener(OnTargetButtonClicked);
            currentStep.targetButton.onClick.AddListener(OnTargetButtonClicked);
        }
        else
        {
            Debug.LogWarning($"Step {index} has no target button assigned!");
        }
    }

    private void HighlightButton(Button button)
    {
        // Move button to the spotlight parent (which sits ABOVE the full-screen blocker image)
        // This allows it to receive clicks while the rest of the UI is blocked.
        button.transform.SetParent(spotlightParent, true);

        // Optional: Bring it to the front of the spotlight container
        button.transform.SetAsLastSibling();
    }

    private void RestoreButton(Button button)
    {
        if (originalParents.ContainsKey(button))
        {
            button.transform.SetParent(originalParents[button], true);
            button.transform.SetSiblingIndex(originalSiblingIndices[button]);
        }
    }

    private void OnTargetButtonClicked()
    {
        // Clean up listener on the button just pressed
        if (currentStepIndex < steps.Count && steps[currentStepIndex].targetButton != null)
        {
            steps[currentStepIndex].targetButton.onClick.RemoveListener(OnTargetButtonClicked);
            RestoreButton(steps[currentStepIndex].targetButton);
        }

        // Move to next step
        currentStepIndex++;
        ShowStep(currentStepIndex);
    }

    private void EndTutorial()
    {
        tutorialCanvasObject.SetActive(false);
        Debug.Log("Tutorial Completed!");

        // Save state via PlayerPrefs if you don't want it to repeat on game restart
        PlayerPrefs.SetInt("HasCompletedTutorial", 1);
    }
}