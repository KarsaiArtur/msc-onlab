using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TutorialTask : MonoBehaviour
{
    public int goal;
    public int progression;
    public bool completed = false;
    public TutorialController tutorialController;
    public string description;
    public event EventHandler ProgressChanged;

    public void TaskCompleted()
    {
        completed = true;
        if (tutorialController != null)
        {
            tutorialController.TaskDone();
        }
    }

    public void RaiseChange()
    {
        ProgressChanged?.Invoke(this, EventArgs.Empty);
    }
}
