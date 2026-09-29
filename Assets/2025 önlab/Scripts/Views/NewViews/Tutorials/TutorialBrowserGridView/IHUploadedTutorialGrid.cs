using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHUploadedTutorialGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] Image image;
    [SerializeField] Button downloadTutorialButton;

    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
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
        var tutorials = await tutorialPresenter.GetUploadedTutorials();
        return tutorials.Select((obj, index) => IHTutorial.FromData(obj) as IHViewElement).ToList();
    }

    private void BuildRow(IHTutorial tutorial)
    {
        title.text = tutorial.title;
        description.text = tutorial.description;

        downloadTutorialButton.onClick.AddListener(async () => await DownloadTutorial(tutorial.id));
    }

    private async Task DownloadTutorial(string id)
    {
        await tutorialPresenter.DownloadTutorial(id);
    }
}
