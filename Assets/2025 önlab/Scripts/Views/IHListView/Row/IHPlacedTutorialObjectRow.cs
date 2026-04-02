using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPlacedTutorialObjectRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] SwitchViewButton openDetailButton;
    private IHTutorialObject tutorialObject;

    void Awake()
    {
        openDetailButton.AddListener(() => tutorialObject.tutorialObject.Select());
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorialObject tutorialObject)
        {
            BuildRow(tutorialObject);
        }
        else
        {
            Debug.LogError("IHPlacedTutorialObjectRow csak IHTutorialObject elemekkel használható!");
        }
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        return Task.FromResult(ObjectManager.Instance.GetAllPlacedObjects().ConvertAll(obj => obj as IHViewElement));
    }

    private void BuildRow(IHTutorialObject tutorialObject)
    {
        this.tutorialObject = tutorialObject;
        title.text = tutorialObject.tutorialObject.name;
        openDetailButton.SetparamElements(new List<IHViewElement>(){ tutorialObject });
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        ObjectManager.Instance.AddInteractiveObjectChangedAction(() =>
        {
            infoHub?.ReBuildView();
        });
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        ObjectManager.Instance.ResetInteractiveObjectChangedAction();
    }

    private void SelectObject(IHTutorialObject tutorialObject)
    {
    }
}
