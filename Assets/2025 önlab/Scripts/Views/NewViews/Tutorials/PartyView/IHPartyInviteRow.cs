using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartyInviteRow : IHListViewRow
{
    [SerializeField] private TextMeshProUGUI userNameText;
    [SerializeField] private IHAvatarWidget avatarWidget;
    [SerializeField] private TextMeshProUGUI tutorialTitleText;
    [SerializeField] private Button acceptButton;
    [SerializeField] private Button rejectButton;
    private IHPartyInvite partyInvite;
    private IHListView listView;
    private int rebuildVersion;

    public PartyPresenter partyPresenter =>
        AppInit.Instance.PartyPresenter;

    private void Awake()
    {
        acceptButton.onClick.AddListener(AcceptInvite);
        rejectButton.onClick.AddListener(RejectInvite);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHPartyInvite invite)
        {
            BuildRow(invite);
        }
        else
        {
            Debug.LogError(
                "PartyInviteRow csak IHPartyInvite elemekkel használható!"
            );
        }
    }

    private void BuildRow(IHPartyInvite invite)
    {
        partyInvite = invite;

        userNameText.text = invite.userData.name;
        avatarWidget.Initialize(invite.userData);

        tutorialTitleText.text = invite.tutorialTitle;
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        var invites = await partyPresenter.GetPartyInvites();

        return invites.ConvertAll(
            invite => IHPartyInvite.CreateFromDto(invite) as IHViewElement
        );
    }

    private async void AcceptInvite()
    {
        if (partyInvite == null)
            return;

        try
        {
            // 1. Meghívó elfogadása a backend felé
            await partyPresenter.AcceptPartyInvite(
                partyInvite.partyInviteId
            );

            // 2. Csatlakozás a partyhoz
            JoinParty(partyInvite.partyCode);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void JoinParty(string partyCode)
    {
        var manager = Mirror.NetworkManager.singleton;

        if (manager == null)
        {
            Debug.LogError("NetworkManager nem található!");
            return;
        }

        var ip = PartyCodeUtility.Decode(partyCode);

        partyPresenter.SetEnteredPartyCode(partyCode);

        manager.networkAddress = ip;

        manager.StartClient();
    }

    private async void RejectInvite()
    {
        if (partyInvite == null)
            return;

        try
        {
            await partyPresenter.RejectPartyInvite(
                partyInvite.partyInviteId
            );
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private async void RebuildView(EventArgs args)
    {
        var version = ++rebuildVersion;
        var currentListView = listView;

        if (currentListView == null)
            return;

        var elements = await currentListView.GetElements();

        if (this == null || currentListView == null || version != rebuildVersion)
            return;

        currentListView.BuildView(elements);
    }

    private void OnPartyInviteAccepted(PartyInviteAcceptedEventArgs args)
    {
        if (args.partyInviteId == partyInvite?.partyInviteId)
        {
            RebuildView(args);
        }
    }

    private void OnPartyInviteRejected(PartyInviteRejectedEventArgs args)
    {
        if (args.partyInviteId == partyInvite?.partyInviteId)
        {
            RebuildView(args);
        }
    }

    public override void InitListenerRowListeners(IHListView listView)
    {
        base.InitListenerRowListeners(listView);

        this.listView = listView;

        partyPresenter.AddListenerOnPartyInviteAccepted(OnPartyInviteAccepted);
        partyPresenter.AddListenerOnPartyInviteRejected(OnPartyInviteRejected);
    }

    public override void DisposeListenerRowListeners()
    {
        base.DisposeListenerRowListeners();

        rebuildVersion++;
        listView = null;

        partyPresenter.RemoveListenerOnPartyInviteAccepted(OnPartyInviteAccepted);
        partyPresenter.RemoveListenerOnPartyInviteRejected(OnPartyInviteRejected);
    }

    private void OnDestroy()
    {
        acceptButton.onClick.RemoveListener(AcceptInvite);
        rejectButton.onClick.RemoveListener(RejectInvite);
    }
}