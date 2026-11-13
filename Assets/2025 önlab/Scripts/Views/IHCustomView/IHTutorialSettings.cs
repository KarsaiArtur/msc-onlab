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
    [SerializeField] Button finalizeButton;
    [SerializeField] TextMeshProUGUI finalizeText;
    [SerializeField] TextMeshProUGUI warningText;

    void Awake()
    {
        setSpawnPointButton.onClick.AddListener(SetSpawnPoint);
        coopModeSwitchButton.onClick.AddListener(() =>
        {
            TutorialNetworkSync.CmdToggleIsCoop();
        });
        finalizeButton.onClick.AddListener(() =>
        {
            TutorialNetworkSync.CmdToggleIsFinalized();
        });
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var tutorial = Presenter.GetTutorial();
        ChangeIsCoopSwitch(tutorial.isCoop, false);
        InitIsFinalizedButton(tutorial.isFinalized);
        //finalizeButton.interactable = tutorial.localLastModifiedAt == tutorial.serverLastModifiedAt;
        warningText.gameObject.SetActive(tutorial.localLastModifiedAt != tutorial.serverLastModifiedAt);
    }

    private void OnIsCoopChanged(bool isCoop)
    {
        ChangeIsCoopSwitch(isCoop);
    }

    private void OnIsFinalizedChanged(bool isFinalized)
    {
        InitIsFinalizedButton(isFinalized);
    }

    void ChangeIsCoopSwitch(bool value, bool useAnimation = true)
    {
        var pos = value ? 48 : -48;
        coopModeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        coopModeText.color = value ? Color.green : Color.red;
        soloModeText.color = !value ? Color.green : Color.red;
    }

    void InitIsFinalizedButton(bool isFinalized)
    {
        if (isFinalized)
        {
            finalizeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Unfinalize";
            finalizeText.text = "Unfinalizing immediately deletes saved times, but will allow you to edit the tutorial again.";
            finalizeButton.GetComponent<Image>().color = Color.red;
        }
        else
        {
            finalizeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Finalize";
            finalizeText.text = "Finalizing is required for times to be saved, but will prevent further edits.";
            finalizeButton.GetComponent<Image>().color = Color.blue;
        }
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
        Presenter.AddListenerOnIsFinalizedChanged(OnIsFinalizedChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        Presenter.RemoveListenerOnIsCoopChanged(OnIsCoopChanged);
        Presenter.RemoveListenerOnIsFinalizedChanged(OnIsFinalizedChanged);
    }
}
