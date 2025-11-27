using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialTaskRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button placeButton;

    void Awake()
    {
        var infoHub = transform.GetComponentInParent<InfoHub>();
        TutorialEditorManager.Instance.AddTutorialTasksChangedAction(() =>
        {
          infoHub.ReBuildView();
        });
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

    public override List<IHViewElement> GetElements()
    {
        return TutorialEditorManager.Instance.GetAllTutorialTasks().ConvertAll(task => task as IHViewElement);
    }

    private void BuildRow(IHTask task)
    {
        title.text = task.title;
    }

    private void SelectObject(IHTask task)
    {
    }
}
