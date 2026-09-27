using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mirror;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHPartyView : InfoHubView
{
    [SerializeField] GameObject noPartyPanel;
    [SerializeField] Button joinButton;
    [SerializeField] Button leaveButton;
    [SerializeField] Button disbandButton;
    [SerializeField] Button startEditorButton;
    [SerializeField] Button startPlayModeButton;
    [SerializeField] TMP_InputField codeInputField;
    [SerializeField] IHListView listView;
    [SerializeField] TextMeshProUGUI partyCodeText;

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
        joinButton.onClick.AddListener(Join);
        leaveButton.onClick.AddListener(Leave);
        disbandButton.onClick.AddListener(Disband);
        startEditorButton.onClick.AddListener(StartEditor);
        startPlayModeButton.onClick.AddListener(StartPartyPlayMode);
    }

    public override async void ReBuildView(List<IHViewElement> elementList)
    {
        BuildView(elementList);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var isPartyActive = partyPresenter.IsPartyActive();

        if (isPartyActive) {
            BuildActivePartyView();
        } else
        {
            BuildNoPartyView();
        }
    }

    private void BuildNoPartyView()
    {
        if (listView == null) return;
        listView.gameObject.SetActive(false);
        leaveButton.gameObject.SetActive(false);
        disbandButton.gameObject.SetActive(false);
        startEditorButton.gameObject.SetActive(false);
        startPlayModeButton.gameObject.SetActive(false);

        noPartyPanel.gameObject.SetActive(true);
    }

    private async void BuildActivePartyView()
    {
        if (listView == null) return;
        var elements = await listView.GetElements();
        listView.gameObject.SetActive(true);
        listView.BuildView(elements);
        
        noPartyPanel.gameObject.SetActive(false);

        var isLeader = partyPresenter.IsPartyLeader();
        leaveButton.gameObject.SetActive(!isLeader);
        disbandButton.gameObject.SetActive(isLeader);
        startEditorButton.gameObject.SetActive(isLeader);
        startPlayModeButton.gameObject.SetActive(isLeader);
        partyCodeText.text = partyPresenter.GetPartyCode();

        var selectedTutorial = tutorialPresenter.GetTutorial();

        var enableStartPlayModeButton = isLeader && selectedTutorial?.isPlayable == true;
        DisableButton(startPlayModeButton, enableStartPlayModeButton);
    }

    private void DisableButton(Button button, bool enabled)
    {
        button.enabled = enabled;
        var colors = button.colors;
        colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    private void Join()
    {   
        var manager = NetworkManager.singleton;

        var partyCode = codeInputField.text;
        var ip = PartyCodeUtility.Decode(partyCode);

        partyPresenter.SetEnteredPartyCode(partyCode);

        manager.networkAddress = ip;
        
        //TestPlayer.SelectGrabInteractable();

        manager.StartClient();
    }

    private void Leave()
    {
        //var player = NetworkClient.localPlayer.GetComponent<TestPlayer>();

        //player.CmdRemovePlayer(player.playerId);
        PartyLeaveManager.Leave();
    }

    private void Disband()
    {
        //var manager = GameObject.FindWithTag("NetworkManager").GetComponent<NetworkManager>();
        //manager.StopHost();
        PartyLeaveManager.Leave();
    }

    private void StartEditor()
    {
        TutorialEditorManager.Instance.StartTutorialEditor();
    }

    private void StartPartyPlayMode()
    {
        TutorialPlayModeManager.Instance.StartTutorialPlayMode();
    }

    public override void InitListeners(InfoHub infoHub)
    {
        partyPresenter.AddListenerOnPartyMemberAdded(OnPartyMemberAdded);
        partyPresenter.AddListenerOnPartyCreated(OnPartyCreated);
        partyPresenter.AddListenerOnPartyMemberRemoved(OnPartyMemberRemoved);
        partyPresenter.AddListenerOnPartyMemberRoleChanged(OnPartyMemberRoleChanged);
    }

    public override void DisposeListeners()
    {
        partyPresenter.RemoveListenerOnPartyMemberAdded(OnPartyMemberAdded);
        partyPresenter.RemoveListenerOnPartyCreated(OnPartyCreated);
        partyPresenter.RemoveListenerOnPartyMemberRemoved(OnPartyMemberRemoved);
        partyPresenter.RemoveListenerOnPartyMemberRoleChanged(OnPartyMemberRoleChanged);
    }

    private void OnPartyMemberAdded(EventArgs args)
    {
        ReBuildView(new List<IHViewElement>());
    }

    private void OnPartyCreated(EventArgs args)
    {

        ReBuildView(new List<IHViewElement>());
    }

    private void OnPartyMemberRemoved(EventArgs args)
    {

        ReBuildView(new List<IHViewElement>());
    }

    private void OnPartyMemberRoleChanged(PartyMemberRoleChangedEventArgs args)
    {
        ReBuildView(new List<IHViewElement>());
    }
}
