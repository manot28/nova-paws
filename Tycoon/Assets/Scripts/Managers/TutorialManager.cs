using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private List<TutorialStep> steps;

    [Header("UI References")]
    [SerializeField] private GameObject tutorialCanvasObject;
    [SerializeField] private TextMeshProUGUI instructionTextUI;
    [SerializeField] private Transform spotlightParent;
    [SerializeField] private GameObject spotlightRing;
    [SerializeField] private Transform spotlightRingTransform;

    private int currentStepIndex = 0;

    private Dictionary<Button, Transform> originalParents = new Dictionary<Button, Transform>();
    private Dictionary<Button, Vector3> originalLocalPositions = new Dictionary<Button, Vector3>();
    private Dictionary<Button, int> originalSiblingIndices = new Dictionary<Button, int>();

    [SerializeField] private List<Button> buttons;

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasCompletedTutorial)
        {
            if (tutorialCanvasObject != null) tutorialCanvasObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        foreach (var step in steps)
        {
            if (step.targetButton != null && !originalParents.ContainsKey(step.targetButton))
            {
                CacheButtonOriginalData(step.targetButton);
            }
        }

        StartTutorial();

        foreach (Button but in buttons)
        {
            but.onClick.AddListener(() => {tutorialCanvasObject.SetActive(true);});
        }
    }

    private void CacheButtonOriginalData(Button btn)
    {
        if (btn != null && !originalParents.ContainsKey(btn))
        {
            originalParents[btn] = btn.transform.parent;
            originalLocalPositions[btn] = btn.transform.localPosition;
            originalSiblingIndices[btn] = btn.transform.GetSiblingIndex();
        }
    }

    private void Update()
    {
        if (currentStepIndex < steps.Count)
        {
            var currentStep = steps[currentStepIndex];

            if (currentStep.stepType == TutorialStep.StepType.EarnMoneyMilestone)
            {
                if (GameController.Instance != null && GameController.Instance.MoneyCh >= currentStep.targetMoneyGoal)
                {
                    AdvanceStep();
                }
            }
        }
    }

    public void StartTutorial()
    {
        currentStepIndex = 0;
        tutorialCanvasObject.SetActive(true);
        ShowStep(currentStepIndex);
    }

    private void ShowStep(int index)
    {
        if (index >= steps.Count)
        {
            EndTutorial();
            return;
        }

        var currentStep = steps[index];
        instructionTextUI.text = currentStep.instructionText;

        Button buttonToTarget = null;

        if (currentStep.stepType == TutorialStep.StepType.SingleClickButton)
        {
            buttonToTarget = currentStep.targetButton;
        }
        else if (currentStep.stepType == TutorialStep.StepType.EarnMoneyMilestone)
        {
            if (spotlightRing != null) spotlightRing.gameObject.SetActive(false);
            return;
        }

        if (buttonToTarget != null)
        {
            CacheButtonOriginalData(buttonToTarget);
            HighlightButton(buttonToTarget);

            if (spotlightRing != null && spotlightRingTransform != null)
            {
                spotlightRingTransform.position = buttonToTarget.transform.position;
                spotlightRing.gameObject.SetActive(true);
            }

            buttonToTarget.onClick.RemoveListener(OnTargetButtonClicked);
            buttonToTarget.onClick.AddListener(OnTargetButtonClicked);
        }
        else
        {
            if (spotlightRing != null) spotlightRing.gameObject.SetActive(false);
        }
    }

    private void HighlightButton(Button button)
    {
        if (spotlightParent == null) return;
        button.transform.SetParent(spotlightParent, true);
        button.gameObject.SetActive(true);
        button.transform.SetAsLastSibling();
    }

    private void RestoreButton(Button button)
    {
        if (button != null && originalParents.ContainsKey(button))
        {
            button.transform.SetParent(originalParents[button], true);
            button.transform.SetSiblingIndex(originalSiblingIndices[button]);
            button.transform.localPosition = originalLocalPositions[button];
        }
    }

    private void OnTargetButtonClicked()
    {
        AdvanceStep();
    }

    private void AdvanceStep()
    {
        if (currentStepIndex < steps.Count)
        {
            var currentStep = steps[currentStepIndex];

            Button buttonToRestore = null;
            if (currentStep.stepType == TutorialStep.StepType.SingleClickButton)
            {
                buttonToRestore = currentStep.targetButton;
            }

            if (buttonToRestore != null)
            {
                buttonToRestore.onClick.RemoveListener(OnTargetButtonClicked);
                RestoreButton(buttonToRestore);
            }
        }

        currentStepIndex++;
        ShowStep(currentStepIndex);
    }

    private void EndTutorial()
    {
        tutorialCanvasObject.SetActive(false);
        if (spotlightRing != null) spotlightRing.gameObject.SetActive(false);

        Debug.Log("Tutorial Complete");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.HasCompletedTutorial = true;
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame();
        }

        Destroy(gameObject);
    }
}