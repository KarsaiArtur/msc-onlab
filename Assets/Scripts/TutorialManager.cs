using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{

    static public TutorialManager instance;
    public Dictionary<string, Dictionary<string, TutorialLevelStatus>> tutorialProgression;
    void Start()
    {
        instance = this;

        tutorialProgression = new Dictionary<string, Dictionary<string, TutorialLevelStatus>>();
        DontDestroyOnLoad(gameObject);
    }
}
