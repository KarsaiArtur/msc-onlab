using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialObjectPrefabRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Button placeButton;
    int id;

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

    public override List<IHViewElement> GetElements()
    {
        return ObjectManager.Instance.GetAllTutorialObjects().ConvertAll(obj => obj as IHViewElement);
    }

    private void BuildRow(IHTutorialObject tutorialObject)
    {
        title.text = tutorialObject.tutorialObject.name;
        placeButton.onClick.AddListener(() => PlaceObject(tutorialObject));
    }

    private void PlaceObject(IHTutorialObject tutorialObject)
    {
        Vector3 camPos = Camera.main.transform.position;
        var camDir = Camera.main.transform.forward;
        var pos = camPos + camDir;
        var itemObject = Instantiate(tutorialObject.tutorialObject, new Vector3(pos.x, camPos.y - 0.5f, pos.z), Quaternion.identity);
        itemObject.id = Guid.NewGuid().ToString();
        var presenter = AppInit.Instance.GravityPresenter;
        itemObject.SetPresenter(presenter);
        itemObject.name = tutorialObject.tutorialObject.name;

        ObjectManager.Instance.AddObject(itemObject);
    }
}
