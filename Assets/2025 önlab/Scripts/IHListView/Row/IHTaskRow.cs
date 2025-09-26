using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTaskRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button openButton;

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTask task)
        {
            buildRow(task);
        }
        else
        {
            Debug.LogError("IHTaskRow csak IHTask elemekkel használható!");
        }
    }

    private void buildRow(IHTask task)
    {
        title.text = task.title;
        openButton.onClick.AddListener(OpenTask);
    }

    private void OpenTask()
    {
        Debug.Log("Open");
    }
}