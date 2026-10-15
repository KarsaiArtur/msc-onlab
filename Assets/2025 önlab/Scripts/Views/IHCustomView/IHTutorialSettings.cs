using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialSettings : InfoHubView
{
    public TutorialPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialNetworkSync TutorialNetworkSync
    {
        get
        {
            return TutorialNetworkSync.Instance;
        }
    }

    [SerializeField] Button setSpawnPointButton;
    [SerializeField] TextMeshProUGUI soloModeText;
    [SerializeField] TextMeshProUGUI coopModeText;
    [SerializeField] GameObject coopModeSwitch;
    [SerializeField] Button coopModeSwitchButton;

    void Awake()
    {
        setSpawnPointButton.onClick.AddListener(SetSpawnPoint);
        coopModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialNetworkSync.CmdToggleIsCoop();
        });
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var tutorial = Presenter.GetTutorial();
        ChangeIsCoopSwitch(tutorial.isCoop, false);
    }

    private void OnIsCoopChanged(bool isCoop)
    {
        ChangeIsCoopSwitch(isCoop);
    }

    void ChangeIsCoopSwitch(bool value, bool useAnimation = true)
    {
        var pos = value ? 48 : -48;
        coopModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        coopModeText.color = value ? Color.green : Color.red;
        soloModeText.color = !value ? Color.green : Color.red;
    }

    public void SetSpawnPoint()
    {
        var position = Camera.main.transform.localPosition + GameObject.FindGameObjectWithTag("XRRig").transform.position;
        TutorialNetworkSync.CmdSetSpawnPoint(position);
    }

    public override void ReBuildView(List<IHViewElement> elements) { }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        Presenter.AddListenerOnIsCoopChanged(OnIsCoopChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        Presenter.RemoveListenerOnIsCoopChanged(OnIsCoopChanged);
    }
}
