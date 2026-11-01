using Mirror;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPartyMemberRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI memberName;
    [SerializeField] Button setPlayerTypeButton;
    [SerializeField] Button kickButton;
    [SerializeField] Button setStudentButton;
    [SerializeField] Button setTeacherButton;
    [SerializeField] GameObject teacherIcon;
    public PartyPresenter PartyPresenter
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public PlayerPresenter PlayerPresenter
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }
    private string playerId;
    void Awake()
    {
        setPlayerTypeButton.onClick.AddListener(ChangePlayerType);
        kickButton.onClick.AddListener(KickMember);
        setStudentButton.onClick.AddListener(() => SetRole(PartyRole.Student));
        setTeacherButton.onClick.AddListener(() => SetRole(PartyRole.Teacher));
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHPartyMember partyMember)
        {
            playerId = partyMember.id;
            BuildRow(partyMember);
        }
        else
        {
            Debug.LogError("IHTestRow csak IHTutorialObject elemekkel használható!");
        }
    }

    void ChangePlayerType()
    {
        PartyNetworkSync.Instance.CmdSetPlayerType(playerId, CoopTaskPlayerType.PLAYER_TWO);
    }

    private void KickMember()
    {
        var networkPlayer = NetworkClient.localPlayer.GetComponent<TestPlayer>();
        networkPlayer.CmdRemovePlayer(playerId);
    }

    private void SetRole(PartyRole role)
    {
        PartyNetworkSync.Instance.CmdSetPartyMemberRole(playerId, role);
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        return PartyPresenter.GetPartyMembers().ConvertAll(obj => IHPartyMember.CreateFromPartyMemberDto(obj) as IHViewElement);
    }

    private void BuildRow(IHPartyMember partyMember)
    {
        var currentPlayerId = PlayerPresenter.GetCurrentPlayer().id;
        var isCurrentPlayer = currentPlayerId == partyMember.id;

        memberName.text = partyMember.name;
        var isLeader = PartyPresenter.IsPartyLeader();
        kickButton.gameObject.SetActive(isLeader && !isCurrentPlayer);
        setStudentButton.gameObject.SetActive(isLeader && partyMember.role != PartyRole.Student && !isCurrentPlayer);
        setTeacherButton.gameObject.SetActive(isLeader && partyMember.role != PartyRole.Teacher && !isCurrentPlayer);
        teacherIcon.gameObject.SetActive(partyMember.role == PartyRole.Teacher);
    }
}
