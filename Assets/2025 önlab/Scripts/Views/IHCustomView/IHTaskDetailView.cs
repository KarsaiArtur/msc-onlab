using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTaskDetailView : InfoHubView
{
    [SerializeField] TMP_InputField taskNameField;
    [SerializeField] TMP_InputField taskDescriptionField;
    [SerializeField] TMP_InputField taskTagField;
    [SerializeField] Toggle objectToggle;
    [SerializeField] Toggle putObjectsToggle;
    [SerializeField] Button decrementTargetButton;
    [SerializeField] Button incrementTargetButton;
    [SerializeField] TextMeshProUGUI targetNumberText;
    [SerializeField] SwitchViewButton removeButton;
    private IHTask selectedTask;

    void Awake()
    {
        objectToggle.onValueChanged.AddListener(ObjectToggleChanged);
        putObjectsToggle.onValueChanged.AddListener(PutObjectsToggleChanged);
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
        //if (elements.All(e => e is IHTaskList))
        //{
        //    if (elements.Count != 0)
        //    {
        //        selectedTask = (elements[0] as IHTaskList).downloadedTutorial;
        //    }
        //}
        //else
        //{
        //    Debug.LogError($"IHTaskDetailView csak IHTask elemekkel haszn�lhat�! ${elements[0].GetType()}");
        //}

        taskNameField.text = selectedTask.title;
        taskDescriptionField.text = selectedTask.description;
        taskTagField.text = selectedTask.tagName;
        objectToggle.isOn = selectedTask.detectObjects;
        putObjectsToggle.isOn = selectedTask.putObjects;
        targetNumberText.text = selectedTask.targetNumber.ToString();
        DisableButton(decrementTargetButton, selectedTask.detectObjects);
        DisableButton(decrementTargetButton, selectedTask.detectObjects);
    }

    void ObjectToggleChanged(bool value)
    {
        selectedTask.detectObjects = value;
        DisableButton(decrementTargetButton, value);
        DisableButton(decrementTargetButton, value);
    }

    void PutObjectsToggleChanged(bool value)
    {
        selectedTask.putObjects = value;
    }

    void DecrementTargetButtonPressed()
    {
        selectedTask.targetNumber = Mathf.Max(0, selectedTask.targetNumber - 1);
        targetNumberText.text = selectedTask.targetNumber.ToString();
    }

    void IncrementTargetButtonPressed()
    {
        selectedTask.targetNumber++;
        targetNumberText.text = selectedTask.targetNumber.ToString();
    }

    void Remove()
    {
        TutorialEditorManager.Instance.currentTutorial.tasks.Remove(selectedTask);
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
        ///TODO
        throw new System.NotImplementedException();
    }
}
