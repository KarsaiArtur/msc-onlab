using Mirror;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Linq;
using System.Threading.Tasks;

public class TestPlayer : NetworkBehaviour
{
    [Header("Rig References")]
    public GameObject localRig;
    public GameObject remoteRig;

    [Header("Local XR Transforms")]
    public Transform xrHead;

    [Header("Remote Visual Transforms")]
    public Transform head;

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

    static Vector3 defaultSpawnPoint = Vector3.zero;
    static GameObject lobbyRig;
    [SyncVar]
    public string playerId;

    void Awake()
    {
        lobbyRig ??= GameObject.FindWithTag("LobbyRig");

        transform.position = Vector3.zero;
        
        Debug.Log("LobbyRig: " + lobbyRig);
        if (lobbyRig != null)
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

            var currentlyGrabbedInfoHub = InfoHub.currentlyGrabbedInfoHub;
            var selectedInfoHub = currentlyGrabbedInfoHub.Item1;
            var selectedHand = currentlyGrabbedInfoHub.Item2;
            Debug.Log("Selected Hand: " + selectedInfoHub);
            Debug.Log("Selected Hand: " + selectedHand);

            if (selectedHand.CompareTo("RightController") == 0 && selectedInfoHub != null)
            {
                newRightHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newRightHand,
                    (IXRSelectInteractable)selectedInfoHub.xRGrabInteractable
                );
            }

            if (selectedHand.CompareTo("LeftController") == 0 && selectedInfoHub != null)
            {
                newLeftHand.interactionManager.SelectEnter(
                    (IXRSelectInteractor)newLeftHand,
                    (IXRSelectInteractable)selectedInfoHub.xRGrabInteractable
                );
            }

            InfoHub.wasInfoHubGrabbed = false;
        }
    }

    public override void OnStartLocalPlayer()
    {
        if (!isServer)
        {
            var player = playerPresenter.GetCurrentPlayer();

            CmdRegisterPlayer(player);
        } else
        {
            partyPresenter.CreateNewParty();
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

        if (!isLocalPlayer)
            return;

        partyPresenter.DisbandParty();

        if (lobbyRig != null)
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
        }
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
            prefabName,
            pos + new Vector3(0, -0.5f, 0),
            Quaternion.identity.eulerAngles,
            Vector3.one,
            Vector3.zero,
            prefabName,
            false,
            false,
            false,
            false
        );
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
        }
        else
        {
            head.position = syncedHeadPos;
            head.rotation = Quaternion.Euler(head.rotation.eulerAngles.x, syncedHeadRot.eulerAngles.y, head.rotation.eulerAngles.z);
        }
    }

    [Command]
    void CmdUpdateHead(Vector3 pos, Quaternion rot)
    {
        syncedHeadPos = pos;
        syncedHeadRot = rot;
    }
}