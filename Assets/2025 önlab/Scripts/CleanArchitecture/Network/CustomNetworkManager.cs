using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        if (conn.identity == null)
        {
            base.OnServerDisconnect(conn);
            return;
        }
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

    public override void OnStopHost()
    {
        foreach (var ni in FindObjectsOfType<NetworkIdentity>(true))
        {
            ni.gameObject.SetActive(true);
        }

        base.OnStopHost();
    }

    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();

        SceneManager.sceneLoaded += OnReturnedToHub;
        SceneManager.LoadScene("TutorialMakerHub");
    }

    private void OnReturnedToHub(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "TutorialMakerHub")
            return;
        AppInit.Instance.PartyPresenter.DisbandParty();
        AppInit.Instance.TutorialPresenter.SetTutorialMode(TutorialMode.Hub);
        AppInit.Instance.TutorialTaskPresenter.ClearTutorialTasks();
        ObjectManager.Instance.ClearAllObjects();

        SceneManager.sceneLoaded -= OnReturnedToHub;

        foreach (var ni in FindObjectsOfType<NetworkIdentity>(true))
        {
            ni.gameObject.SetActive(true);
        }
    }
}