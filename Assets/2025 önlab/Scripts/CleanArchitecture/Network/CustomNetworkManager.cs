using Mirror;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MyNetworkManager : NetworkManager
{
    [SerializeField] List<GameObject> networkSyncPrefabs;
    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public PartyPresenter partyPresenter
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public TutorialNetworkSync TutorialNetworkSync
    {
        get
        {
            return TutorialNetworkSync.Instance;
        }
    }
    public TutorialTimeNetworkSync TutorialTimerNetworkSync
    {
        get
        {
            return TutorialTimeNetworkSync.Instance;
        }
    }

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

        tutorialPresenter.ChangeSpawnPosition(Vector3.zero, true, false);
    }

    public override void OnServerSceneChanged(string sceneName)
    {
        base.OnServerSceneChanged(sceneName);

        tutorialPresenter.ClearLoadedClientCount();
    }
    public override void OnServerReady(NetworkConnectionToClient conn)
    {
        base.OnServerReady(conn);
        CheckAllClientsReady();
    }

    async Task CheckAllClientsReady()
    {
        var mode = tutorialPresenter.GetTutorialMode();
        if (mode == TutorialMode.Hub)
        {
            return;
        }

        tutorialPresenter.IncrementLoadedClientCount();
        var partyMembers = partyPresenter.GetPartyMembers();
        var loadedClients = tutorialPresenter.GetLoadedClientCount();

        if (loadedClients == partyMembers.Count)
        {
            await WaitForMirrorReady();

            TutorialNetworkSync.RpcResetXROrigin();

            var selectedTutorial = tutorialPresenter.GetTutorial();
            TutorialNetworkSync.Instance.ChangeTutorialMode(mode);
            TutorialNetworkSync.Instance.RpcRefreshRemoteRigVisibility();
            TutorialNetworkSync.Instance.LoadTutorial(selectedTutorial.id);
            TutorialNetworkSync.ChangeTutorialMode(mode);
            TutorialNetworkSync.RpcRefreshRemoteRigVisibility();
            TutorialNetworkSync.LoadTutorial(selectedTutorial.id);

            if (mode == TutorialMode.Play)
            {
                TutorialNetworkSync.CmdPrepareTutorialGuide();

                TutorialNetworkSync.CmdChangeActiveTask(null);

                List<string> playerIds = new List<string>();
                foreach (var member in partyMembers)
                {
                    playerIds.Add(member.id);
                }
                TutorialTimerNetworkSync.CmdStartTimer(new TutorialTimeDto(MongoIdGenerator.Generate(), selectedTutorial.id, playerIds, 0, new List<TaskTimeDto>(), 0), selectedTutorial.isCoop);
            }
        }
    }

    private async Task WaitForMirrorReady()
    {
        while
        (
            !NetworkClient.ready ||
            NetworkClient.localPlayer == null ||
            TutorialNetworkSync.Instance == null ||
            Camera.main == null
        )
        {
            await Task.Yield();
        }

        await Task.Yield();
    }
}