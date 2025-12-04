using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTaskDetailView : InfoHubView
{
    [SerializeField] TMP_InputField taskNameField;
    [SerializeField] TMP_InputField taskDescriptionField;
    [SerializeField] TMP_InputField taskTagField;
    [SerializeField] GameObject detectModeSwitch;
    [SerializeField] GameObject objectDetectModeSwitch;
    [SerializeField] Button decrementTargetButton;
    [SerializeField] Button incrementTargetButton;
    [SerializeField] TextMeshProUGUI targetNumberText;
    [SerializeField] SwitchViewButton removeButton;
    [SerializeField] GameObject objectDetectModePanel;
    [SerializeField] TextMeshProUGUI objectModeText;
    [SerializeField] TextMeshProUGUI playerModeText;
    [SerializeField] TextMeshProUGUI putInModeText;
    [SerializeField] TextMeshProUGUI takeAwayModeText;
    private IHTask selectedTask;

    void Awake()
    {
        decrementTargetButton.onClick.AddListener(DecrementTargetButtonPressed);
        incrementTargetButton.onClick.AddListener(IncrementTargetButtonPressed);
        removeButton.AddListener(Remove);
        taskNameField.onValueChanged.AddListener((value) =>
        {
            selectedTask.title = value;
        });
        taskDescriptionField.onValueChanged.AddListener((value) =>
        {
            selectedTask.description = value;
        });
        taskTagField.onValueChanged.AddListener((value) =>
        {
            selectedTask.tagName = value;
        });
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (elements.All(e => e is IHTask))
        {
            if (elements.Count != 0)
            {
                selectedTask = elements[0] as IHTask;
            }
        }
        else
        {
            Debug.LogError($"IHTaskDetailView csak IHTask elemekkel haszn�lhat�! ${elements[0].GetType()}");
        }

        taskNameField.text = selectedTask.title;
        taskDescriptionField.text = selectedTask.description;
        taskTagField.text = selectedTask.tagName;;
        targetNumberText.text = selectedTask.targetNumber.ToString();
        DetectModeChanged(selectedTask.detectMode);
        ObjectDetectModeChanged(selectedTask.objectDetectMode);
    }

    void DetectModeChanged(DetectMode value)
    {
        selectedTask.detectMode = value;

        var pos = selectedTask.detectMode == DetectMode.DETECT_PLAYERS ? 48 : -48;
        detectModeSwitch.transform.DOLocalMoveX(pos,0.2f);

        objectDetectModePanel.SetActive(selectedTask.detectMode == DetectMode.DETECT_OBJECTS);

        objectModeText.color = selectedTask.detectMode == DetectMode.DETECT_OBJECTS ? Color.green : Color.red;
        playerModeText.color = selectedTask.detectMode == DetectMode.DETECT_PLAYERS ? Color.green : Color.red;

        putInModeText.text = selectedTask.detectMode == DetectMode.DETECT_OBJECTS ? "Put In Objects" : "Enter Area";
        takeAwayModeText.text = selectedTask.detectMode == DetectMode.DETECT_OBJECTS ? "Take Away Objects" : "Exit Area";
    }

    void ObjectDetectModeChanged(ObjectDetectMode value)
    {
        selectedTask.objectDetectMode = value;

        var pos = selectedTask.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS ? 48 : -48;
        objectDetectModeSwitch.transform.DOLocalMoveX(pos,0.2f);

        putInModeText.color = selectedTask.objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);
        takeAwayModeText.color = selectedTask.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS ? new Color(0.85f, 1f, 0.98f) : new Color(0.96f, 0.77f, 0.40f);
    }

    void DecrementTargetButtonPressed()
    {
        selectedTask.targetNumber = Math.Max(0, selectedTask.targetNumber - 1);
        targetNumberText.text = selectedTask.targetNumber.ToString();
    }

    void IncrementTargetButtonPressed()
    {
        selectedTask.targetNumber++;
        targetNumberText.text = selectedTask.targetNumber.ToString();
    }

    void Remove()
    {
        var tutorialObject = ObjectManager.Instance.GetAllPlacedObjects().Find(t => t.tutorialObject.taskID == selectedTask.id);
        tutorialObject.tutorialObject.taskID = "";
        TutorialEditorManager.Instance.TutorialTasks.Remove(selectedTask);
    }

    private void DisableButton(Button button, bool enabled)
    {
        button.enabled = enabled;
        var colors = button.colors;
        colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
    }

    public void OnDetectModeSwitched(){
        var newMode = selectedTask.detectMode == DetectMode.DETECT_OBJECTS ? DetectMode.DETECT_PLAYERS : DetectMode.DETECT_OBJECTS;
        DetectModeChanged(newMode);
    }

    public void OnObjectDetectModeSwitched(){
        var newMode = selectedTask.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS ? ObjectDetectMode.PUT_IN_OBJECTS : ObjectDetectMode.TAKE_AWAY_OBJECTS;
        ObjectDetectModeChanged(newMode);
    }
}
