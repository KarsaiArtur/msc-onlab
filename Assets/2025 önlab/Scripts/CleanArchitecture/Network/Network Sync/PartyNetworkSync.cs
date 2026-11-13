using Mirror;

public class PartyNetworkSync : NetworkBehaviour
{
    public static PartyNetworkSync Instance;
    PartyPresenter presenter;
    public static bool suppressNetworkEvents = false;

    public override void OnStartClient()
    {
        base.OnStartClient();
        Instance = this;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        Instance = this;
    }

    void Start()
    {
        presenter = AppInit.Instance.PartyPresenter;
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdSetPartyMemberRole(string playerId, PartyRole role)
    {
        RpcSetPartyMemberRole(playerId, role);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        RpcSetPlayerType(playerId, playerType);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTutorialMode()
    {
        RpcToggleTutorialMode();
    }

    [Command(requiresAuthority = false)]
    public void CmdTogglePrivateLobby()
    {
        RpcTogglePrivateLobby();
    }

    //ClientRpcs
    [ClientRpc]
    void RpcSetPartyMemberRole(string playerId, PartyRole role)
    {
        presenter.SetRole(playerId, role);
    }

    [ClientRpc]
    void RpcSetPlayerType(string playerId, CoopTaskPlayerType playerType)
    {
        presenter.SetPlayerType(playerId, playerType);
    }

    [ClientRpc]
    public void RpcRemovePlayer(string playerId)
    {
        presenter.RemovePlayer(playerId);
    }

    [ClientRpc]
    public void RpcToggleTutorialMode()
    {
        presenter.ToggleTutorialMode();
    }

    [ClientRpc]
    public void RpcTogglePrivateLobby()
    {
        presenter.TogglePrivateLobby();
    }
}