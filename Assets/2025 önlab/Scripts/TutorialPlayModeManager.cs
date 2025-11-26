using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialPlayModeManager : MonoBehaviour
{
    IHTutorial tutorial;
    int currentTaskIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        SubscribeToTargetAreaEvents();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TaskDone()
    {
        if (tutorial != null && currentTaskIndex < tutorial.tasks.Count && tutorial.tasks[currentTaskIndex].completed)
        {
            currentTaskIndex++;
            if (currentTaskIndex >= tutorial.tasks.Count)
            {
                // Tutorial completed
            }
            else
            {
                SubscribeToTargetAreaEvents();
            }
        }
    }

    void SubscribeToTargetAreaEvents()
    {
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            if (targetArea.taskID == tutorial.tasks[currentTaskIndex].id)
                targetArea.TargetNumberChanged += ProgressChanged;
        }
    }

    void ProgressChanged(object sender, EventArgs e)
    {
        int targetNumber = 0;
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            if (targetArea.taskID == tutorial.tasks[currentTaskIndex].id)
                targetNumber += targetArea.objectsInside;
        }

        if (targetNumber == tutorial.tasks[currentTaskIndex].targetNumber)
        {
            //task done
        }
    }
}
