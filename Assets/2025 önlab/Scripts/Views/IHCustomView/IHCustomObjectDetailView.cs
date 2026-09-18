using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectDetailView : InfoHubView
{
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] Image image;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] SwitchViewButton deleteButton;
    [SerializeField] Button goBackButton;
    [SerializeField] Button editScaleButton;
    [SerializeField] Button saveAndExitButton;
    [SerializeField] Button exitButton;
    [SerializeField] Button toggleProportionalScaleButton;
    private IHCustomObject selectedCustomObject;
    [SerializeField] GameObject proportionalScalePanel;
    [SerializeField] Transform proportionalScaleSwitch;
    [SerializeField] TextMeshProUGUI proportionalScaleOnText;
    [SerializeField] TextMeshProUGUI proportionalScaleOffText;
    public CustomObjectPresenter customObjectPresenter 
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
    }

    void Awake()
    {
        goBackButton.onClick.AddListener(Back);
        editScaleButton.onClick.AddListener(StartScaleEditor);
        removeButton.AddListener(Remove);
        deleteButton.AddListener(Delete);
        saveAndExitButton.onClick.AddListener(async() =>
        {
            await SaveAndExit();
        });
        exitButton.onClick.AddListener(Exit);
        toggleProportionalScaleButton.onClick.AddListener(ToggleProportionalScale);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (!IsInCustomObjectEditor()) {
            BuildMainMenuView(elements);
        } else if (IsInCustomObjectEditor())
        {
            BuildCustomObjectEditorView();
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        customObjectPresenter.AddListenerOnCustomObjectScaleEdited(OnCustomObjectScaleEdited);
    }

    public override void DisposeListeners()
    {
        customObjectPresenter.RemoveListenerOnCustomObjectScaleEdited(OnCustomObjectScaleEdited);
    }

    private void OnCustomObjectScaleEdited(EventArgs args)
    {
        Exit();
    }

    public void ToggleProportionalScale()
    {
        CustomObjectEditorManager.Instance.ToggleProportionalScale();
        var proportionalScale = CustomObjectEditorManager.Instance.ProportionalScale;
        SetProportionalScale(proportionalScale, true);
    }

    public void SetProportionalScale(bool proportionalScale, bool animate)
    {
        var pos = proportionalScale ? 48 : -48;
        proportionalScaleSwitch.DOLocalMoveX(pos, animate ? 0.2f : 0f);

        proportionalScaleOnText.color = proportionalScale ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);
        proportionalScaleOffText.color = !proportionalScale ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);
    }

    private void BuildCustomObjectEditorView()
    {
        selectedCustomObject = CustomObjectEditorManager.Instance.CurrentCustomObject;
        titleText.text = selectedCustomObject.name;
        image.sprite = selectedCustomObject.imageSprite;

        saveAndExitButton.gameObject.SetActive(true);
        goBackButton.gameObject.SetActive(false);
        removeButton.gameObject.SetActive(false);
        deleteButton.gameObject.SetActive(false);
        exitButton.gameObject.SetActive(true);
        editScaleButton.gameObject.SetActive(false);
        proportionalScalePanel.gameObject.SetActive(true);
        SetProportionalScale(CustomObjectEditorManager.Instance.ProportionalScale, false);
    }

    private void BuildMainMenuView(List<IHViewElement> elements)
    {
        if (elements.All(e => e is IHCustomObject))
        {
            if (elements.Count != 0)
            {
                selectedCustomObject = elements[0] as IHCustomObject;
            }
        }
        else
        {
            Debug.LogError($"IHCustomObjectDetailView csak IHCustomObject elemekkel használható! ${elements[0].GetType()}");
        }

        titleText.text = selectedCustomObject.name;
        image.sprite = selectedCustomObject.imageSprite;

        saveAndExitButton.gameObject.SetActive(false);
        goBackButton.gameObject.SetActive(true);
        removeButton.gameObject.SetActive(false);
        deleteButton.gameObject.SetActive(true);
        exitButton.gameObject.SetActive(false);
        editScaleButton.gameObject.SetActive(true);
        proportionalScalePanel.gameObject.SetActive(false);
    }

    private void Remove()
    {
        //HttpService.Instance.RemoveTutorialFromLocal(selectedTutorial);
    }

    private void Delete()
    {
        //HttpService.Instance.RemoveTutorialFromLocal(selectedTutorial);
    }

    private async Task EditScale()
    {
        if (IsInCustomObjectEditor())
        {
            await CustomObjectEditorManager.Instance.EditCustomObjectScale();
        }
    }

    private void Exit()
    {
        CustomObjectEditorManager.Instance.ExitCustomObjectEditor();
    }

    private void Back()
    {
        var infoHub = transform.GetComponentInParent<InfoHub>();
        infoHub.GoBackView();
    }

    private async Task SaveAndExit()
    {
        await EditScale();
    }

    private async void StartScaleEditor()
    {
        await CustomObjectEditorManager.Instance.LoadCustomObject(selectedCustomObject);
    }

    public bool IsInCustomObjectEditor()
    {
        return CustomObjectEditorManager.Instance.isInEditor;
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
