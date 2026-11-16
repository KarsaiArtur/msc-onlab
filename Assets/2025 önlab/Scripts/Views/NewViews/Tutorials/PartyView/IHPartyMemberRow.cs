using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartyMemberRow : IHListViewRow
{
    [Serializable]
    private class RoleButton
    {
        public GameObject buttonContainer;
        public Button button;
        public Image background;
        public Image icon;
        public TextMeshProUGUI text;
        public Color activeColor = Color.white;
    }

    [Header("Player")]
    [SerializeField] private IHAvatarWidget avatarWidget;
    [SerializeField] private TextMeshProUGUI memberName;
    [SerializeField] private GameObject partyLeaderIndicator;
    [SerializeField] private GameObject teacherIcon;

    [Header("Actions")]
    [SerializeField] private GameObject kickButtonContainer;
    [SerializeField] private Button kickButton;

    [Header("Role Buttons")]
    [SerializeField] private RoleButton teacherButton;
    [SerializeField] private RoleButton playerButton;
    [SerializeField] private RoleButton p1Button;
    [SerializeField] private RoleButton p2Button;

    [Header("Button Colors")]
    [SerializeField] private Color inactiveColor;

    [Header("Player Background")]
    [SerializeField] private Sprite teacherBackgroundSprite;
    [SerializeField] private Sprite playerBackgroundSprite;
    [SerializeField] private Color playerBackgroundColor;
    [SerializeField] private Color p1BackgroundColor;
    [SerializeField] private Color p2BackgroundColor;
    [SerializeField] private Image backgroundImage;
    private IHPartyMember partyMember;
    public PartyPresenter PartyPresenter => AppInit.Instance.PartyPresenter;
    public PlayerPresenter PlayerPresenter => AppInit.Instance.PlayerPresenter;
    public TutorialPresenter TutorialPresenter => AppInit.Instance.TutorialPresenter;

    private void Awake()
    {
        kickButton.onClick.AddListener(KickMember);

        teacherButton.button.onClick.AddListener(SetTeacher);
        playerButton.button.onClick.AddListener(SetPlayer);
        p1Button.button.onClick.AddListener(SetPlayerOne);
        p2Button.button.onClick.AddListener(SetPlayerTwo);

        playerButton.buttonContainer.gameObject.SetActive(false);
    }

    public override void InitListeners()
    {
        base.InitListeners();

        PartyPresenter.AddListenerOnPartyMemberRoleChanged(OnPartyMemberRoleChanged);
        PartyPresenter.AddListenerOnPartyMemberPlayerTypeChanged(OnPartyMemberPlayerTypeChanged);
        PartyPresenter.AddListenerOnTutorialModeToggled(OnTutorialModeToggled);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        PartyPresenter.RemoveListenerOnPartyMemberRoleChanged(OnPartyMemberRoleChanged);
        PartyPresenter.RemoveListenerOnPartyMemberPlayerTypeChanged(OnPartyMemberPlayerTypeChanged);
        PartyPresenter.RemoveListenerOnTutorialModeToggled(OnTutorialModeToggled);
    }

    private void OnPartyMemberRoleChanged(EventArgs args)
    {
        RefreshRow();
    }

    private void OnPartyMemberPlayerTypeChanged(EventArgs args)
    {
        RefreshRow();
    }

    private void OnTutorialModeToggled(TutorialModeToggledEventArgs args)
    {
        Debug.Log($"Tutorial mode toggled");
        RefreshRow();
    }

    private void RefreshRow()
    {
        if (string.IsNullOrEmpty(partyMember?.cachedUserData._id))
            return;

        var memberDto = PartyPresenter.GetPartyMembers()
            .FirstOrDefault(x => x.id == partyMember.cachedUserData._id);

        if (memberDto == null)
            return;

        var element = IHPartyMember.CreateFromPartyMemberDto(memberDto) as IHViewElement;

        Debug.Log($"Refreshing row for member: {partyMember.cachedUserData.name}, new role: {memberDto.role}, new player type: {memberDto.coopTaskPlayerType}");
        if (element != null)
            BuildRow(element);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHPartyMember member)
        {
            BuildRow(member);
        }
        else
        {
            Debug.LogError("PartyMemberRow csak IHPartyMember elemekkel használható!");
        }
    }

    private void BuildRow(IHPartyMember member)
    {
        partyMember = member;

        memberName.text = member.cachedUserData.name;
        avatarWidget.Initialize(member.cachedUserData);

        var currentPlayerId = PlayerPresenter.GetCurrentPlayer().id;
        bool isCurrentPlayer = currentPlayerId == member.cachedUserData._id;

        bool isCurrentPlayerLeader = PartyPresenter.IsPartyLeader();
        bool isMemberLeader = PartyPresenter.GetPartyLeader() == member.cachedUserData._id;

        // A PlayerType a PartyMemberDto-ból érkezik.
        var memberDto = PartyPresenter.GetPartyMembers()
            .FirstOrDefault(x => x.id == member.cachedUserData._id);

        // Avatar
        // Az avatar inicializálását a CachedUser adatok elérhetőségéhez kötjük.

        // Party leader indicator
        partyLeaderIndicator.SetActive(isMemberLeader);

        // Teacher indicator
        teacherIcon.SetActive(partyMember.role == PartyRole.Teacher && !isCurrentPlayerLeader);

        
        kickButtonContainer.gameObject.SetActive(
            isCurrentPlayerLeader && !isCurrentPlayer
        );
        kickButton.gameObject.SetActive(
            isCurrentPlayerLeader && !isCurrentPlayer
        );

        // Role buttons
        bool canChangeRole = isCurrentPlayerLeader;
        bool isTutorialCoop = TutorialPresenter.GetTutorial()?.isCoop ?? false;

        teacherButton.buttonContainer.gameObject.SetActive(canChangeRole);
        playerButton.buttonContainer.SetActive(
            canChangeRole && !isTutorialCoop
        );

        p1Button.buttonContainer.SetActive(
            canChangeRole && isTutorialCoop
        );

        p2Button.buttonContainer.SetActive(
            canChangeRole && isTutorialCoop
        );

        InitializeBackground();
        UpdateButtonColors();
        
        if (PartyPresenter.IsEditorMode())
        {
            teacherButton.button.gameObject.SetActive(false);
            teacherIcon.gameObject.SetActive(false);
            playerButton.button.gameObject.SetActive(false);
            p1Button.button.gameObject.SetActive(false);
            p2Button.button.gameObject.SetActive(false);
        }
    }

    // --------------------------------------------------
    // Button appearance
    // --------------------------------------------------

    private void InitializeBackground()
    {
        if (PartyPresenter.IsEditorMode())
        {
            backgroundImage.sprite = playerBackgroundSprite;
            backgroundImage.color = playerBackgroundColor;
            return;
        }
        
        bool isTeacher = partyMember.role == PartyRole.Teacher;
        bool isP1 = partyMember.role == PartyRole.Student &&
                    partyMember.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_ONE;
        bool isP2 = partyMember.role == PartyRole.Student &&
                    partyMember.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_TWO;

        bool isTutorialCoop = TutorialPresenter.GetTutorial()?.isCoop ?? false;

        if (isTeacher)
        {
            backgroundImage.sprite = teacherBackgroundSprite;
            backgroundImage.color = Color.white;
        }
        else
        {
            backgroundImage.sprite = playerBackgroundSprite;
            backgroundImage.color = !isTutorialCoop ? playerBackgroundColor : (isP1 ? p1BackgroundColor : (isP2 ? p2BackgroundColor : playerBackgroundColor));
        }
    }

    private void UpdateButtonColors()
    {
        bool isTutorialCoop = TutorialPresenter.GetTutorial()?.isCoop ?? false;
        bool isTeacher = partyMember.role == PartyRole.Teacher;

        bool isP1 = partyMember.role == PartyRole.Student &&
                    partyMember.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_ONE;

        bool isP2 = partyMember.role == PartyRole.Student &&
                    partyMember.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_TWO;

        SetButtonColor(teacherButton, isTeacher);
        SetButtonColor(playerButton, !isTeacher && !isTutorialCoop);
        SetButtonColor(p1Button, isP1 && isTutorialCoop);
        SetButtonColor(p2Button, isP2 && isTutorialCoop);
    }

    private void SetButtonColor(RoleButton button, bool isActive)
    {
        Color color = isActive ? button.activeColor : inactiveColor;
        button.background.color = color;
    }

    // --------------------------------------------------
    // Button actions
    // --------------------------------------------------

    private void KickMember()
    {
        if (string.IsNullOrEmpty(partyMember?.cachedUserData._id) || !PartyPresenter.IsPartyLeader())
            return;

        var networkPlayer = NetworkClient.localPlayer?.GetComponent<TestPlayer>();

        if (networkPlayer == null)
            return;

        networkPlayer.CmdRemovePlayer(partyMember.cachedUserData._id);
    }

    private void SetTeacher()
    {
        if (!CanChangeMember())
            return;

        PartyNetworkSync.Instance.CmdSetPartyMemberRole(
            partyMember.cachedUserData._id,
            PartyRole.Teacher
        );

        UpdateButtonColors();
        teacherIcon.SetActive(!PartyPresenter.IsPartyLeader());
    }

    private void SetPlayer()
    {
        if (!CanChangeMember())
            return;

        PartyNetworkSync.Instance.CmdSetPartyMemberRole(
            partyMember.cachedUserData._id,
            PartyRole.Student

        );

        UpdateButtonColors();
        teacherIcon.SetActive(false);
    }

    private void SetPlayerOne()
    {
        SetPlayerType(CoopTaskPlayerType.PLAYER_ONE);
    }

    private void SetPlayerTwo()
    {
        SetPlayerType(CoopTaskPlayerType.PLAYER_TWO);
    }

    private void SetPlayerType(CoopTaskPlayerType playerType)
    {
        if (!CanChangeMember())
            return;

        PartyNetworkSync.Instance.CmdSetPlayerType(
            partyMember.cachedUserData._id,
            playerType
        );

        teacherIcon.SetActive(false);
        UpdateButtonColors();
    }

    private bool CanChangeMember()
    {
        if (string.IsNullOrEmpty(partyMember?.cachedUserData._id))
            return false;

        if (!PartyPresenter.IsPartyLeader())
            return false;

        return true;
    }

    // --------------------------------------------------
    // ListView
    // --------------------------------------------------

    public override Task<List<IHViewElement>> GetElements()
    {
        var members = PartyPresenter.GetPartyMembers();

        var elements = members.ConvertAll(
            member => IHPartyMember.CreateFromPartyMemberDto(member) as IHViewElement
        );

        return Task.FromResult(elements);
    }

    private void OnDestroy()
    {
        kickButton.onClick.RemoveListener(KickMember);

        teacherButton.button.onClick.RemoveListener(SetTeacher);
        p1Button.button.onClick.RemoveListener(SetPlayerOne);
        p2Button.button.onClick.RemoveListener(SetPlayerTwo);
    }
}