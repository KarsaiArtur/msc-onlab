using System;
using System.Collections.Generic;
using System.Linq;
using Mirror;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IHPartyView : InfoHubView
{
    [SerializeField] Button createButton;
    [SerializeField] Button joinButton;
    [SerializeField] TMP_InputField nameField;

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
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        var isPartyActive = partyPresenter.IsPartyActive();

        if (isPartyActive) {
            BuildActivePartyView(elements);
        } else
        {
            BuildNoPartyView();
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
    }

    private void BuildNoPartyView()
    {
        EnableButton(createButton, true);
        EnableButton(joinButton, true);
    }

    private void BuildActivePartyView(List<IHViewElement> elements)
    {
        var partyMembers = partyPresenter.GetPartyMembers();

        //TODO: Build the view with the party members data

        EnableButton(createButton, false);
        EnableButton(joinButton, false);
    }

    private void EnableButton(Button button, bool enabled)
    {
        button.enabled = enabled;
        var colors = button.colors;
        colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
    }

    private void Create()
    {
        var name = nameField.text;
        playerPresenter.ChangeName(name);
        
        partyPresenter.CreateNewParty();
        Debug.Log("Party created with name: " + name);

        var manager = GameObject.FindWithTag("NetworkManager").GetComponent<NetworkManager>();
        manager.StartHost();
    }

    private void Join()
    {
        var name = nameField.text;
        playerPresenter.ChangeName(name);

        //partyPresenter.JoinParty();

        var manager = GameObject.FindWithTag("NetworkManager").GetComponent<NetworkManager>();
        manager.StartClient();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
