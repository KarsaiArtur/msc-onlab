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
    [SerializeField] TMP_InputField taskNameField;
    [SerializeField] TMP_InputField taskTagField;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] TextMeshProUGUI holdableModeOnText;
    [SerializeField] TextMeshProUGUI holdableModeOffText;
    [SerializeField] TextMeshProUGUI gravityModeOnText;
    [SerializeField] TextMeshProUGUI gravityModeOffText;
    [SerializeField] GameObject holdableModeSwitch;
    [SerializeField] GameObject gravityModeSwitch;
    private IHTutorialObject selectedTutorialObject;

    void Awake()
    {
        removeButton.AddListener(Remove);
        taskNameField.onValueChanged.AddListener((value) =>
        {
            selectedTutorialObject.tutorialObject.name = value;
        });
        taskTagField.onValueChanged.AddListener((value) =>
        {
            selectedTutorialObject.tutorialObject.tagName = value;
        });
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (elements.All(e => e is IHTutorialObject))
        {
            if (elements.Count != 0)
            {
                selectedTutorialObject = elements[0] as IHTutorialObject;
            }
        }
        else
        {
            Debug.LogError($"IHTaskDetailView csak IHTask elemekkel használható! ${elements[0].GetType()}");
        }

        taskNameField.text = selectedTutorialObject.tutorialObject.name;
        taskTagField.text = selectedTutorialObject.tutorialObject.tagName;
        ChangeGravitySwitch(selectedTutorialObject.tutorialObject.useGravity.Value, false);
        ChangeHoldableSwitch(selectedTutorialObject.tutorialObject.holdableByPlayer.Value, false);
        
        selectedTutorialObject.tutorialObject.AddHoldableModeChangedAction((bool value) =>
        {
            ChangeHoldableSwitch(value);
        });
        
        selectedTutorialObject.tutorialObject.AddGravityModeChangedAction((bool value) =>
        {
            ChangeGravitySwitch(value);
        });
    }

    void Remove()
    {
        selectedTutorialObject.tutorialObject.DeleteObject();
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        ObjectManager.Instance.AddInteractiveObjectChangedAction(() =>
        {
            infoHub.GoBackView();
        });
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        selectedTutorialObject.tutorialObject.ResetHoldableModeChangedAction();
        selectedTutorialObject.tutorialObject.ResetGravityModeChangedAction();
    }

    public void OnHoldableModeChanged()
    {
        selectedTutorialObject.tutorialObject.ToggleHoldableByPlayer();
        
        ChangeHoldableSwitch(selectedTutorialObject.tutorialObject.holdableByPlayer.Value);
    }

    void ChangeHoldableSwitch(bool value, bool useAnimation = true)
    {
        var pos = value ? 48 : -48;
        holdableModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        holdableModeOnText.color = value ? Color.green : Color.red;
        holdableModeOffText.color = !value ? Color.green : Color.red;
    }

    public void OnGravityModeChanged()
    {
        selectedTutorialObject.tutorialObject.ToggleGravity();
        
        ChangeGravitySwitch(selectedTutorialObject.tutorialObject.useGravity.Value);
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
    }
}
