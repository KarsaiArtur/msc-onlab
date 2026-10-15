using System;
using System.Collections;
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

    [SerializeField] TMP_InputField taskNameField;
    [SerializeField] TMP_InputField taskTagField;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] TextMeshProUGUI holdableModeOnText;
    [SerializeField] TextMeshProUGUI holdableModeOffText;
    [SerializeField] TextMeshProUGUI isConvexModeOnText;
    [SerializeField] TextMeshProUGUI isConvexModeOffText;
    [SerializeField] TextMeshProUGUI gravityModeOnText;
    [SerializeField] TextMeshProUGUI gravityModeOffText;
    [SerializeField] GameObject holdableModeSwitch;
    [SerializeField] GameObject isConvexModeSwitch;
    [SerializeField] GameObject gravityModeSwitch;
    [SerializeField] Button holdableModeSwitchButton;
    [SerializeField] Button isConvexModeSwitchButton;
    [SerializeField] Button gravityModeSwitchButton;
    [SerializeField] RectTransform isConvexPanel;
    private string tutorialObjectId;

    void Awake()
    {
        //removeButton.AddListener(Remove);
        removeButton.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdDeleteTutorialObject(tutorialObjectId);
        });
        taskNameField.onValueChanged.AddListener((value) =>
        {
            TutorialObjectNetworkSync.CmdSetTutorialObjectName(tutorialObjectId, value);
            //Presenter.SetTutorialObjectName(value);
        });
        taskTagField.onValueChanged.AddListener((value) =>
        {
            TutorialObjectNetworkSync.CmdSetTutorialObjectTag(tutorialObjectId, value);
            //Presenter.SetTutorialObjectTag(value);
        });
        holdableModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleHoldableByPlayer(tutorialObjectId);
        });
        isConvexModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleIsConvex(tutorialObjectId);
        });
        gravityModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialObjectNetworkSync.CmdToggleGravity(tutorialObjectId);
        });

        //holdableModeSwitchButton.onClick.AddListener(ToggleHoldableByPlayer);
        //isConvexModeSwitchButton.onClick.AddListener(ToggleIsConvex);
        //gravityModeSwitchButton.onClick.AddListener(ToggleGravity);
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
        ChangeHoldableSwitch(selectedTutorialObject.holdableByPlayer, false);
        ChangeIsConvexSwitch(selectedTutorialObject.isConvex, false);

        if (!selectedTutorialObject.isCustomObjectPrefab)
        {
            isConvexPanel.gameObject.SetActive(false);
        }
    }

    /*public void ToggleHoldableByPlayer()
    {
        Presenter.ToggleHoldableByPlayer(tutorialObjectId);
    }*/

    private void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            ChangeHoldableSwitch(args.holdableByPlayer);
    }

    /*public void ToggleIsConvex()
    {
        Presenter.ToggleIsConvex(tutorialObjectId);
    }*/

    private void OnIsConvexChanged(IsConvexChangedEventArgs args)
    {
        if (args.objectId == tutorialObjectId)
            ChangeIsConvexSwitch(args.isConvex);
    }

    /*public void ToggleGravity()
    {
        Presenter.ToggleGravity(tutorialObjectId);
    }*/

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

    /*void Remove()
    {
        Presenter.RemoveTutorialObject(tutorialObjectId);
    }*/

    private void OnSelectedChanged(SelectedChangedEventArgs args)
    {
        if (args.isTargetArea)
            return;
        ReBuildView(new List<IHViewElement>(){ IHTutorialObjectList.fromId(args.objectId) });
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
    }

    void ChangeHoldableSwitch(bool value, bool useAnimation = true)
    {
        var pos = value ? 48 : -48;
        holdableModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        holdableModeOnText.color = value ? Color.green : Color.red;
        holdableModeOffText.color = !value ? Color.green : Color.red;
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
