using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class MyNetworkManager : NetworkManager
{
    [SerializeField] List<GameObject> networkSyncPrefabs;

    public override void OnStartServer()
    {
        base.OnStartServer();

        foreach (var prefab in networkSyncPrefabs)
        {
            GameObject obj = Instantiate(prefab);
            NetworkServer.Spawn(obj);
        }
    }
    
    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        var player = conn.identity.GetComponent<TestPlayer>();

        if (player != null)
        {
            string playerId = player.playerId;

            AppInit.Instance.PartyPresenter.RemovePlayer(playerId);

            PartyNetworkSync.Instance.RpcRemovePlayer(playerId);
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