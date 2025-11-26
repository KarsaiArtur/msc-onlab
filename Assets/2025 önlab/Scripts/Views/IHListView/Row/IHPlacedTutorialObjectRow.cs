using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPlacedTutorialObjectRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button placeButton;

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

    public override List<IHViewElement> GetElements()
    {
        return ObjectManager.Instance.GetAllPlacedObjects().ConvertAll(obj => obj as IHViewElement);
    }

    private void BuildRow(IHTutorialObject tutorialObject)
    {
        title.text = tutorialObject.tutorialObject.name;
        //placeButton.onClick.AddListener(() => SelectObject(tutorialObject));
    }

    private void SelectObject(IHTutorialObject tutorialObject)
    {
    }
}
