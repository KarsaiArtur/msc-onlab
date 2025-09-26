using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHStepView : InfoHubView
{
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] Button doneButton;
    [SerializeField] Button extraButton;
    [SerializeField] Button backwardButton;
    [SerializeField] Button forwardButton;
    [SerializeField] TextMeshProUGUI progressText;
    IHViewElement element;
    int currentStepIndex = 0;
    int stepsDone = 0;

    public override void BuildView(Transform parent, List<IHViewElement> elements, InfoHubViewData data)
    {
        if (elements.Count > 0 && data is IHStepViewData stepViewData)
        {
            doneButton.onClick.AddListener(stepViewData.OnDone);
            backwardButton.onClick.AddListener(stepViewData.OnBack);
        }
        /*if (elements.Count > 0 && elements[0] is IHTask task)
        {
            this.task = task;
            doneButton.onClick.AddListener(() => TaskDone());
            backwardButton.onClick.AddListener(() =>
            {
                currentStepIndex--;
                BuildStep();
            });
            forwardButton.onClick.AddListener(() =>
            {
                currentStepIndex++;
                BuildStep();
            });
            BuildStep();
        }*/
        else
        {
            Debug.LogError("IHStepView csak IHTask elemekkel használható!");
        }
    }

    void TaskDone()
    {
        if (stepsDone == task.steps.Count)
        {
            task.completed = true;
        }
        else
        {
            currentStepIndex++;
            stepsDone++;
            BuildStep();
        }
    }

    void BuildStep()
    {
        descriptionText.text = task.steps[currentStepIndex].description;
        progressText.text = stepsDone + "/" + task.steps.Count;
        if (currentStepIndex > 0)
        {
            backwardButton.gameObject.SetActive(true);
        }
        else
        {
            backwardButton.gameObject.SetActive(false);
        }
        if (currentStepIndex < task.steps.Count - 1)
        {
            forwardButton.gameObject.SetActive(true);
        }
        else
        {
            forwardButton.gameObject.SetActive(false);
        }
    }

    public override void SetOnSelect(Button button, UnityAction onSelect)
    {

    }
}

public class IHStepViewData : InfoHubViewData
{
    public UnityAction OnDone;
    public UnityAction OnProblem;
    public UnityAction OnBack;
}