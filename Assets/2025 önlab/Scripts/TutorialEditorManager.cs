using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    public bool isInTutorialEditor = false;

    public void LoadTutorial(IHTutorial tutorial)
    {
        currentTutorial = tutorial;
        isInTutorialEditor = true;
        SceneManager.LoadScene("TutorialEditor");
    }

    public void ExitTutorial()
    {
        isInTutorialEditor = false;
        currentTutorial = null;
        SceneManager.LoadScene("MainHub");
    }

    /*public IHTutorial SaveTutorial()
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
    }*/
    
    private void Start()
    {
        instance = this;
    }

    public void CreateTask(string id)
    {
        var newTask = new IHTask
        {
            id = id,
            title = "Task" + currentTutorial.tasks + 1,
            description = "Task Description",
            completed = false,
            imagePath = "",
        };
        currentTutorial.tasks.Add(newTask);
    }

    public IHTask GetTaskByID(string id)
    {
        return currentTutorial.tasks.Find(t => t.id == id);
    }
}
