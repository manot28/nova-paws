using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class TutorialStep
{
    [TextArea(2, 3)]
    public string instructionText;

    public enum StepType { SingleClickButton, EarnMoneyMilestone, RuntimeSpawnedButton }
    public StepType stepType;

    [Header(" Single Click Button")]
    public Button targetButton;

    [Header(" Earn Money Milestone")]
    public int targetMoneyGoal = 100;
}