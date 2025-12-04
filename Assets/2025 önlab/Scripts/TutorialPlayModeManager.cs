using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialPlayModeManager : MonoBehaviour
{
    static private TutorialPlayModeManager instance;
    static public TutorialPlayModeManager Instance
    {
        get
        {
            return instance;
        }
    }
    public IHTutorial currentTutorial;
    int currentTaskIndex = 0;
    public bool isInPlayMode = false;

    void Start()
    {
        instance = this;
        //SubscribeToTargetAreaEvents();
    }

    public void LoadTutorial(IHTutorial tutorial)
    {
        currentTutorial = tutorial;
        isInPlayMode = true;
        SceneManager.LoadScene("TutorialEditor");
    }

    public void ExitTutorial()
    {
        isInPlayMode = false;
        currentTutorial = null;
        SceneManager.LoadScene("TutorialMakerHub");
    }

    public void TaskDone()
    {
        if (currentTutorial != null && currentTaskIndex < currentTutorial.tasks.Count && currentTutorial.tasks[currentTaskIndex].completed)
        {
            currentTaskIndex++;
            if (currentTaskIndex >= currentTutorial.tasks.Count)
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
            if (targetArea.taskID == currentTutorial.tasks[currentTaskIndex].id)
                targetArea.TargetNumberChanged += ProgressChanged;
        }
    }

    void ProgressChanged(object sender, EventArgs e)
    {
        int targetNumber = 0;
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            if (targetArea.taskID == currentTutorial.tasks[currentTaskIndex].id)
                targetNumber += targetArea.objectsInside;
        }

        if (targetNumber == currentTutorial.tasks[currentTaskIndex].targetNumber)
        {
            //task done
        }
    }
}
