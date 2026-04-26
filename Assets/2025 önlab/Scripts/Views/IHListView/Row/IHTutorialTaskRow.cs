using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialTaskRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] SwitchViewButton openDetailButton;
    [SerializeField] Button moveUpOrderButton;
    [SerializeField] Button moveDownOrderButton;
    private IHTutorialTaskList tutorialTask;
    private IHListView listView;
    public TutorialTaskPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    void Awake()
    {
        moveUpOrderButton.onClick.AddListener(MoveUpTutorialTask);
        moveDownOrderButton.onClick.AddListener(MoveDownTutorialTask);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorialTaskList task)
        {
            BuildRow(task);
        }
        else
        {
            Debug.LogError("IHTutorialTaskRow csak IHTutorialTaskList elemekkel használható!");
        }
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        var tasks = Presenter.GetAllTutorialTasks();
        return tasks.Select((obj, index) => IHTutorialTaskList.fromData(obj, index == tasks.Count - 1, index == 0) as IHViewElement).ToList();
    }

    private void BuildRow(IHTutorialTaskList task)
    {
        tutorialTask = task;
        title.text = task.Title;
        openDetailButton.SetparamElements(new List<IHViewElement>(){ task });

        DisableButton(moveUpOrderButton, task.IsFirst);
        DisableButton(moveDownOrderButton, task.IsLast);
    }

    private void DisableButton(Button button, bool disabled)
    {
        button.interactable = !disabled;
        var colors = button.colors;
        //colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    private void OnTutorialTaskMoved(TutorialTaskMovedEventArgs args)
    {
        var task1 = args.task1;
        var task2 = args.task2;
        TutorialTaskDto newTask = null;
        var firstTaskID = args.firstTaskID;
        var lastTaskID = args.lastTaskID;

        if (task1.id == tutorialTask.TutorialTaskID)
        {
            newTask = task2;
        } 
        else if (task2.id == tutorialTask.TutorialTaskID)
        {
            newTask = task1;
        }

        if (newTask == null) return;

        var newTaskData = IHTutorialTaskList.fromData(newTask, lastTaskID == newTask.id, firstTaskID == newTask.id);
        BuildRow(newTaskData);
    }

    private void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        var removedTaskID = args.taskId;
        var firstTaskID = args.firstTaskID;
        var lastTaskID = args.lastTaskID;

        if (removedTaskID == tutorialTask.TutorialTaskID)
        {
            DestroyRow();
        }

        tutorialTask.IsFirst = firstTaskID == tutorialTask.TutorialTaskID;
        tutorialTask.IsLast = lastTaskID == tutorialTask.TutorialTaskID;
        BuildRow(tutorialTask);
    }

    private void OnTutorialTaskAddedNewRow(TutorialTaskAddedEventArgs args)
    {
        var newTaskData = IHTutorialTaskList.fromData(args.newTaskData, true, args.isFirst);
        listView.BuildRow(newTaskData);
    }

    private void OnTutorialTaskAdded(TutorialTaskAddedEventArgs args)
    {
        tutorialTask.IsLast = false;
        BuildRow(tutorialTask);;
    }

    private void OnTutorialTaskNameChanged(TutorialTaskNameChangedEventArgs args)
    {
        if (args.taskId == tutorialTask.TutorialTaskID)
        {
            title.text = args.newName;
        }
    }

    void MoveUpTutorialTask()
    {
        Presenter.MoveTutorialTask(tutorialTask.TutorialTaskID, true);
    }

    void MoveDownTutorialTask()
    {
        Presenter.MoveTutorialTask(tutorialTask.TutorialTaskID, false);
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);
        this.listView = listView;
        Presenter.AddListenerOnAdded(OnTutorialTaskAddedNewRow);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();
        Presenter.RemoveListenerOnAdded(OnTutorialTaskAddedNewRow);
    }

    public override void InitListeners()
    {
        base.InitListeners();
        Presenter.AddListenerOnMoved(OnTutorialTaskMoved);
        Presenter.AddListenerOnAdded(OnTutorialTaskAdded);
        Presenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        Presenter.AddListenerOnTutorialTaskNameChanged(OnTutorialTaskNameChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        Presenter.RemoveListenerOnMoved(OnTutorialTaskMoved);
        Presenter.RemoveListenerOnAdded(OnTutorialTaskAdded);
        Presenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
        Presenter.RemoveListenerOnTutorialTaskNameChanged(OnTutorialTaskNameChanged);
    }
}
