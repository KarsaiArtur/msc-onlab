using Mirror;
using UnityEngine;

public class PartyNetworkSync : NetworkBehaviour
{
    public static PartyNetworkSync Instance;
    PartyPresenter presenter;
    public static bool suppressNetworkEvents = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        presenter = AppInit.Instance.PartyPresenter;
    }


    [Command(requiresAuthority = false)]
    public void CmdSetPartyMemberRole(string playerId, PartyRole role)
    {
        RpcSetPartyMemberRole(playerId, role);
    }

    [ClientRpc]
    void RpcSetPartyMemberRole(string playerId, PartyRole role)
    {

        presenter.SetRole(playerId, role);
    }

    [ClientRpc]
    public void RpcRemovePlayer(string playerId)
    {

        AppInit.Instance
            .PartyPresenter
            .RemovePlayer(playerId);
    }
}