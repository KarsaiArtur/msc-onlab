using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialEditorManager : MonoBehaviour
{
    static private TutorialEditorManager instance;
    static public TutorialEditorManager Instance
    {
        get
        {
            return instance;
        }
    }
    public IHTutorial currentTutorial;
    public IHTutorial CurrentTutorial { get { return currentTutorial; } }

    public void LoadTutorial(IHTutorial tutorial)
    {
        currentTutorial = tutorial;
        ///spawn objects
    }

    public IHTutorial SaveTutorial()
    {
        currentTutorial.id ??= Guid.NewGuid().ToString();
        var tutorialObjects = ObjectManager.Instance.GetAllPlacedObjects();
        currentTutorial.tutorialObjects = tutorialObjects.ConvertAll((t) => new TutorialObjectData
        (
            t.name,
            "description",
            t.transform.position,
            t.transform.rotation.eulerAngles,
            t.transform.localScale
        ));
        return CurrentTutorial;
    }
    
    private void Start()
    {
        instance = this;
    }
}
