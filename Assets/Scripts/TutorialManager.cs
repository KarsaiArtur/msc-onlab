using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Management;

public class TutorialManager : MonoBehaviour
{
    static public TutorialManager instance;
    public Dictionary<string, Dictionary<string, TutorialLevelStatus>> tutorialProgression;
    public (string, string) currentTutorial;
    public Dictionary<string, object> currentTutorialItemProperties;
    public InfoHub grabbedInfoHub;
    public TutorialController currentTutorialController;
    public Action onTaskDone;

    void Start()
    {
        instance ??= this;

        tutorialProgression ??= new Dictionary<string, Dictionary<string, TutorialLevelStatus>>();
    }

    public void LoadScene(string scene, Tutorial tutorial)
    {
        currentTutorial = (tutorial.item.GetName(), scene);
        currentTutorialItemProperties = tutorial.item.GetItemProperties();
        SceneManager.LoadSceneAsync(scene);
    }

    public void CompleteCurrentTutorial()
    {
        tutorialProgression[currentTutorial.Item1][currentTutorial.Item2] = TutorialLevelStatus.Completed;
        if (grabbedInfoHub != null)
            grabbedInfoHub.OnGrab();

        onTaskDone.Invoke();
    }
}
