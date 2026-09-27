using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHSpawnCustomObjectGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image image;
    [SerializeField] Button spawnObjectButton;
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
        List<IHCustomObject> tutorials = await customObjectPresenter.ListCustomObjects();
        return tutorials.Select((step) => step as IHViewElement).ToList();
    }

    private void BuildRow(IHCustomObject customObject)
    {
        image.sprite = customObject.imageSprite;
        title.text = customObject.name;

        //spawnObjectButton.onClick.AddListener(() => ObjectManager.Instance.CmdCreateCustomObject(customObject.name, customObject.scale, customObject.id));
        spawnObjectButton.onClick.AddListener(() => TestPlayer.LocalPlayer.CreateCustomObject(customObject.name, customObject.scale, customObject.id));
    }
}
