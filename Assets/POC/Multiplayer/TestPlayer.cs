using Mirror;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using System.Collections.Generic;
using System;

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

    [Header("Avatar Colors")]
    [SerializeField] private Renderer[] primaryRenderers;
    [SerializeField] private Renderer[] secondaryRenderers;
    [SerializeField] private Renderer[] dualMaterialRenderers;
    [SerializeField] private Renderer[] tripleMaterialRenderers;
    [SerializeField] private Renderer[] tripleSecondaryMaterialRenderers;
    private MaterialPropertyBlock propertyBlock;

    [SyncVar(hook = nameof(OnPrimaryColorChanged))]
    private AvatarColorType syncedPrimaryColor = AvatarColorType.BLACK;

    [SyncVar(hook = nameof(OnSecondaryColorChanged))]
    private AvatarColorType syncedSecondaryColor = AvatarColorType.DARK_GRAY;
    private static readonly int BaseColorId = Shader.PropertyToID("baseColorFactor");
    [SyncVar] private Vector3 syncedHeadPos;
    [SyncVar] private Quaternion syncedHeadRot;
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
        propertyBlock = new MaterialPropertyBlock();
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

    public static void RefreshAllRemoteRigVisibility()
    {
        foreach (var player in FindObjectsOfType<TestPlayer>())
        {
            player.UpdateRemoteRigVisibility();
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        ApplyPlayerColors();
    }

    private void OnPrimaryColorChanged(
        AvatarColorType oldColor,
        AvatarColorType newColor)
    {
        ApplyPlayerColors();
    }

    private void OnSecondaryColorChanged(
        AvatarColorType oldColor,
        AvatarColorType newColor)
    {
        ApplyPlayerColors();
    }

    private void ApplyPlayerColors()
    {
        if (AvatarHelper.Instance == null)
            return;


        Color primaryColor = AvatarHelper.Instance.GetColor(syncedPrimaryColor);
        Color secondaryColor = AvatarHelper.Instance.GetColor(syncedSecondaryColor);

        SetRenderersColor(primaryRenderers, 0, primaryColor);
        SetRenderersColor(secondaryRenderers, 0, secondaryColor);

        SetRenderersColor(dualMaterialRenderers, 1, primaryColor);
        SetRenderersColor(dualMaterialRenderers, 0, secondaryColor);

        SetRenderersColor(tripleMaterialRenderers, 0, secondaryColor);
        SetRenderersColor(tripleMaterialRenderers, 1, primaryColor);
        SetRenderersColor(tripleMaterialRenderers, 2, primaryColor);
        
        SetRenderersColor(tripleSecondaryMaterialRenderers, 0, secondaryColor);
        SetRenderersColor(tripleSecondaryMaterialRenderers, 1, secondaryColor);
        SetRenderersColor(tripleSecondaryMaterialRenderers, 2, secondaryColor);
    }

    private void SetRenderersColor(
        Renderer[] renderers,
        int materialIndex,
        Color color)
    {
        if (renderers == null)
            return;

        foreach (var renderer in renderers)
        {
            if (renderer == null)
                continue;

            var materials = renderer.sharedMaterials;

            if (materialIndex < 0 || materialIndex >= materials.Length)
                continue;

            var material = materials[materialIndex];

            if (material == null || !material.HasProperty(BaseColorId))
                continue;

            renderer.GetPropertyBlock(propertyBlock, materialIndex);

            propertyBlock.SetColor(BaseColorId, color);

            renderer.SetPropertyBlock(propertyBlock, materialIndex);
        }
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

    private void UpdateRemoteRigVisibility()
    {
        if (remoteRig == null)
            return;

        if (isLocalPlayer)
        {
            remoteRig.SetActive(false);
            return;
        }

        if (string.IsNullOrEmpty(playerId))
        {
            remoteRig.SetActive(false);
            return;
        }

        var partyMember = partyPresenter.GetPartyMembers()
            .FirstOrDefault(x => x.id == playerId);

        if (partyMember == null)
        {
            remoteRig.SetActive(false);
            return;
        }

        bool isTeacherInPlayMode =
            tutorialPresenter.GetTutorialMode() == TutorialMode.Play &&
            partyMember.role == PartyRole.Teacher;

        remoteRig.SetActive(!isTeacherInPlayMode);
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
            SetPlayerColors(player.primaryColor, player.secondaryColor);
        }

        LocalPlayer = this;
    }

    private const int TutorialPreviewChunkSize = 8 * 1024;
    private int _nextPreviewTransferId;
    private readonly Dictionary<int, byte[][]> _previewChunks = new();
    private readonly Dictionary<int, int> _receivedChunks = new();

    [Server]
    private void SetPlayerColors(AvatarColorType primaryColor, AvatarColorType secondaryColor)
    {
        syncedPrimaryColor = primaryColor;
        syncedSecondaryColor = secondaryColor;
    }

    [Command]
    void CmdRegisterPlayer(PlayerDto player)
    {
        SetPlayerColors(player.primaryColor, player.secondaryColor);
        var dto = PartyMemberDto.CreateFromPlayerDto(player, PartyRole.Student);
        playerId = player.id;

        // A meglévő játékosokat még az új hozzáadása előtt lekérjük.
        var players = partyPresenter.GetPartyMembers().ToList();

        bool isNewMember = !players.Any(x => x.id == dto.id);

        // A szerver saját állapotát is frissítjük.
        if (isNewMember)
        {
            partyPresenter.AddPlayer(dto);
        }

        var tutorial = tutorialPresenter.GetTutorial();
        var previewImage = tutorial != null
            ? tutorialPresenter.GetTutorialPreviewImage()
            : null;

        TargetSetTutorial(connectionToClient, tutorial);

        if (previewImage != null && previewImage.Length > 0)
        {
            int transferId = ++_nextPreviewTransferId;

            StartCoroutine(SendTutorialPreview(
                connectionToClient,
                transferId,
                previewImage
            ));
        }

        TargetSetPartyState(
            connectionToClient,
            partyPresenter.GetPartyLeader(),
            partyPresenter.GetPartyCode(),
            partyPresenter.GetStartedTutorialId(),
            partyPresenter.IsEditorMode(),
            partyPresenter.IsPrivateLobby()
        );

        // A csatlakozó megkapja a korábban bent lévő játékosokat.
        foreach (var p in players)
        {
            TargetAddPlayer(connectionToClient, p);
        }

        if (isNewMember)
        {
            // A saját DTO-ját külön TargetRpc-ben kapja meg.
            TargetAddPlayer(connectionToClient, dto);

            // A többi kliens is megkapja az új játékost.
            RpcAddPlayer(dto);
        }
    }

    [TargetRpc]
    void TargetSetTutorial(NetworkConnection target, TutorialDto tutorial)
    {
        tutorialPresenter.SetTutorial(tutorial);
    }

    private IEnumerator SendTutorialPreview(
        NetworkConnectionToClient target,
        int transferId,
        byte[] imageBytes)
    {
        int totalChunks = Mathf.CeilToInt(
            (float)imageBytes.Length / TutorialPreviewChunkSize
        );

        for (int i = 0; i < totalChunks; i++)
        {
            if (target == null)
                yield break;

            int offset = i * TutorialPreviewChunkSize;
            int length = Math.Min(
                TutorialPreviewChunkSize,
                imageBytes.Length - offset
            );

            byte[] chunk = new byte[length];

            Buffer.BlockCopy(
                imageBytes,
                offset,
                chunk,
                0,
                length
            );

            TargetReceiveTutorialPreview(
                target,
                transferId,
                i,
                totalChunks,
                chunk
            );
            yield return null;
        }
    }

    [TargetRpc]
    void TargetReceiveTutorialPreview(
        NetworkConnection target,
        int transferId,
        int chunkIndex,
        int totalChunks,
        byte[] chunk)
    {
        if (chunk == null || totalChunks <= 0 ||
            chunkIndex < 0 || chunkIndex >= totalChunks)
            return;

        if (!_previewChunks.ContainsKey(transferId))
        {
            _previewChunks[transferId] = new byte[totalChunks][];
            _receivedChunks[transferId] = 0;
        }

        var chunks = _previewChunks[transferId];

        if (chunks.Length != totalChunks || chunks[chunkIndex] != null)
            return;

        chunks[chunkIndex] = chunk;
        _receivedChunks[transferId]++;

        if (_receivedChunks[transferId] != totalChunks)
            return;

        int totalLength = 0;

        foreach (var currentChunk in chunks)
        {
            totalLength += currentChunk.Length;
        }

        byte[] imageBytes = new byte[totalLength];
        int offset = 0;

        foreach (var currentChunk in chunks)
        {
            Buffer.BlockCopy(
                currentChunk,
                0,
                imageBytes,
                offset,
                currentChunk.Length
            );

            offset += currentChunk.Length;
        }

        _previewChunks.Remove(transferId);
        _receivedChunks.Remove(transferId);

        tutorialPresenter.SetPreviewImage(imageBytes);
    }

    [TargetRpc]
    void TargetSetPartyState(NetworkConnection target, string partyLeaderId, string partyCode, string startedTutorialId, bool isEditorMode, bool isPrivateLobby)
    {
        partyPresenter.SetPartyState(
            partyLeaderId,
            partyCode,
            startedTutorialId,
            isEditorMode,
            isPrivateLobby
        );
    }

    [TargetRpc]
    void TargetAddPlayer(NetworkConnection target, PartyMemberDto player)
    {
        partyPresenter.AddPlayer(player);
    }

    [ClientRpc(includeOwner = false)]
    void RpcAddPlayer(PartyMemberDto player)
    {
        if (isServer)
            return;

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

        //TEST
        if (isLocalPlayer && localRig != null)
        {
            leftRayInteractor = localRig
                .GetComponentsInChildren<CustomXRRayInteractor>(true)
                .FirstOrDefault(hand => hand.tag == "LeftController");

            if (leftRayInteractor == null)
            {
                Debug.LogError("Left CustomXRRayInteractor not found!");
            }
        }
    }

    private bool CanPlacePing()
    {
        if (tutorialPresenter.GetTutorialMode() != TutorialMode.Play)
            return false;

        if (tutorialPresenter.IsPingModeActive() == false)
            return false;

        var partyMember = partyPresenter.GetPartyMembers()
            .FirstOrDefault(x => x.id == playerId);

        return partyMember != null && partyMember.role == PartyRole.Teacher;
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

    [Header("Ping System")]
    [SerializeField] private GameObject pingPrefab;
    [SerializeField] private float pingSurfaceOffset = 0.01f;
    private CustomXRRayInteractor leftRayInteractor;

    [Command]
    private void CmdPlacePing(
        PingType type,
        Vector3 position,
        Vector3 surfaceNormal)
    {
        if (!CanPlacePing())
            return;

        if (pingPrefab == null)
        {
            Debug.LogError("Ping prefab is not assigned!");
            return;
        }

        Vector3 normal = surfaceNormal.normalized;

        GameObject pingObject = Instantiate(
            pingPrefab,
            position,
            Quaternion.identity
        );

        PingPrefab ping = pingObject.GetComponent<PingPrefab>();

        if (ping == null)
        {
            Debug.LogError("Ping prefab is missing PingPrefab component!");
            Destroy(pingObject);
            return;
        }

        ping.Initialize(type, normal, netId);

        PingPrefab.ReplaceCurrent(netId, ping);

        NetworkServer.Spawn(pingObject);
    }

    private void Update()
    {
        if (!isLocalPlayer)
            return;

        if (!CanPlacePing())
            return;

        if (leftController == null || leftRayInteractor == null)
            return;

        var triggerAction = leftController.activateAction.action;

        if (triggerAction == null || !triggerAction.WasPressedThisFrame())
            return;

        if (!leftRayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
            return;

    PingType selectedPingType = tutorialPresenter.GetPingType();    

        CmdPlacePing(
            selectedPingType,
            hit.point,
            hit.normal
        );
    }
}