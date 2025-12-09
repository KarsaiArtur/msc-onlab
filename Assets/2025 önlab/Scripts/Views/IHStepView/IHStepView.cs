using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHStepView : InfoHubView
{
    [SerializeField] protected TextMeshProUGUI titleText;
    [SerializeField] protected TextMeshProUGUI descriptionText;
    [SerializeField] protected Button doneButton;
    [SerializeField] protected Image completedIcon;
    [SerializeField] protected Button extraButton;
    [SerializeField] protected Button backwardButton;
    [SerializeField] protected Button forwardButton;
    [SerializeField] protected TextMeshProUGUI currentStepText;
    [SerializeField] protected TextMeshProUGUI allStepText;
    protected List<IHViewElement> elements;

    public override void BuildView(List<IHViewElement> elements)
    {

    }

    void BuildStep()
    {

    }

    public override List<IHViewElement> GetElements()
    {
        throw new System.NotImplementedException();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        throw new System.NotImplementedException();
    }
}