using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Management;

public class TutorialController : MonoBehaviour
{
    public List<TutorialTask> tasks;
    public int currentTaskIndex = 0;
    public bool tutorialCompleted = false;

    void Update()
    {
        if (tasks != null && currentTaskIndex < tasks.Count && tasks[currentTaskIndex].completed)
        {
            currentTaskIndex++;
            if (currentTaskIndex >= tasks.Count)
            {
                tutorialCompleted = true;
            }
        }
    }
}