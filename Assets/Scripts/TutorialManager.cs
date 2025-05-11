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
    void Start()
    {
        instance ??= this;

        tutorialProgression ??= new Dictionary<string, Dictionary<string, TutorialLevelStatus>>();
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string scene){
        SceneManager.LoadSceneAsync(scene);
    }
}
