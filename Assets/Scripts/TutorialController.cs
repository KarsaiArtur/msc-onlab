using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Management;

public class TutorialController : MonoBehaviour
{
    public List<TutorialTask> tasks;
    public int currentTaskIndex = 0;

    void Start()
    {
        if (tasks != null)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                tasks[i].tutorialController = this;
            }
        }
    }

    public void TaskDone()
    {
        if (tasks != null && currentTaskIndex < tasks.Count && tasks[currentTaskIndex].completed)
        {
            currentTaskIndex++;
            if (currentTaskIndex >= tasks.Count)
            {
                TutorialManager.instance.CompleteCurrentTutorial();
            }
            TaskDone();
        }
    }
}