using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialObjectPrefabGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image image;
    [SerializeField] Button placeButton;
    IHTutorialObject tutorialObject;

    void Awake()
    {
        placeButton.onClick.AddListener(PlaceObject);
    }

    private void PlaceObject()
    {
        TestPlayer.LocalPlayer.CreateObject(tutorialObject.tutorialObject.name);
    }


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
        var prefabs = ObjectManager.Instance.GetAllTutorialObjects();
        return prefabs.ConvertAll(obj => new IHTutorialObject { tutorialObject = obj.tutorialObject, tutorialObjectSprite = obj.sprite } as IHViewElement);
    }

    private void BuildRow(IHTutorialObject tutorialObject)
    {
        this.tutorialObject = tutorialObject;
        title.text = tutorialObject.tutorialObject.name;
        image.sprite = tutorialObject.tutorialObjectSprite;
    }
}