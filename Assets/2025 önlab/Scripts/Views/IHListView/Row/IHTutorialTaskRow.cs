using System.Collections.Generic;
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
    IHTask task;
    void Awake()
    {
        moveUpOrderButton.onClick.AddListener(OnMoveUpOrderButtonPressed);
        moveDownOrderButton.onClick.AddListener(OnMoveDownOrderButtonPressed);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTask task)
        {
            BuildRow(task);
        }
        else
        {
            Debug.LogError("IHTutorialTaskRow csak IHTask elemekkel használható!");
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        TutorialEditorManager.Instance.AddTutorialTasksChangedAction(() =>
        {
            infoHub?.ReBuildView();
        });
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        TutorialEditorManager.Instance.ResetTutorialTasksChangedAction();
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        return Task.FromResult(TutorialEditorManager.Instance.GetAllTutorialTasks().ConvertAll(task => task as IHViewElement));
    }

    private void BuildRow(IHTask task)
    {
        this.task = task;
        title.text = task.title;
        openDetailButton.SetparamElements(new List<IHViewElement>(){ task });

        DisableButton(moveUpOrderButton, TutorialEditorManager.Instance.GetTaskIndex(task.id) != 0);
        DisableButton(moveDownOrderButton, TutorialEditorManager.Instance.GetTaskIndex(task.id) != TutorialEditorManager.Instance.GetAllTutorialTasks().Count - 1);
    }

    private void DisableButton(Button button, bool enabled)
    {
        button.interactable = enabled;
        var colors = button.colors;
        //colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    void OnMoveUpOrderButtonPressed()
    {
        TutorialEditorManager.Instance.MoveTaskUp(task.id);
    }

    void OnMoveDownOrderButtonPressed()
    {
        TutorialEditorManager.Instance.MoveTaskDown(task.id);
    }
}
