using DG.Tweening;
using Mirror;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPartyMemberRowOld : IHListViewRow
{
    [SerializeField] TextMeshProUGUI memberName;
    [SerializeField] Button kickButton;
    [SerializeField] Button setStudentButton;
    [SerializeField] Button setTeacherButton;
    [SerializeField] GameObject teacherIcon;
    [SerializeField] GameObject playerTypeSwitchPanel;
    [SerializeField] GameObject playerTypeSwitch;
    [SerializeField] Button playerTypeSwitchButton;
    [SerializeField] TextMeshProUGUI playerOneLabel;
    [SerializeField] TextMeshProUGUI playerTwoLabel;
    [SerializeField] Color disabledContentColor;
    CoopTaskPlayerType taskPlayerType = CoopTaskPlayerType.PLAYER_ONE;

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
    public TutorialPresenter TutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    private string playerId;

    void Awake()
    {
        playerTypeSwitchButton.onClick.AddListener(TogglePlayerType);
        kickButton.onClick.AddListener(KickMember);
        setStudentButton.onClick.AddListener(() => SetRole(PartyRole.Student));
        setTeacherButton.onClick.AddListener(() => SetRole(PartyRole.Teacher));
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHPartyMember partyMember)
        {
            playerId = partyMember.cachedUserData._id;
            BuildRow(partyMember);
        }
        else
        {
            Debug.LogError("IHTestRow csak IHTutorialObject elemekkel használható!");
        }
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
        var isCurrentPlayer = currentPlayerId == partyMember.cachedUserData._id;

        memberName.text = partyMember.cachedUserData.name;
        var isLeader = PartyPresenter.IsPartyLeader();
        kickButton.gameObject.SetActive(isLeader && !isCurrentPlayer);
        setStudentButton.gameObject.SetActive(isLeader && partyMember.role != PartyRole.Student && !isCurrentPlayer);
        setTeacherButton.gameObject.SetActive(isLeader && partyMember.role != PartyRole.Teacher && !isCurrentPlayer);
        teacherIcon.gameObject.SetActive(partyMember.role == PartyRole.Teacher);
        ChangePlayerTypeSwitch(false);
        playerTypeSwitchPanel.SetActive(isLeader && TutorialPresenter.GetTutorial().isCoop);
    }

    private void ChangePlayerTypeSwitch(bool useAnimation = true)
    {
        var pos = taskPlayerType == CoopTaskPlayerType.PLAYER_ONE ? -40 : 40;
        playerTypeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        playerTwoLabel.color = taskPlayerType == CoopTaskPlayerType.PLAYER_TWO ? Color.white : disabledContentColor;
        playerOneLabel.color = taskPlayerType == CoopTaskPlayerType.PLAYER_ONE ? Color.white : disabledContentColor;
    }

    private void TogglePlayerType()
    {
        taskPlayerType = taskPlayerType == CoopTaskPlayerType.PLAYER_ONE ? CoopTaskPlayerType.PLAYER_TWO : CoopTaskPlayerType.PLAYER_ONE;
        PartyNetworkSync.Instance.CmdSetPlayerType(playerId, taskPlayerType);
        ChangePlayerTypeSwitch(true);
    }

}
