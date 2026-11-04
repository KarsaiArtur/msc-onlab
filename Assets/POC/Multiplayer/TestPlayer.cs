using Mirror;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit;

public class TestPlayer : NetworkBehaviour
{
    [Header("Rig References")]
    public GameObject localRig;
    public GameObject remoteRig;

    [Header("Local XR Transforms")]
    public Transform xrHead;

    [Header("Remote Visual Transforms")]
    public Transform head;

    [Header("Collider")]
    public Collider playerCollider;

    [SyncVar] private Vector3 syncedHeadPos;
    [SyncVar] private Quaternion syncedHeadRot;
    private static int counter = 0;
    private int count;
    public PlayerPresenter playerPresenter 
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }
    public PartyPresenter partyPresenter 
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public TutorialTaskPresenter tutorialTaskPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    [SerializeField] ActionBasedController leftController;
    [SerializeField] ActionBasedController rightController;

    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

    static Vector3 defaultSpawnPoint = Vector3.zero;
    static GameObject lobbyRig;
    [SyncVar]
    public string playerId;

    public bool isHost;

    void Awake()
    {
        if (lobbyRig == null)
        {
            lobbyRig = GameObject.FindWithTag("LobbyRig");
        }

        transform.position = Vector3.zero;

        if (lobbyRig != null && lobbyRig.gameObject.active)
        {
            var lobbyRigHead = lobbyRig.transform.GetComponentInChildren<Camera>().transform;

            syncedHeadPos = lobbyRigHead.position;
            syncedHeadRot = lobbyRigHead.rotation;

            var oldHands = lobbyRig.GetComponentsInChildren<CustomXRRayInteractor>();
            
            var rightHand = oldHands.FirstOrDefault(hand => hand.tag == "RightController");
            var leftHand = oldHands.FirstOrDefault(hand => hand.tag == "LeftController");

            XRGrabInteractable rightGrabbed =
                rightHand.firstInteractableSelected as XRGrabInteractable;
            XRGrabInteractable leftGrabbed =
                leftHand.firstInteractableSelected as XRGrabInteractable;

            var newHands = transform.GetComponentsInChildren<CustomXRRayInteractor>();
            
            var newRightHand = newHands.FirstOrDefault(hand => hand.tag == "RightController");
            var newLeftHand = newHands.FirstOrDefault(hand => hand.tag == "LeftController");

            if (rightGrabbed != null)
            {
                newRightHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newRightHand,
                    (IXRSelectInteractable)rightGrabbed
                );
            }

            if (leftGrabbed != null)
            {
                newLeftHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newLeftHand,
                    (IXRSelectInteractable)leftGrabbed
                );
            }
            lobbyRig.SetActive(false);
        } else
        {
            syncedHeadPos = defaultSpawnPoint;
            syncedHeadRot = Quaternion.identity;

            var newHands = transform.GetComponentsInChildren<CustomXRRayInteractor>();
            
            var newRightHand = newHands.FirstOrDefault(hand => hand.tag == "RightController");
            var newLeftHand = newHands.FirstOrDefault(hand => hand.tag == "LeftController");

            XRGrabInteractable rightGrabbed =
                newRightHand.firstInteractableSelected as XRGrabInteractable;
            XRGrabInteractable leftGrabbed =
                newLeftHand.firstInteractableSelected as XRGrabInteractable;

            if (selectedGrabInteractableLeft != null)
            {
                newRightHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newRightHand,
                    selectedGrabInteractableLeft
                );
            }

            if (selectedGrabInteractableRight != null)
            {
                newLeftHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newLeftHand,
                    selectedGrabInteractableRight
                );
            }

            selectedGrabInteractableLeft = null;
            selectedGrabInteractableRight = null;
        }

        tutorialPresenter.AddListenerOnTutorialTakeScreenshotRequested(OnTutorialTakeScreenshotRequested);
        tutorialPresenter.AddListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
    }

    void OnDestroy()
    {
        tutorialPresenter.RemoveListenerOnTutorialTakeScreenshotRequested(OnTutorialTakeScreenshotRequested);
        tutorialPresenter.RemoveListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
    }

    public void OnTutorialTakeScreenshotRequested(System.EventArgs args)
    {
        var leftControllerLineVisuals = leftController.GetComponentsInChildren<XRInteractorLineVisual>();
        var rightControllerLineVisuals = rightController.GetComponentsInChildren<XRInteractorLineVisual>();

        foreach (var visual in leftControllerLineVisuals)
        {
            visual.enabled = false;
        }
        foreach (var visual in rightControllerLineVisuals)
        {
            visual.enabled = false;
        }

        leftController.modelParent.gameObject.SetActive(false);
        rightController.modelParent.gameObject.SetActive(false);
    }

    public void OnTutorialScreenshotTaken(System.EventArgs args)
    {
        var leftControllerLineVisuals = leftController.GetComponentsInChildren<XRInteractorLineVisual>();
        var rightControllerLineVisuals = rightController.GetComponentsInChildren<XRInteractorLineVisual>();
        
        foreach (var visual in leftControllerLineVisuals)
        {
            visual.enabled = true;
        }
        foreach (var visual in rightControllerLineVisuals)
        {
            visual.enabled = true;
        }
        leftController.modelParent.gameObject.SetActive(true);
        rightController.modelParent.gameObject.SetActive(true);
    }

    XRGrabInteractable selectedGrabInteractableLeft;
    XRGrabInteractable selectedGrabInteractableRight;
    public void SelectGrabInteractable()
    {
        var newHands = transform.GetComponentsInChildren<CustomXRRayInteractor>();
        
        var newRightHand = newHands.FirstOrDefault(hand => hand.tag == "RightController");
        var newLeftHand = newHands.FirstOrDefault(hand => hand.tag == "LeftController");
        
        selectedGrabInteractableRight = newRightHand.firstInteractableSelected as XRGrabInteractable;
        selectedGrabInteractableLeft = newLeftHand.firstInteractableSelected as XRGrabInteractable;
    }

    public override void OnStartLocalPlayer()
    {
        var player = playerPresenter.GetCurrentPlayer();
        if (!isServer)
        {
            CmdRegisterPlayer(player);
        } else
        {
            if (tutorialPresenter.GetTutorialMode() != TutorialMode.Editor && tutorialPresenter.GetTutorialMode() != TutorialMode.Play)
            {
                partyPresenter.CreateNewParty();
            }

            playerId = player.id;
        }

        LocalPlayer = this;
    }

    [Command]
    void CmdRegisterPlayer(PlayerDto player)
    {
        var dto = PartyMemberDto.CreateFromPlayerDto(player, PartyRole.Student);
        playerId = player.id;

        var players = partyPresenter.GetPartyMembers();
        var partyLeader = partyPresenter.GetPartyLeader();

        foreach (var p in players)
        {
            TargetAddPlayer(connectionToClient, p, p.id == partyLeader);
        }

        RpcAddPlayer(dto);
    }

    [TargetRpc]
    void TargetAddPlayer(NetworkConnection target, PartyMemberDto player, bool isLeader)
    {
        partyPresenter.AddPlayer(player);

        if (isLeader)
        {
            partyPresenter.SetPartyLeader(player.id);
        }
    }

    [ClientRpc]
    void RpcAddPlayer(PartyMemberDto player)
    {
        partyPresenter.AddPlayer(player);
    }
    

    public override void OnStopClient()
    {
        base.OnStopClient();
        /*Debug.Log("OnStopClient called for player: " + playerId);

        if (!isLocalPlayer)
            return;


        partyPresenter.DisbandParty();

        AppInit.Instance.TutorialPresenter.SetTutorialMode(TutorialMode.Hub);

        tutorialTaskPresenter.ClearTutorialTasks();
        ObjectManager.Instance.ClearAllObjects();

        SceneManager.sceneLoaded += OnReturnedToHub;
        SceneManager.LoadScene("TutorialMakerHub");*/
        /*if (lobbyRig != null)
        {
            lobbyRig.SetActive(true);

            var lobbyRigHead = lobbyRig.transform.GetComponentInChildren<Camera>().transform;

            syncedHeadPos = lobbyRigHead.position;
            syncedHeadRot = lobbyRigHead.rotation;

            var oldHands = transform.GetComponentsInChildren<CustomXRRayInteractor>();
            
            var rightHand = oldHands.FirstOrDefault(hand => hand.tag == "RightController");
            var leftHand = oldHands.FirstOrDefault(hand => hand.tag == "LeftController");

            XRGrabInteractable rightGrabbed =
                rightHand.firstInteractableSelected as XRGrabInteractable;
            XRGrabInteractable leftGrabbed =
                leftHand.firstInteractableSelected as XRGrabInteractable;

            var newHands = lobbyRig.GetComponentsInChildren<CustomXRRayInteractor>();
            
            var newRightHand = newHands.FirstOrDefault(hand => hand.tag == "RightController");
            var newLeftHand = newHands.FirstOrDefault(hand => hand.tag == "LeftController");

            if (rightGrabbed != null)
            {
                newRightHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newRightHand,
                    (IXRSelectInteractable)rightGrabbed
                );
            }

            if (leftGrabbed != null)
            {
                newLeftHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newLeftHand,
                    (IXRSelectInteractable)leftGrabbed
                );
            }
        }*/
    }

    [Command]
    public async void CmdRemovePlayer(string targetPlayerId)
    {
        var players = FindObjectsOfType<TestPlayer>();

        foreach (var player in players)
        {
            if (player.playerId == targetPlayerId)
            {
                partyPresenter.RemovePlayer(targetPlayerId);

                RpcRemovePlayer(targetPlayerId);

                await Task.Delay(100);

                player.connectionToClient?.Disconnect();

                break;
            }
        }
    }

    [ClientRpc]
    void RpcRemovePlayer(string playerId)
    {
        Debug.Log("RPC Remove Player: " + playerId);
        partyPresenter.RemovePlayer(playerId);
    }

    public static TestPlayer LocalPlayer;

    public void CreateObject(string prefabName)
    {
        Vector3 camPos = gameObject.GetComponentInChildren<Camera>().transform.position;
        Vector3 camDir = gameObject.GetComponentInChildren<Camera>().transform.forward;
        Vector3 pos = camPos + camDir;

        TutorialObjectNetworkSync.Instance.CmdCreateObject
        (
            pos + new Vector3(0, -0.5f, 0),
            Quaternion.identity.eulerAngles,
            Vector3.one,
            new Vector3(0.25f, 0.25f, 0.25f),
            prefabName,
            false,
            false,
            CoopTaskPlayerType.NONE,
            false,
            true,
            false,
            false,
            prefabName
        );
    }

    public void CreateCustomObject(string name, Vector3Data scale, string id)
    {
        Vector3 camPos = gameObject.GetComponentInChildren<Camera>().transform.position;
        Vector3 camDir = gameObject.GetComponentInChildren<Camera>().transform.forward;
        Vector3 pos = camPos + camDir;

        ObjectManager.Instance.CmdCreateCustomObject(name, scale, id, pos + new Vector3(0, -0.5f, 0));
    }

    void Start()
    {
        if (isLocalPlayer)
        {
            localRig.SetActive(true);
            remoteRig.SetActive(false);
        }
        else
        {
            localRig.SetActive(false);
            remoteRig.SetActive(true);
        }
        counter++;
        count = counter;
    }

    void LateUpdate()
    {
        if (isLocalPlayer)
        {
            if (isServer)
            {
                syncedHeadPos = xrHead.position;
                syncedHeadRot = xrHead.rotation;
            }
            else
            {
                CmdUpdateHead(xrHead.position, xrHead.rotation);
            }

            playerCollider.transform.position = syncedHeadPos;
        }
        else
        {
            head.position = syncedHeadPos;
            head.rotation = Quaternion.Euler(head.rotation.eulerAngles.x, syncedHeadRot.eulerAngles.y, head.rotation.eulerAngles.z);
            playerCollider.transform.position = syncedHeadPos;
        }
    }

    [Command]
    void CmdUpdateHead(Vector3 pos, Quaternion rot)
    {
        syncedHeadPos = pos;
        syncedHeadRot = rot;
    }
}