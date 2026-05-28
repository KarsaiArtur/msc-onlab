using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.UI;

public class IHTutorialUploadedRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button downloadButton;
    [SerializeField] SwitchViewButton openDetailButton;
    [SerializeField] Image localOnlyTutorialIcon;
    string id;
    public TutorialPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    void Awake()
    {
        downloadButton.onClick.AddListener(async () => await DownloadTutorial());
    }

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

    public override async Task<List<IHViewElement>> GetElements()
    {
        var tutorials = await Presenter.GetUploadedTutorials();
        return tutorials.Select((obj, index) => IHTutorial.FromData(obj) as IHViewElement).ToList();
    }

    private void BuildRow(IHTutorial tutorial)
    {
        title.text = tutorial.title;
        id = tutorial.id;
        downloadButton.gameObject.SetActive(true);
        openDetailButton.gameObject.SetActive(true);
        localOnlyTutorialIcon.gameObject.SetActive(false);

        openDetailButton.SetparamElements(new List<IHViewElement>(){ tutorial });
    }

    private async Task DownloadTutorial()
    {
        var tutorial = await HttpService.DownloadTutorialZip(id);
        HttpService.SaveZipLocally(tutorial, id);
    }
}
