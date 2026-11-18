using DG.Tweening;
using Mirror;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialPlayModeView : InfoHubView
{
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] Button exitButton;
    [SerializeField] GameObject teacherRoleContainer;
    [SerializeField] GameObject pingModeSwitch;
    [SerializeField] Button pingModeSwitchButton;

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
    public TutorialTimePresenter tutorialTimePresenter
    {
        get
        {
            return AppInit.Instance.TutorialTimePresenter;
        }
    }
    public PartyPresenter partyPresenter
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public PlayerPresenter playerPresenter
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }

    double startTime = -1;

    void Awake()
    {
        exitButton.onClick.AddListener(Exit);
        pingModeSwitchButton.onClick.AddListener(TogglePingMode);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();

        titleText.text = selectedTutorial.title;
        descriptionText.text = selectedTutorial.description;

        if (tutorialTaskPresenter.GetActiveTaskIds().Count > 0)
        {
            startTime = tutorialTimePresenter.GetStartTime();
        }
        else
        {
            StopTimer();
        }

        var isPingModeOn = tutorialPresenter.IsPingModeActive();
        ChangePingModeSwitch(isPingModeOn, false);

        var currentPlayer = playerPresenter.GetCurrentPlayer();
        var partyMember = partyPresenter.GetPartyMembers().FirstOrDefault(x => x.id == currentPlayer.id);

        teacherRoleContainer.SetActive(partyMember != null && partyMember.role == PartyRole.Teacher);
    }

    private void TogglePingMode()
    {
        tutorialPresenter.TogglePingMode();
    }

    public void OnPingModeToggled(bool isOn)
    {
        ChangePingModeSwitch(isOn);
    }

    void ChangePingModeSwitch(bool isOn, bool useAnimation = true)
    {
        var pos = isOn ? 13.3f : -13.3f;
        pingModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);
        
        pingModeSwitch.GetComponentInChildren<Image>().color = isOn ? Color.white : new Color(0.4f, 0.49f, 0.64f);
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

    private void Update()
    {
        if (startTime != -1)
        {
            ChangeTimer(NetworkTime.time - startTime);
        }
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (!(args.taskIds != null && args.taskIds.Any()))
        {
            StopTimer();
        }
    }

    void ChangeTimer(double time)
    {
        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);
        int milliseconds = (int)((time % 1) * 1000);
        timerText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";
    }

    void StopTimer()
    {
        startTime = -1;
        ChangeTimer(tutorialTimePresenter.GetFinishTime());
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        tutorialPresenter.AddListenerOnPingModeChanged(OnPingModeToggled);
        tutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        tutorialPresenter.RemoveListenerOnPingModeChanged(OnPingModeToggled);
        tutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }
}
