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

        StartCoroutine(ResetXROrigin());
    }

    private IEnumerator ResetXROrigin()
    {
        yield return null;
        var xRRig = GameObject.FindGameObjectWithTag("LobbyRig");
        var mainCameraPos = xRRig.GetComponentInChildren<Camera>().transform.position;
        var newPos = Vector3.zero - mainCameraPos + Vector3.zero;
        xRRig.transform.position = new Vector3(newPos.x, 0, newPos.z);

        var leftControllerParent = GameObject.FindGameObjectWithTag("LeftControllerRoot").transform.parent;
        var rightControllerParent = GameObject.FindGameObjectWithTag("RightControllerRoot").transform.parent;

        if (tutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            leftControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(true);
            rightControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(true);
        }
        else
        {
            leftControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(false);
            rightControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(false);
        }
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
        Debug.Log("Loaded Clients: " + loadedClients + " / Party Members: " + partyMembers.Count);

        if (loadedClients == partyMembers.Count)
        {
            await WaitForMirrorReady();

            TutorialNetworkSync.RpcResetXROrigin();

            var selectedTutorial = TutorialEditorManager.Instance.Presenter.GetTutorial();
            TutorialNetworkSync.Instance.ChangeTutorialMode(mode);
            TutorialNetworkSync.Instance.LoadTutorial(selectedTutorial.id);

            if (mode == TutorialMode.Play)
            {
                TutorialNetworkSync.CmdChangeActiveTask();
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