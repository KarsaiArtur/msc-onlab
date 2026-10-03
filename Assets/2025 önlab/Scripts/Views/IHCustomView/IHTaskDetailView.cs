using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTaskDetailView : InfoHubView
{
    public TutorialTaskPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public TutorialTaskNetworkSync TutorialTaskNetworkSync
    {
        get
        {
            return TutorialTaskNetworkSync.Instance;
        }
    }

    [SerializeField] TMP_InputField taskNameField;
    [SerializeField] TMP_InputField taskDescriptionField;
    [SerializeField] TMP_InputField taskTagField;
    [SerializeField] GameObject detectModeSwitch;
    [SerializeField] GameObject collisionDetectModeSwitch;
    [SerializeField] Button decrementTargetButton;
    [SerializeField] Button incrementTargetButton;
    [SerializeField] TextMeshProUGUI targetNumberText;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] GameObject objectDetectModePanel;
    [SerializeField] TextMeshProUGUI objectModeText;
    [SerializeField] TextMeshProUGUI playerModeText;
    [SerializeField] TextMeshProUGUI fullyInsideModeText;
    [SerializeField] TextMeshProUGUI collideModeText;
    [SerializeField] Button detectModeSwitchButton;
    [SerializeField] Button collisionDetectModeSwitchButton;
    private string selectedTaskId;

    void Awake()
    {
        decrementTargetButton.onClick.AddListener(() =>
        {
            TutorialTaskNetworkSync.CmdChangeTargetNumber(selectedTaskId, false);
            //Presenter.ChangeTargetNumber(selectedTaskId, false);
        });
        incrementTargetButton.onClick.AddListener(() =>
        {
            TutorialTaskNetworkSync.CmdChangeTargetNumber(selectedTaskId, true);
            //Presenter.ChangeTargetNumber(selectedTaskId, true);
        });
        removeButton.AddListener(() =>
        {
            TutorialTaskNetworkSync.CmdRemoveTutorialTask(selectedTaskId);
            //Presenter.RemoveTutorialTask(selectedTaskId);
        });
        detectModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialTaskNetworkSync.CmdToggleDetectMode(selectedTaskId);
            //Presenter.ToggleDetectMode(selectedTaskId);
        });
        collisionDetectModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialTaskNetworkSync.CmdToggleCollisionDetectMode(selectedTaskId);
            //Presenter.ToggleCollisionDetectMode(selectedTaskId);
        });
        taskNameField.onValueChanged.AddListener((value) =>
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskName(selectedTaskId, value);
            //Presenter.SetTutorialTaskName(selectedTaskId, value);
        });
        taskTagField.onValueChanged.AddListener((value) =>
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskTag(selectedTaskId, value);
            //Presenter.SetTutorialTaskTag(selectedTaskId, value);
        });
        taskDescriptionField.onValueChanged.AddListener((value) =>
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskDescription(selectedTaskId, value);
            //Presenter.SetTutorialTaskDescription(selectedTaskId, value);
        });
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        TutorialTaskDto selectedTutorialTask = null;
        if (elements.All(e => e is IHTutorialTaskList))
        {
            if (elements.Count != 0)
            {
                selectedTaskId = (elements[0] as IHTutorialTaskList).TutorialTaskID;
                selectedTutorialTask = Presenter.GetTutorialTaskById(selectedTaskId);
            }
        }
        else
        {
            Debug.LogError($"IHTaskDetailView csak IHTutorialTaskList elemekkel használható! ${elements[0].GetType()}");
            return;
        }

        taskNameField.text = selectedTutorialTask.title;
        taskDescriptionField.text = selectedTutorialTask.description;
        taskTagField.text = selectedTutorialTask.tagName;
        targetNumberText.text = selectedTutorialTask.targetNumber.ToString();

        ChangeDetectModeSwitch(selectedTutorialTask.detectMode, false);
        ChangeCollisionDetectModeSwitch(selectedTutorialTask.collisionDetectMode, false);
    }

    void ChangeDetectModeSwitch(DetectMode value, bool animate = true)
    {
        var isDetectObjects = value == DetectMode.DETECT_OBJECTS;
        var isDetectPlayers = value == DetectMode.DETECT_PLAYERS;

        var pos = isDetectPlayers ? 48 : -48;
        detectModeSwitch.transform.DOLocalMoveX(pos, animate ? 0.2f : 0f);

        objectDetectModePanel.SetActive(isDetectObjects);

        objectModeText.color = isDetectObjects ? Color.green : Color.red;
        playerModeText.color = isDetectPlayers ? Color.green : Color.red;
    }

    void ChangeCollisionDetectModeSwitch(CollisionDetectMode value, bool useAnimation = true)
    {
        var isFullyInsideMode = value == CollisionDetectMode.FULLY_INSIDE;
        var isCollideMode = value == CollisionDetectMode.COLLIDE;

        var pos = isFullyInsideMode ? 48 : -48;
        collisionDetectModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);
        
        collideModeText.color = isCollideMode ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);
        fullyInsideModeText.color = isFullyInsideMode ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);
    }

    public override void ReBuildView(List<IHViewElement> elements) {}

    public void OnDetectModeSwitched(DetectModeChangedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            ChangeDetectModeSwitch(args.detectMode, true);
        }
    }

    public void ToggleCollisionDetectMode(CollisionDetectModeChangedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            ChangeCollisionDetectModeSwitch(args.collisionDetectMode, true);
        }
    }

    public void OnTargetNumberChanged(TargetNumberChangedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            targetNumberText.text = args.targetNumber.ToString();
        }
    }

    public void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            removeButton.ChangeView();
        }
    }

    public void OnTutorialTaskNameChanged(TutorialTaskNameChangedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            taskNameField.text = args.newName;
        }
    }

    public void OnTutorialTaskTagChanged(TutorialTaskTagChangedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            taskTagField.text = args.newTag;
        }
    }

    public void OnTutorialTaskDescriptionChanged(TutorialTaskDescriptionChangedEventArgs args)
    {
        if (args.taskId == selectedTaskId)
        {
            taskDescriptionField.text = args.newDescription;
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        Presenter.AddListenerOnDetectModeChanged(OnDetectModeSwitched);
        Presenter.AddListenerOnCollisionDetectModeChanged(ToggleCollisionDetectMode);
        Presenter.AddListenerOnTargetNumberChanged(OnTargetNumberChanged);
        Presenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        Presenter.AddListenerOnTutorialTaskNameChanged(OnTutorialTaskNameChanged);
        Presenter.AddListenerOnTutorialTaskTagChanged(OnTutorialTaskTagChanged);
        Presenter.AddListenerOnTutorialTaskDescriptionChanged(OnTutorialTaskDescriptionChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        Presenter.RemoveListenerOnDetectModeChanged(OnDetectModeSwitched);
        Presenter.RemoveListenerOnCollisionDetectModeChanged(ToggleCollisionDetectMode);
        Presenter.RemoveListenerOnTargetNumberChanged(OnTargetNumberChanged);
        Presenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
        Presenter.RemoveListenerOnTutorialTaskNameChanged(OnTutorialTaskNameChanged);
        Presenter.RemoveListenerOnTutorialTaskTagChanged(OnTutorialTaskTagChanged);
        Presenter.RemoveListenerOnTutorialTaskDescriptionChanged(OnTutorialTaskDescriptionChanged);
    }
}
