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
    [SerializeField] Button createButton;
    [SerializeField] Button leaveButton;
    [SerializeField] Button disbandButton;
    [SerializeField] Button startButton;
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

    void Awake()
    {
        createButton.onClick.AddListener(Create);
        joinButton.onClick.AddListener(Join);
        leaveButton.onClick.AddListener(Leave);
        disbandButton.onClick.AddListener(Disband);
        startButton.onClick.AddListener(StartParty);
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
        startButton.gameObject.SetActive(false);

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
        startButton.gameObject.SetActive(isLeader);
    }

    private void Create()
    {
        var partyCode = PartyCodeUtility.Encode(Variables.PublicId);
        Debug.Log("Created party with code: " + partyCode);
        partyCodeText.text = partyCode;

        var manager = GameObject.FindWithTag("NetworkManager").GetComponent<NetworkManager>();
        manager.StartHost();
    }

    private void Join()
    {   
        var manager = GameObject.FindWithTag("NetworkManager").GetComponent<NetworkManager>();

        var partyCode = codeInputField.text;
        var ip = PartyCodeUtility.Decode(partyCode);

        manager.networkAddress = ip;
        
        //TestPlayer.SelectGrabInteractable();

        manager.StartClient();
    }

    private void Leave()
    {
        var player = NetworkClient.localPlayer.GetComponent<TestPlayer>();

        player.CmdRemovePlayer(player.playerId);
    }

    private void Disband()
    {
        var manager = GameObject.FindWithTag("NetworkManager").GetComponent<NetworkManager>();
        manager.StopHost();
    }

    private void StartParty()
    {
        var tutorials = AppInit.Instance.TutorialPresenter.GetLocalTutorials();
        if (tutorials.Count == 0)
        {
            var tutorial = new TutorialDto("test", "test", MongoIdGenerator.Generate(), DateTime.Now, new Vector3Data(new Vector3(0, 0, 0)));
            AppInit.Instance.TutorialPresenter.SaveTutorial();
            tutorials = AppInit.Instance.TutorialPresenter.GetLocalTutorials();
        }
        var ihTutoral = IHTutorial.FromData(tutorials[0]);
        TutorialEditorManager.Instance.StartTutorialEditor(ihTutoral);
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
