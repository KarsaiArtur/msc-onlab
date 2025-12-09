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
    public int currentTaskIndex = 0;
    public bool isInPlayMode = false;

    void Start()
    {
        instance = this;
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

    public void InitTargetAreas()
    {
        StartCoroutine(InitTargetAreasDelay());
    }

    public IEnumerator InitTargetAreasDelay()
    {
        yield return new WaitForSeconds(1f);
        SubscribeToTargetAreaEvents();
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            targetArea.startingObjectsInside = targetArea.objectsInside;
        }
    }

    void SubscribeToTargetAreaEvents()
    {
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            if (currentTaskIndex > 0 && targetArea.taskID == currentTutorial.tasks[currentTaskIndex - 1].id)
                targetArea.TargetNumberChanged -= ProgressChanged;
            if (targetArea.taskID == currentTutorial.tasks[currentTaskIndex].id)
                targetArea.TargetNumberChanged += ProgressChanged;
        }
    }

    void ProgressChanged(object sender, EventArgs e)
    {
        int targetNumber = 0;
        if (currentTutorial.tasks[currentTaskIndex].detectMode == DetectMode.DETECT_OBJECTS && currentTutorial.tasks[currentTaskIndex].objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS)
        {
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskID == currentTutorial.tasks[currentTaskIndex].id)
                    targetNumber += targetArea.objectsInside;
            }
        }
        if (currentTutorial.tasks[currentTaskIndex].detectMode == DetectMode.DETECT_OBJECTS && currentTutorial.tasks[currentTaskIndex].objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS)
        {
            int startingObjects = 0;
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskID == currentTutorial.tasks[currentTaskIndex].id)
                {
                    startingObjects += targetArea.startingObjectsInside;
                    targetNumber += targetArea.objectsInside;
                }
            }
            targetNumber = startingObjects - targetNumber;
        }

        if (targetNumber == currentTutorial.tasks[currentTaskIndex].targetNumber)
        {
            //task done
            Debug.Log($"Task {currentTaskIndex + 1} completed!");
        }
    }
}
