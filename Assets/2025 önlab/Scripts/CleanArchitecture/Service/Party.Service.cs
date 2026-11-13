using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class PartyService : IPartyService
{
    private readonly Repository<PartyMemberDto> _partyMembersRepository;
    private readonly IHttpClientService _httpService;
    private string _partyLeaderId;
    private string _partyCode;
    private string _startedTutorialId;
    private string _enteredPartyCode;private string _searchText = "";
    private bool _isEditorMode = false;
    private bool _isPrivateLobby = true;

    public PartyService(Repository<PartyMemberDto> repository, IHttpClientService httpService)
    {
        _partyMembersRepository = repository;
        _httpService = httpService;
    }

    public void SetPartyState(string partyLeaderId, string partyCode, string startedTutorialId, bool isEditorMode, bool isPrivateLobby)
    {
        _partyLeaderId = partyLeaderId;
        _partyCode = partyCode;
        _startedTutorialId = startedTutorialId;
        _isEditorMode = isEditorMode;
        _isPrivateLobby = isPrivateLobby;
    }

    public void SetSearchText(string searchText)
    {
        _searchText = searchText ?? "";
    }

    public void ClearSearchText()
    {
        _searchText = "";
    }

    public void CreateNewParty(PartyMemberDto playerData, string startedTutorialId)
    {
        _partyLeaderId = playerData.id;
        _partyCode = PartyCodeUtility.Encode(Variables.PublicId);
        Debug.Log($"New party created with code: {_partyCode}");
        _isEditorMode = false;
        _isPrivateLobby = true;
        _startedTutorialId = startedTutorialId;
        _partyMembersRepository.AddItem(playerData);
    }

    public void RemovePlayer(string playerId)
    {
        _partyMembersRepository.DeleteItemById(playerId);
    }

    public void DisbandParty()
    {
        _isEditorMode = false;
        _isPrivateLobby = true;
        _partyCode = null;
        _partyLeaderId = null;
        _startedTutorialId = null;
        _partyMembersRepository.ClearItems();
    }

    public void AddPlayer(PartyMemberDto playerData)
    {
        var playerExists = _partyMembersRepository.GetItems().Any(x => x.id == playerData.id);
        if(!playerExists)
        {
            _partyMembersRepository.AddItem(playerData);
        }
    }

    public List<PartyMemberDto> GetPartyMembers()
    {
        return _partyMembersRepository.GetItems();
    }

    public bool IsPartyLeader(string playerId)
    {
        return _partyLeaderId == playerId;
    }

    public bool IsPartyActive()
    {
        return !string.IsNullOrEmpty(_partyLeaderId);
    }

    public void SetPartyLeader(string playerId)
    {
        _partyLeaderId = playerId;
    }

    public string GetPartyLeader()
    {
        return _partyLeaderId;
    }

    public void SetRole(string playerId, PartyRole role)
    {
        var player = _partyMembersRepository.GetItems().FirstOrDefault(x => x.id == playerId);
        if (player != null)
        {
            player.role = role;
            _partyMembersRepository.UpdateItem(player);
        }
    }

    public void SetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        var player = _partyMembersRepository.GetItems().FirstOrDefault(x => x.id == playerId);
        if (player != null)
        {
            player.role = PartyRole.Student;
            player.coopTaskPlayerType = playerType;
            _partyMembersRepository.UpdateItem(player);
        }
    }

    public string GetPartyCode()
    {
        return _partyCode;
    }

    public string GetStartedTutorialId()
    {
        return _startedTutorialId;
    }

    public void SetEnteredPartyCode(string partyCode)
    {
        _enteredPartyCode = partyCode;
    }

    public string GetEnteredPartyCode()
    {
        return _enteredPartyCode;
    }

    public async Task<List<PartyInviteDto>> GetPartyInvites()
    {
        return await _httpService.GetPartyInvites();
    }

    public async Task<List<FriendForInviteDto>> GetFriendsForInvite()
    {
        var friends = await _httpService.GetFriendsForInvite(_partyCode, _startedTutorialId, _searchText);

        foreach (var friend in friends)
        {
            if (_partyMembersRepository.GetItems().Any(x => x.id == friend.user._id))
            {
                friend.inviteSent = true;
            }
        }

        return friends;
    }

    public async Task SendPartyInvite(string inviteeId, string partyCode, string tutorialId)
    {
        await _httpService.SendPartyInvite(new SendPartyInviteRequest
        {
            inviteeId = inviteeId,
            partyCode = partyCode,
            tutorialId = tutorialId
        });
    }

    public async Task AcceptPartyInvite(string partyInviteId)
    {
        await _httpService.AcceptPartyInvite(partyInviteId);
    }

    public async Task RejectPartyInvite(string partyInviteId)
    {
        await _httpService.RejectPartyInvite(partyInviteId);
    }

    public bool ToggleTutorialMode()
    {
        _isEditorMode = !_isEditorMode;
        return _isEditorMode;
    }

    public void SetTutorialMode(bool isEditorMode)
    {
        _isEditorMode = isEditorMode;
    }

    public bool IsEditorMode()
    {
        return _isEditorMode;
    }

    public bool TogglePrivateLobby()
    {
        _isPrivateLobby = !_isPrivateLobby;
        return _isPrivateLobby;
    }

    public void SetPrivateLobby(bool isPrivateLobby)
    {
        _isPrivateLobby = isPrivateLobby;
    }

    public bool IsPrivateLobby()
    {
        return _isPrivateLobby;
    }
}