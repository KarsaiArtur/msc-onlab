using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button downloadButton;
    string id;

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorial tutorial)
        {
            BuildRow(tutorial);
        }
        else
        {
            Debug.LogError("IHTutorialRow csak IHTutorial elemekkel használható!");
        }
    }

    public override List<IHViewElement> GetElements()
    {
        var tutorials = HttpService.Instance.LoadTutorialTitlesFromJson("tutorial0");
        return tutorials.Select((step) => step as IHViewElement).ToList();
    }

    private void BuildRow(IHTutorial tutorial)
    {
        title.text = tutorial.title;
        id = tutorial.id;
        downloadButton.onClick.AddListener(DownloadTutorial);
    }

    private void DownloadTutorial()
    {
        var tutorial = HttpService.Instance.LoadTutorialFromJsonById(id);
        Debug.Log(tutorial.tasks.Count);
        Debug.Log(tutorial.completed);
    }
}
