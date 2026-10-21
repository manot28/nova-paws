using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TutorialStep
{
    [TextArea(2, 4)]
    public string instructionText; // What the dialogue box says

    public Button targetButton;    // The button the player MUST press to proceed
}