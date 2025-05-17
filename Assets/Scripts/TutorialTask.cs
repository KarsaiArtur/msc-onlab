using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TutorialTask : MonoBehaviour
{
    public int goal;
    public int progression;
    public bool completed = false;
    public TutorialController tutorialController;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void TaskCompleted()
    {
        completed = true;
        if (tutorialController != null)
        {
            Debug.Log("DONE");
            tutorialController.TaskDone();
        }
    }
}
