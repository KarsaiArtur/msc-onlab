using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Management;

public class TutorialManager_old : MonoBehaviour
{
    static public TutorialManager_old instance;
    public Dictionary<string, Dictionary<string, TutorialLevelStatus>> tutorialProgression;
    public (string, string) currentTutorial;
    public Dictionary<string, object> currentTutorialItemProperties;
    public InfoHub_old grabbedInfoHub;
    public TutorialController currentTutorialController;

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
        {
            grabbedInfoHub.OnTutorialComplete();
        }
    }
}
