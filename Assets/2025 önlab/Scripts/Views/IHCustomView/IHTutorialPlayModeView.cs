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
    public TutorialPresenter tutorialPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialTaskPresenter tutorialTaskPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }

    void Awake()
    {
        exitButton.onClick.AddListener(Exit);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        var tutorialTasks = tutorialTaskPresenter.GetAllTutorialTasks();

        titleText.text = selectedTutorial.title;
        descriptionText.text = selectedTutorial.description;
        tasksCountText.text = tutorialTasks.Count.ToString();
        lastModifiedText.text = selectedTutorial.localLastModifiedAt?.ToString("yyyy.MM.dd. HH:mm");
    }

    private void Exit()
    {
        ObjectManager.Instance.ClearAllObjects();
        PartyLeaveManager.Leave();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
