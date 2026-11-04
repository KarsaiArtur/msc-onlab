using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHInteractiveObjectDetailView : InfoHubView
{
    public TutorialObjectPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialObjectPresenter;
        }
    }
    public TutorialObjectNetworkSync TutorialObjectNetworkSync
    {
        get
        {
            return TutorialObjectNetworkSync.Instance;
        }
    }
    public TutorialPresenter TutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    [SerializeField] TMP_InputField taskNameField;
    [SerializeField] TMP_InputField taskTagField;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] TextMeshProUGUI holdableTitleOneText;
    [SerializeField] TextMeshProUGUI holdableModeOnOneText;
    [SerializeField] TextMeshProUGUI holdableModeOffOneText;
    [SerializeField] TextMeshProUGUI holdableModeOnTwoText;
    [SerializeField] TextMeshProUGUI holdableModeOffTwoText;
    [SerializeField] TextMeshProUGUI isConvexModeOnText;
    [SerializeField] TextMeshProUGUI isConvexModeOffText;
    [SerializeField] TextMeshProUGUI gravityModeOnText;
    [SerializeField] TextMeshProUGUI gravityModeOffText;
    [SerializeField] GameObject holdableTwoPanel;
    [SerializeField] GameObject holdableModeOneSwitch;
    [SerializeField] GameObject holdableModeTwoSwitch;
    [SerializeField] GameObject isConvexModeSwitch;
    [SerializeField] GameObject gravityModeSwitch;
    [SerializeField] Button holdableModeOneSwitchButton;
    [SerializeField] Button holdableModeTwoSwitchButton;
    [SerializeField] Button isConvexModeSwitchButton;
    [SerializeField] Button gravityModeSwitchButton;
    [SerializeField] RectTransform isConvexPanel;

    private string tutorialObjectId;

    void Awake()
    {
        removeButton.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdDeleteTutorialObject(tutorialObjectId);
        });
        taskNameField.onValueChanged.AddListener((value) =>
        {
            TutorialObjectNetworkSync.CmdSetTutorialObjectName(tutorialObjectId, value);
        });
        taskTagField.onValueChanged.AddListener((value) =>
        {
            TutorialObjectNetworkSync.CmdSetTutorialObjectTag(tutorialObjectId, value);
        });
        holdableModeOneSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleHoldableByPlayer(tutorialObjectId, CoopTaskPlayerType.PLAYER_ONE);
        });
        holdableModeTwoSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleHoldableByPlayer(tutorialObjectId, CoopTaskPlayerType.PLAYER_TWO);
        });
        isConvexModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleIsConvex(tutorialObjectId);
        });
        gravityModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleGravity(tutorialObjectId);
        });
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        TutorialObjectDto selectedTutorialObject = null;
        if (elements.All(e => e is IHTutorialObjectList))
        {
            if (elements.Count != 0)
            {
                tutorialObjectId = (elements[0] as IHTutorialObjectList).TutorailObjectID;
                selectedTutorialObject = Presenter.GetTutorialObjectById(tutorialObjectId);
            }
        }
        else
        {
            Debug.LogError($"IHTaskDetailView csak IHTutorialObjectList elemekkel használható! ${elements[0].GetType()}");
            return;
        }

        taskNameField.text = selectedTutorialObject.name;
        taskTagField.text = selectedTutorialObject.tagName;
        ChangeGravitySwitch(selectedTutorialObject.useGravity, false);
        ChangeIsConvexSwitch(selectedTutorialObject.isConvex, false);

        SetHoldableByPlayerButtons(selectedTutorialObject.holdableByPlayer, TutorialPresenter.GetTutorial().isCoop);

        if (!selectedTutorialObject.isCustomObjectPrefab)
        {
            isConvexPanel.gameObject.SetActive(false);
        }
    }

    private void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
        {
            ChangeHoldableOneSwitch(args.holdableByPlayer);
            ChangeHoldableTwoSwitch(args.holdableByPlayer);
        }
    }

    private void OnIsConvexChanged(IsConvexChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            ChangeIsConvexSwitch(args.isConvex);
    }

    public void OnGravityChanged(GravityChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            ChangeGravitySwitch(args.useGravity);
    }

    public void OnTutorialObjectRemoved(TutorialObjectDeletedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            removeButton.ChangeView();
    }

    public void OnTutorialObjectNameChanged(TutorialObjectNameChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            taskNameField.text = args.newName;
    }

    public void OnTutorialObjectTagChanged(TutorialObjectTagChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            taskTagField.text = args.newTag;
    }

    private void OnSelectedChanged(SelectedChangedEventArgs args)
    {
        if (args.isTargetArea)
            return;
        ReBuildView(new List<IHViewElement>(){ IHTutorialObjectList.fromId(args.objectId) });
    }

    void OnIsCoopChanged(bool isCoop)
    {
        SetHoldableByPlayerButtons(Presenter.GetTutorialObjectById(tutorialObjectId).holdableByPlayer, isCoop);
    }

    void SetHoldableByPlayerButtons(CoopTaskPlayerType holdableByPlayer, bool isCoop)
    {
        if (isCoop)
        {
            holdableTitleOneText.text = "Holdable by Player 1";
            holdableTwoPanel.SetActive(true);
            ChangeHoldableOneSwitch(holdableByPlayer, false);
            ChangeHoldableTwoSwitch(holdableByPlayer, false);
        }
        else
        {
            holdableTitleOneText.text = "Holdable by Players";
            holdableTwoPanel.SetActive(false);
            ChangeHoldableOneSwitch(holdableByPlayer, false);
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        Presenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.AddListenerOnHoldableChanged(OnHoldableChanged);
        Presenter.AddListenerOnIsConvexChanged(OnIsConvexChanged);
        Presenter.AddListenerOnGravityChanged(OnGravityChanged);
        Presenter.AddListenerOnDeleted(OnTutorialObjectRemoved);
        Presenter.AddListenerOnTutorialObjectNameChanged(OnTutorialObjectNameChanged);
        Presenter.AddListenerOnTutorialObjectTagChanged(OnTutorialObjectTagChanged);
        TutorialPresenter.AddListenerOnIsCoopChanged(OnIsCoopChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        Presenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        Presenter.RemoveListenerOnHoldableChanged(OnHoldableChanged);
        Presenter.RemoveListenerOnIsConvexChanged(OnIsConvexChanged);
        Presenter.RemoveListenerOnGravityChanged(OnGravityChanged);
        Presenter.RemoveListenerOnDeleted(OnTutorialObjectRemoved);
        Presenter.RemoveListenerOnTutorialObjectNameChanged(OnTutorialObjectNameChanged);
        Presenter.RemoveListenerOnTutorialObjectTagChanged(OnTutorialObjectTagChanged);
        TutorialPresenter.RemoveListenerOnIsCoopChanged(OnIsCoopChanged);
    }

    void ChangeHoldableOneSwitch(CoopTaskPlayerType holdableByPlayer, bool useAnimation = true)
    {
        var value = holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE || holdableByPlayer == CoopTaskPlayerType.BOTH;
        var pos = value ? 48 : -48;
        holdableModeOneSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        holdableModeOnOneText.color = value ? Color.green : Color.red;
        holdableModeOffOneText.color = !value ? Color.green : Color.red;
    }

    void ChangeHoldableTwoSwitch(CoopTaskPlayerType holdableByPlayer, bool useAnimation = true)
    {
        var value = holdableByPlayer == CoopTaskPlayerType.PLAYER_TWO || holdableByPlayer == CoopTaskPlayerType.BOTH;
        var pos = value ? 48 : -48;
        holdableModeTwoSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        holdableModeOnTwoText.color = value ? Color.green : Color.red;
        holdableModeOffTwoText.color = !value ? Color.green : Color.red;
    }

    void ChangeIsConvexSwitch(bool value, bool useAnimation = true)
    {
        var pos = value ? 48 : -48;
        isConvexModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        isConvexModeOnText.color = value ? Color.green : Color.red;
        isConvexModeOffText.color = !value ? Color.green : Color.red;
    }

    void ChangeGravitySwitch(bool value, bool useAnimation = true)
    {
        var pos = value ? 48 : -48;
        gravityModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        gravityModeOnText.color = value ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);;
        gravityModeOffText.color = !value ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);;
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
