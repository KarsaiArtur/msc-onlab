using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialPlayModeView : InfoHubView
{
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI tasksCountText;
    [SerializeField] TextMeshProUGUI lastModifiedText;
    [SerializeField] Button exitButton;
    private IHTutorial selectedTutorial;
    public TutorialPresenter tutorialPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    void Awake()
    {
        exitButton.onClick.AddListener(Exit);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        //selectedTutorial = TutorialPlayModeManager.Instance.currentTutorial;
        selectedTutorial = IHTutorial.FromData(tutorialPresenter.GetTutorial());

        titleText.text = selectedTutorial.title;
        descriptionText.text = selectedTutorial.description;
        tasksCountText.text = selectedTutorial.tasks.Count.ToString();
        lastModifiedText.text = selectedTutorial.lastModifiedAt.ToString("yyyy.MM.dd. HH:mm");
    }

    private void Exit()
    {
        TutorialPlayModeManager.Instance.ExitTutorial();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
