using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
    public List<TutorialTask> tasks;
    public int currentTaskIndex = 0;
    public bool tutorialCompleted = false;

    void Start()
    {

    }

    void Update()
    {
        if (tasks != null && currentTaskIndex < tasks.Count && tasks[currentTaskIndex].completed)
        {
            currentTaskIndex++;
            if (currentTaskIndex >= tasks.Count)
            {
                tutorialCompleted = true;
                Debug.Log("Tutorial Completed");
            }
        }
    }
}