using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHUploadedTutorialLibraryGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] Image image;
    [SerializeField] SwitchViewButton openTutorialDetailsButton;
    [SerializeField] Image notUploadedIcon;
    [SerializeField] Image notInstalledIcon;
    [SerializeField] Image tutorialAddedIcon;
    [SerializeField] Image myTutorialIcon;
    [SerializeField] Image coopIcon;
    IHTutorial tutorial;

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

    void Awake()
    {
        openTutorialDetailsButton.AddListener(() =>
        {
            tutorialPresenter.LoadTutorialPreviewPhoto(TutorialDto.FromView(tutorial));
        });
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var uploadedTutorials = await tutorialPresenter.GetUploadedTutorials();
        return uploadedTutorials.Select(tutorial => IHTutorial.FromDto(tutorial) as IHViewElement).ToList();
    }

    private void BuildRow(IHTutorial tutorial)
    {
        this.tutorial = tutorial;
        title.text = tutorial.title;
        description.text = tutorial.description;
        notUploadedIcon?.gameObject.SetActive(!tutorial.isUploaded);
        notInstalledIcon?.gameObject.SetActive(tutorial.isUploaded && !tutorial.isInstalled);
        tutorialAddedIcon?.gameObject.SetActive(tutorial.isAdded);
        myTutorialIcon?.gameObject.SetActive(tutorial.isOwned);
        coopIcon?.gameObject.SetActive(tutorial.isCoop);

        openTutorialDetailsButton.SetparamElements(new List<IHViewElement>(){ tutorial });
    }

    public override void RowsLoaded(List<IHViewElement> elements)
    {
        var tutorialDtos = elements.OfType<IHTutorial>().Select((t) => TutorialDto.FromView(t)).ToList();

        tutorialPresenter.LoadTutorialPreviewPhotos(tutorialDtos);
    }

    public override void InitListeners() {
        tutorialPresenter.AddListenerOnTutorialPreviewPhotoLoaded(OnTutorialPreviewPhotoLoaded);
    }

    public override void DisposeListeners() {
        tutorialPresenter.RemoveListenerOnTutorialPreviewPhotoLoaded(OnTutorialPreviewPhotoLoaded);
    }

    public void OnTutorialPreviewPhotoLoaded(TutorialPreviewPhotoLoadedEventArgs args)
    {
        if (this == null)
        {
            return;
        }

        if (args.tutorialId != tutorial.id)
            return;

        if (image == null || args.preview == null)
            return;

        image.sprite = args.preview;
    }
}
