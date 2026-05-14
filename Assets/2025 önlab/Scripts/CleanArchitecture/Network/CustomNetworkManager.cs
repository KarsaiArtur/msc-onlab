using Mirror;
using UnityEngine;

public class MyNetworkManager : NetworkManager
{
    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        var player = conn.identity.GetComponent<TestPlayer>();

        if (player != null)
        {
            string playerId = player.playerId;

            Debug.Log("Disconnect player: " + playerId);

            AppInit.Instance
                .PartyPresenter
                .RemovePlayer(playerId);

            NetworkSync.Instance
                .RpcRemovePlayer(playerId);
        }

        base.OnServerDisconnect(conn);
    }

    public override void OnStopServer()
    {
        base.OnStopServer();

        AppInit.Instance
            .PartyPresenter
            .DisbandParty();
    }
}