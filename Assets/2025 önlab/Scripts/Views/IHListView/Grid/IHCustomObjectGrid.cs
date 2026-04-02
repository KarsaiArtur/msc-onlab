using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image image;
    [SerializeField] SwitchViewButton openDetailButton;

    void Awake()
    {
        //openDetailButton.AddListener(() => tutorialObject.tutorialObject.Select());
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHCustomObject customObject)
        {
            BuildRow(customObject);
        }
        else
        {
            Debug.LogError("IHCustomObjectGrid csak IHCustomObject elemekkel használható!");
        }
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var tutorials = await HttpService.Instance.ListCustomObjects();
        return tutorials.Select((step) => step as IHViewElement).ToList();
    }

    private void BuildRow(IHCustomObject customObject)
    {
        image.sprite = customObject.imageSprite;
        title.text = customObject.name;
        openDetailButton.SetparamElements(new List<IHViewElement>(){ customObject });
        openDetailButton.AddListener(() => ObjectManager.Instance.CreateCustomObject(customObject));
    }
}
