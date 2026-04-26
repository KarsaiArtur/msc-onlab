using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPlacedTutorialObjectRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] SwitchViewButton openDetailButton;
    [SerializeField] GameObject selectedFrame;
    private string tutorialObjectID;
    private IHListView listView;
    public TutorialObjectPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialObjectPresenter;
        }
    }

    void Awake()
    {
        openDetailButton.AddListener(() => Presenter.SelectTutorialObject(tutorialObjectID));
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHTutorialObjectList tutorialObject)
        {
            BuildRow(tutorialObject);
        }
        else
        {
            Debug.LogError("IHPlacedTutorialObjectRow csak IHTutorialObjectList elemekkel használható!");
        }
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        return Presenter.GetAllTutorialObjects().ConvertAll(obj => IHTutorialObjectList.fromData(obj) as IHViewElement);
    }

    private void BuildRow(IHTutorialObjectList tutorialObject)
    {
        tutorialObjectID = tutorialObject.TutorailObjectID;
        title.text = tutorialObject.Name;
        openDetailButton.SetparamElements(new List<IHViewElement>(){ tutorialObject });

        var selectedObject = Presenter.GetSelectedTutorialObject();
        string selectedId = selectedObject.objectId;
        
        Canvas.ForceUpdateCanvases();
        var lines = selectedFrame.GetComponentsInChildren<RectTransform>();
        var rectTransform = GetComponent<RectTransform>();

        foreach (var line in lines)
        {
            var name = line.gameObject.name;
            if (name == "Top" || name == "Bottom")
            {
                line.sizeDelta = new Vector2(rectTransform.rect.width + 8, line.sizeDelta.y);
            }
            if (name == "Left" || name == "Right")
            {
                float offset = name == "Left" ? -1 : 1;
                line.localPosition = new Vector3((rectTransform.rect.width / 2 + 1.5f) * offset, line.localPosition.y, 0);
            }
        }
        SetSelectedFrame(selectedId);
    }

    private async void RebuildView(EventArgs args)
    {
        var infoHub = GetComponentInParent<InfoHub>();
        await infoHub?.ReBuildView();
    }

    private void ScrollToElement(int selectedIndex)
    {
        if (selectedIndex != -1)
        {
            listView?.ScrollToElement(selectedIndex);
        }
    }

    private void OnSelectedChangedListenerRow(SelectedChangedEventArgs args)
    {
        int selectedIndex = args.index;
        ScrollToElement(selectedIndex);
    }

    private void OnSelectedChanged(SelectedChangedEventArgs args)
    {
        string selectedObjectId = args.objectId;
        SetSelectedFrame(selectedObjectId);
    }

    private void OnTutorialObjectNameChanged(TutorialObjectNameChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectID)
        {
            title.text = args.newName;
        }
    }

    private void SetSelectedFrame(string selectedObjectId)
    {
        if (selectedObjectId == tutorialObjectID)
        {
            selectedFrame.SetActive(true);
        }
        else
        {
            selectedFrame.SetActive(false);
        }
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);
        this.listView = listView;

        Presenter.AddListenerAdded(RebuildView);
        Presenter.AddListenerOnDeleted(RebuildView);
        Presenter.AddListenerOnSelectedChanged(OnSelectedChangedListenerRow);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();
        Presenter.RemoveListenerOnAdded(RebuildView);
        Presenter.RemoveListenerOnDeleted(RebuildView);
        Presenter.RemoveListenerOnSelectedChanged(OnSelectedChangedListenerRow);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        ObjectManager.Instance.ResetInteractiveObjectChangedAction();
    }

    public override void InitListeners()
    {
        base.InitListeners();
        Presenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.AddListenerOnTutorialObjectNameChanged(OnTutorialObjectNameChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        Presenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.RemoveListenerOnTutorialObjectNameChanged(OnTutorialObjectNameChanged);
    }

    public override void BuildFinished(IHListView listView)
    {
        base.BuildFinished(listView);
        var selectedObject = Presenter.GetSelectedTutorialObject();
        int selectedIndex = selectedObject.index;
        if (selectedIndex != -1)
        {
            listView.ScrollToElement(selectedIndex);
        }
    }
}
