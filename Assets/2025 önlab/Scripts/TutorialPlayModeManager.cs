using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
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
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }

    public TargetAreaPresenter TargetAreaPresenter
    {
        get
        {
            return AppInit.Instance.TargetAreaPresenter;
        }
    }
    
    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        TargetAreaPresenter.AddListenerOnActiveTargetAreasChanged(OnStartingObjectsInsideChanged);
        TargetAreaPresenter.AddListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
        TutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }
    
    public void OnStartingObjectsInsideChanged(ActiveTargetAreasChangedEventArgs args)
    {
        TutorialTaskPresenter.SetStartingObjectsInside(args.startingObjectsInside);
    }

    public void OnObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        TutorialTaskPresenter.CheckTaskCompletion(args.objectsInside);
    }

    public void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (args.taskId != null)
        {
            TargetAreaPresenter.SetActiveTargetAreas(args.taskId, args.detectMode);
        }
    }

    public void TaskDone()
    {
        TutorialTaskPresenter.SetActiveTask();
    }

    //********************************************************************************

    public IHTutorial currentTutorial;
    public bool isInPlayMode = false;
    //public List<IHTask> incompletedTasks;
    //public ObservableValue<bool> isCurrentTaskCompleted = new ObservableValue<bool>(false);
    //public ObservableValue<bool> isTutorialCompleted = new ObservableValue<bool>(false);

    public void LoadTutorial(IHTutorial tutorial)
    {
        currentTutorial = tutorial;
        //incompletedTasks = new List<IHTask>(currentTutorial.tasks);
        isInPlayMode = true;
        SceneManager.LoadScene("TutorialPlayMode");
        SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, currentTutorial.spawnPosition);

        foreach (var task in currentTutorial.tasks)
        {
            TutorialTaskPresenter.AddTutorialTask(task.ToData());
        }
        
        TutorialTaskPresenter.SetActiveTask();
    }

    public void ExitTutorial()
    {
        isInPlayMode = false;
        currentTutorial = null;
        SceneManager.LoadScene("TutorialMakerHub");
        SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, new Vector3Data(Vector3.zero));

        TutorialTaskPresenter.ClearTutorialTasks();
    }

    /*public void TaskDone()
    {
        if (currentTutorial != null && 0 < incompletedTasks.Count)
        {
            incompletedTasks.RemoveAt(0);
            isCurrentTaskCompleted.Value = false;
            if (0 == incompletedTasks.Count)
            {
                isTutorialCompleted.Value = true;
            }
            else
            {
                //SubscribeToTargetAreaEvents();
                //ProgressChanged(this, EventArgs.Empty);
            }
        }
    }*/

    /*public void InitTargetAreas()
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
    }*/
    
    /*public bool IsCompleted(IHTask task)
    {
        return !incompletedTasks.Any((t) => t.id == task.id);
    }*/

    /*public int CurrentTaskIndex()
    {
        return currentTutorial.tasks.IndexOf(CurrentTask);
    }*/

    /*public void SubscribeToTargetAreaEvents()
    {
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            targetArea.ResetTargetNumber();

            if (targetArea.taskId == CurrentTask.id)
                targetArea.TargetNumberChanged += ProgressChanged;
        }
    }*/

    /*public IHTask CurrentTask
    {
        get
        {
            if (incompletedTasks.Count == 0)
                return null;
            return incompletedTasks.First();
        }
    }

    public IHTask GetTaskByID(string id)
    {
        return currentTutorial.tasks.Find(t => t.id == id);
    }*/

    /*void ProgressChanged(object sender, EventArgs e)
    {
        if (CurrentTask == null)
            return;
            
        int targetNumber = 0;
        if (CurrentTask.objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS)
        {
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskId == CurrentTask.id)
                    targetNumber += targetArea.objectsInside;
            }
        }
        else if (CurrentTask.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS)
        {
            int startingObjects = 0;
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskId == CurrentTask.id)
                {
                    startingObjects += targetArea.startingObjectsInside;
                    targetNumber += targetArea.objectsInside;
                }
            }
            if (CurrentTask.detectMode == DetectMode.DETECT_OBJECTS)
                targetNumber = startingObjects - targetNumber;
        }

        if (targetNumber == CurrentTask.targetNumber)
        {
            isCurrentTaskCompleted.Value = true;
        }
        else if (isCurrentTaskCompleted.Value)
        {
            isCurrentTaskCompleted.Value = false;
        }
    }*/

    /*public void AddCurrentTaskCompletedChangedAction(UnityAction<bool> action)
    {
        isCurrentTaskCompleted.RemoveAllListeners();
        isCurrentTaskCompleted.Changed += action;
    }

    public void AddTutorialCompletedChangedAction(UnityAction<bool> action)
    {
        isTutorialCompleted.RemoveAllListeners();
        isTutorialCompleted.Changed += action;
    }*/
}
