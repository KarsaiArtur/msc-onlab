using System;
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
        TutorialManager_old.instance.currentTutorialController = this;
    }

    public void TaskDone()
    {
        if (tasks != null && currentTaskIndex < tasks.Count && tasks[currentTaskIndex].completed)
        {
            currentTaskIndex++;
            tasks[currentTaskIndex - 1].RaiseChange();
            if (currentTaskIndex >= tasks.Count)
            {
                TutorialManager_old.instance.CompleteCurrentTutorial();
            }
            TaskDone();
        }
    }

    public string GetDescription()
    {
        if (tasks != null && currentTaskIndex < tasks.Count)
        {
            return tasks[currentTaskIndex].description;
        }
        return "Completed";
    }

    public string GetTutorialProg()
    {
        if (tasks != null && currentTaskIndex < tasks.Count)
        {
            return currentTaskIndex + "/" + tasks.Count;
        }
        return "Done";
    }

    public string GetTaskProg()
    {
        if (tasks != null && currentTaskIndex < tasks.Count && tasks[currentTaskIndex].progression < tasks[currentTaskIndex].goal)
        {
            return tasks[currentTaskIndex].progression + "/" + tasks[currentTaskIndex].goal;
        }
        return "Done";
    }
}