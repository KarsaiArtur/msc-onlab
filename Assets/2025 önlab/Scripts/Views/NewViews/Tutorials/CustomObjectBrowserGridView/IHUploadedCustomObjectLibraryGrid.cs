using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHUploadedCustomObjectLibraryGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image image;
    [SerializeField] SwitchViewButton openCustomObjectDetailsButton;
    [SerializeField] Image customObjectAddedIcon;
    [SerializeField] Image myCustomObjectIcon;

    IHCustomObject customObject;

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
            Debug.LogError("IHUploadedCustomObjectLibraryGrid csak IHCustomObject elemekkel használható!");
        }
    }

    void Awake()
    {
        openCustomObjectDetailsButton.AddListener(() =>
        {
            _ = customObjectPresenter.LoadSelectedCustomObjectPreviewPhoto(IHCustomObject.ToListDto(customObject));
        });
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var uploadedCustomObjects = await customObjectPresenter.ListCustomObjects();

        return uploadedCustomObjects
            .Select(customObject => IHCustomObject.FromListDto(customObject) as IHViewElement)
            .ToList();
    }

    private void BuildRow(IHCustomObject customObject)
    {
        this.customObject = customObject;

        title.text = customObject.name;

        customObjectAddedIcon?.gameObject.SetActive(customObject.isAdded);
        myCustomObjectIcon?.gameObject.SetActive(customObject.isOwned);

        openCustomObjectDetailsButton.SetparamElements(new List<IHViewElement>() { customObject });
    }

    public override void RowsLoaded(List<IHViewElement> elements)
    {
        var customObjectDtos = elements
            .OfType<IHCustomObject>()
            .Select(customObject => IHCustomObject.ToListDto(customObject))
            .ToList();

        _ = customObjectPresenter.LoadCustomObjectPreviewPhotos(customObjectDtos);
    }

    public override void InitListeners()
    {
        customObjectPresenter.AddListenerOnCustomObjectPreviewLoaded(OnCustomObjectPreviewPhotoLoaded);
    }

    public override void DisposeListeners()
    {
        customObjectPresenter.RemoveListenerOnCustomObjectPreviewLoaded(OnCustomObjectPreviewPhotoLoaded);
    }

    public void OnCustomObjectPreviewPhotoLoaded(CustomObjectPreviewPhotoLoadedEventArgs args)
    {
        if (this == null || customObject == null)
            return;

        if (args.customObjectId != customObject._id)
            return;

        if (image == null || args.preview == null)
            return;

        image.sprite = args.preview;
    }
}