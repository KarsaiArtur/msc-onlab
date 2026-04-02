using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.UI;

public class IHTutorialRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button downloadButton;
    [SerializeField] SwitchViewButton openDetailButton;
    [SerializeField] Image localOnlyTutorialIcon;
    string id;

    void Awake()
    {
        downloadButton.onClick.AddListener(DownloadTutorial);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorialList tutorial)
        {
            BuildRow(tutorial);
        }
        else
        {
            Debug.LogError("IHTutorialRow csak IHTutorial elemekkel használható!");
        }
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        var tutorials = HttpService.Instance.LoadTutorials();
        return Task.FromResult(tutorials.Select((step) => step as IHViewElement).ToList());
    }

    private void BuildRow(IHTutorialList tutorial)
    {
        title.text = tutorial.title;
        id = tutorial.id;
        downloadButton.gameObject.SetActive(!tutorial.isDownloaded);
        openDetailButton.gameObject.SetActive(tutorial.isDownloaded);
        localOnlyTutorialIcon.gameObject.SetActive(tutorial.isLocalOnly);

        openDetailButton.SetparamElements(new List<IHViewElement>(){ tutorial });
    }

    private void DownloadTutorial()
    {
        var tutorial = HttpService.Instance.LoadTutorialFromJsonById(id);
        HttpService.Instance.SaveTutorialLocal(tutorial);

        var downloadedTutorial = new IHTutorialList();
        downloadedTutorial.id = tutorial.id;
        downloadedTutorial.title = tutorial.title;
        downloadedTutorial.isLocalOnly = false;
        downloadedTutorial.isDownloaded = true;
        downloadedTutorial.downloadedTutorial = tutorial;

        BuildRow(downloadedTutorial);
    }
}
