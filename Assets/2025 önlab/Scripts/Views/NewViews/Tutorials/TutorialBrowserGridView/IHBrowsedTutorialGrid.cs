using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHBrowsedTutorialGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] Image image;
    [SerializeField] SwitchViewButton openTutorialDetailsButton;
    [SerializeField] Image localOnlyTutorialIcon;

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

    public async override Task<List<IHViewElement>> GetElements()
    {
        var tutorials = tutorialPresenter.GetLocalTutorials();
        return tutorials.Select((obj, index) => IHTutorial.FromData(obj) as IHViewElement).ToList();
    }

    private void BuildRow(IHTutorial tutorial)
    {
        title.text = tutorial.title;
        description.text = tutorial.description;
        localOnlyTutorialIcon?.gameObject.SetActive(false);//TODOARTUR: le van e töltve

        openTutorialDetailsButton.SetparamElements(new List<IHViewElement>(){ tutorial });
        openTutorialDetailsButton.AddListener(() =>
        {
            tutorialPresenter.SetSelectedTutorial(TutorialDto.FromView(tutorial));
        });
    }
}
