using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialObjectPrefabRowOld : IHListViewRow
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
            Debug.LogError("IHTestRow csak IHTutorialObject elemekkel használható!");
        }
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        //return ObjectManager.Instance.GetAllTutorialObjects().ConvertAll(obj => obj as IHViewElement);
        return new List<IHViewElement>();
    }

    private void BuildRow(IHTutorialObject tutorialObject)
    {
        title.text = tutorialObject.tutorialObject.name;
        placeButton.onClick.AddListener(() => PlaceObject(tutorialObject));
    }

    private void PlaceObject(IHTutorialObject tutorialObject)
    {
        TestPlayer.LocalPlayer.CreateObject(tutorialObject.tutorialObject.name);
    }

    /*private void PlaceObject(IHTutorialObject tutorialObject)
    {
        ObjectManager.Instance.CreateNewObject(tutorialObject.tutorialObject);
    }*/
}
