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

    public CustomObjectPresenter customObjectPresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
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
        List<CustomObjectListItemDto> tutorials = await customObjectPresenter.ListCustomObjects();
        return tutorials.Select((step) => IHCustomObject.FromListDto(step) as IHViewElement).ToList();
    }

    private void BuildRow(IHCustomObject customObject)
    {
        title.text = customObject.name;
        openDetailButton.SetparamElements(new List<IHViewElement>(){ customObject });
    }
}
