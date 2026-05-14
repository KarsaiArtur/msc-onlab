using Mirror;
using UnityEngine;

public class NetworkSync : NetworkBehaviour
{
    public static NetworkSync Instance;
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
        Debug.Log("RPC Set Role: " + playerId + " to " + role);

        presenter.SetRole(playerId, role);
    }

    [ClientRpc]
    public void RpcRemovePlayer(string playerId)
    {
        Debug.Log("RPC Remove Player: " + playerId);

        AppInit.Instance
            .PartyPresenter
            .RemovePlayer(playerId);
    }
}