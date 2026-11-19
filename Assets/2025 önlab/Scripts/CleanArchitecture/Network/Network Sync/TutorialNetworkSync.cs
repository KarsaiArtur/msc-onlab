using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviewBatchBuffer
{
    public byte[][] Chunks;
    public int ReceivedCount;
    public int TotalBytes;
    public float LastUpdatedAt;
    public bool ApplyAsScreenshot;

    public PreviewBatchBuffer(int chunkCount, bool applyAsScreenshot)
    {
        Chunks = new byte[chunkCount][];
        ApplyAsScreenshot = applyAsScreenshot;
        LastUpdatedAt = Time.time;
    }
}

public class TutorialNetworkSync : NetworkBehaviour
{
    private const int PreviewChunkSize = 8 * 1024;
    private const int MaxPreviewSize = 8 * 1024 * 1024;
    private const int MaxPreviewChunkCount = MaxPreviewSize / PreviewChunkSize;
    private readonly Dictionary<string, PreviewBatchBuffer> previewBatchBuffers = new();
    public static TutorialNetworkSync Instance;
    TutorialPresenter tutorialPresenter;
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
    TutorialTaskPresenter tutorialTaskPresenter;
    TutorialTimePresenter tutorialTimePresenter;

    public static bool suppressNetworkEvents = false;

    public override void OnStartClient()
    {
        base.OnStartClient();

        Instance = this;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        Instance = this;
    }

    void Start()
    {
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;
        tutorialTimePresenter = AppInit.Instance.TutorialTimePresenter;

        tutorialPresenter.AddListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.AddListenerOnTutorialModeChanged(OnTutorialModeChanged);
        tutorialPresenter.AddListenerOnSpawnPointChanged(OnSpawnPointChanged);
        tutorialPresenter.AddListenerOnIsCoopChanged(OnIsCoopChanged);
        tutorialPresenter.AddListenerOnIsFinalizedChanged(OnIsFinalizedChanged);
        tutorialPresenter.AddListenerOnTutorialGuidePrepared(OnTutorialGuidePrepared);
        tutorialPresenter.AddListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
        tutorialPresenter.AddListenerOnTutorialScreenshotDeleted(OnTutorialScreenshotDeleted);
        tutorialPresenter.AddListenerOnTutorialTitleChanged(OnTutorialTitleChanged);
        tutorialPresenter.AddListenerOnTutorialDescriptionChanged(OnTutorialDescriptionChanged);
        tutorialTaskPresenter.AddListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        tutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
        targetAreaPresenter.AddListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        targetAreaPresenter.AddListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
    }

    public void LoadTutorial(string tutorialId)
    {
        tutorialPresenter.LoadTutorial(tutorialId);
    }

    public void ChangeTutorialMode(TutorialMode mode)
    {
        tutorialPresenter.SetTutorialMode(mode);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdChangeObjectsInside(string targetAreaId, int number, string objectTag, string objectId, TutorialObjectDto tutorialObjectData, string taskId)
    {
        targetAreaPresenter.ChangeObjectsInside(targetAreaId, number, objectTag, objectId, tutorialObjectData, taskId);
    }

    [Command(requiresAuthority = false)]
    public void CmdCheckTaskCompletion(string taskId, int objectsInside)
    {
        tutorialTaskPresenter.CheckTaskCompletion(taskId, objectsInside);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetActiveTargetAreas(List<string> taskIds)
    {
        RpcSetActiveTargetAreas(taskIds);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdChangeActiveTask(string taskId)
    {
        var task = tutorialTaskPresenter.GetTutorialTaskById(taskId);
        tutorialTimePresenter.SaveTaskTime(taskId, task == null ? CoopTaskPlayerType.PLAYER_ONE : task.taskPlayerType);
        tutorialTaskPresenter.ChangeActiveTask(taskId);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetSpawnPoint(Vector3 spawnPoint)
    {
        tutorialPresenter.SetSpawnPoint(new Vector3Data(spawnPoint));
    }
    
    [Command(requiresAuthority = false)]
    public void CmdToggleIsCoop()
    {
        tutorialPresenter.ToggleIsCoop();
    }
    
    [Command(requiresAuthority = false)]
    public void CmdToggleIsFinalized()
    {
        tutorialPresenter.ToggleIsFinalized();
    }
    
    [Command(requiresAuthority = false)]
    public void CmdPrepareTutorialGuide()
    {
        tutorialPresenter.PrepareTutorialGuide();
    }
    
    [Command(requiresAuthority = false)]
    public void CmdDeleteScreenshot()
    {
        tutorialPresenter.DeleteTutorialScreenshot();
    }


    [Command(requiresAuthority = false)]
    public void CmdSetTutorialTitle(string value)
    {
        tutorialPresenter.SetTutorialTitle(value);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTutorialDescription(string value)
    {
        tutorialPresenter.SetTutorialDescription(value);
    }

    //ClientRpcs
    [ClientRpc]
    public void RpcTutorialLoaded(TutorialDto tutorial, List<TutorialObjectDto> tutorialObjects, List<TargetAreaDto> targetAreas, List<TutorialTaskDto> tutorialTasks)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialAndNotify(tutorial);
        tutorialObjectPresenter.AddObjects(tutorialObjects);
        targetAreaPresenter.AddTargetAreas(targetAreas);
        tutorialTaskPresenter.AddTutorialTasks(tutorialTasks, tutorial.isCoop);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcTutorialModeChanged(TutorialMode mode)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialMode(mode);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetTaskCompletion(string taskId, bool isReady, bool isChanged)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTaskCompletion(taskId, isReady, isChanged);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetActiveTask(List<string> taskIds, string prevTaskId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetActiveTask(taskIds, prevTaskId);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetActiveTargetAreas(List<string> taskIds)
    {
        targetAreaPresenter.SetActiveTargetAreas(taskIds);
    }

    [ClientRpc]
    public void RpcSetSpawnPoint(Vector3Data spawnPoint)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetSpawnPoint(spawnPoint);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcResetXROrigin()
    {
        tutorialPresenter.ChangeSpawnPosition(Vector3.zero, false, true);
    }

    [ClientRpc]
    public void RpcSetIsCoop(bool isCoop)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetIsCoop(isCoop);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetIsFinalized(bool isFinalized)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetIsFinalized(isFinalized);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcRefreshRemoteRigVisibility()
    {
        TestPlayer.RefreshAllRemoteRigVisibility();
    }
    
    [ClientRpc]
    public void RpcSetTutorialGuide(string guide)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialGuide(guide);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcDeleteScreenshot()
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.DeleteTutorialScreenshot();

        suppressNetworkEvents = false;
    }

    public void RpcSetTutorialTitle(string title)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialTitle(title);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetTutorialDescription(string description)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialDescription(description);

        suppressNetworkEvents = false;
    }

    //Event handlers
    void OnTutorialLoaded(TutorialLoadedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;
        
        RpcTutorialLoaded(args.tutorial, args.tutorialObjects, args.targetAreas, args.tutorialTasks);
    }

    void OnTutorialModeChanged(TutorialModeChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;
        RpcTutorialModeChanged(args.tutorialMode);
    }

    public void OnObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        if (args.activeChanged)
        {
            CmdCheckTaskCompletion(args.taskId, args.objectsInside.Count);
        }
    }

    void OnTaskCompletionChanged(TaskCompletionChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTaskCompletion(args.taskId, args.isReady, args.isChanged);
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcSetActiveTask(args.taskIds, args.prevTaskId);
        CmdSetActiveTargetAreas(args.taskIds);
    }

    public void OnActiveTargetAreasChanged(ActiveTargetAreasChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        foreach(var taskId in args.taskIds)
        {
            CmdChangeObjectsInside("init", 0, null, null, null, taskId);
        }
    }

    public void OnSpawnPointChanged(Vector3Data spawnPoint)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetSpawnPoint(spawnPoint);
    }

    public void OnIsCoopChanged(bool isCoop)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetIsCoop(isCoop);
    }

    public void OnIsFinalizedChanged(bool isFinalized)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetIsFinalized(isFinalized);
    }

    public void OnTutorialGuidePrepared(string guide)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialGuide(guide);
    }

    private void OnTutorialScreenshotTaken(TutorialScreenshotTakenEventArgs args)
    {
        if (suppressNetworkEvents || !isClient || args?.previewImage == null)
            return;

        byte[] imageBytes = args.previewImage;

        if (imageBytes.Length == 0 || imageBytes.Length > MaxPreviewSize)
        {
            Debug.LogWarning("Invalid tutorial screenshot size.");
            return;
        }

        string transferId = Guid.NewGuid().ToString("N");

        StartCoroutine(SendScreenshotBatches(transferId, imageBytes));
    }

    private void OnTutorialScreenshotDeleted(EventArgs args)
    {
        if (suppressNetworkEvents || !isClient)
            return;

        RpcDeleteScreenshot();
    }

    private IEnumerator SendScreenshotBatches(
        string transferId,
        byte[] imageBytes)
    {
        int chunkCount = Mathf.CeilToInt(
            (float)imageBytes.Length / PreviewChunkSize
        );

        for (int i = 0; i < chunkCount; i++)
        {
            byte[] chunk = CreatePreviewChunk(imageBytes, i);

            if (isServer)
            {
                // Host készítette a screenshotot.
                RpcSetTutorialScreenshotBatch(
                    transferId,
                    i,
                    chunkCount,
                    chunk
                );
            }
            else
            {
                // Kliens készítette a screenshotot.
                CmdUploadTutorialScreenshotBatch(
                    transferId,
                    i,
                    chunkCount,
                    chunk
                );
            }

            yield return null;
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdUploadTutorialScreenshotBatch(
        string transferId,
        int chunkIndex,
        int chunkCount,
        byte[] chunk)
    {
        if (!IsValidPreviewBatch(transferId, chunkIndex, chunkCount, chunk))
            return;

        ReceivePreviewBatch(
            transferId,
            chunkIndex,
            chunkCount,
            chunk,
            true
        );

        RpcSetTutorialScreenshotBatch(
            transferId,
            chunkIndex,
            chunkCount,
            chunk
        );
    }

    [Server]
    public void SendTutorialPreviewToClient(NetworkConnectionToClient target, byte[] imageBytes)
    {
        if (target == null || imageBytes == null || imageBytes.Length == 0)
            return;

        if (imageBytes.Length > MaxPreviewSize)
        {
            Debug.LogWarning("Tutorial preview is too large to send.");
            return;
        }

        string transferId = Guid.NewGuid().ToString("N");

        StartCoroutine(SendPreviewToClient(
            target,
            transferId,
            imageBytes
        ));
    }

    private IEnumerator SendPreviewToClient(NetworkConnectionToClient target, string transferId, byte[] imageBytes)
    {
        int chunkCount = Mathf.CeilToInt(
            (float)imageBytes.Length / PreviewChunkSize
        );

        for (int i = 0; i < chunkCount; i++)
        {
            if (target == null)
                yield break;

            byte[] chunk = CreatePreviewChunk(imageBytes, i);

            TargetReceiveTutorialPreview(
                target,
                transferId,
                i,
                chunkCount,
                chunk
            );

            yield return null;
        }
    }

    [TargetRpc]
    private void TargetReceiveTutorialPreview(
        NetworkConnection target,
        string transferId,
        int chunkIndex,
        int chunkCount,
        byte[] chunk)
    {
        ReceivePreviewBatch(
            transferId,
            chunkIndex,
            chunkCount,
            chunk,
            false
        );
    }

    [ClientRpc]
    private void RpcSetTutorialScreenshotBatch(
        string transferId,
        int chunkIndex,
        int chunkCount,
        byte[] chunk)
    {
        if (isServer)
            return;

        if (!IsValidPreviewBatch(transferId, chunkIndex, chunkCount, chunk))
            return;

        ReceivePreviewBatch(
            transferId,
            chunkIndex,
            chunkCount,
            chunk,
            true
        );
    }

    private byte[] CreatePreviewChunk(byte[] imageBytes, int chunkIndex)
    {
        int offset = chunkIndex * PreviewChunkSize;

        int length = Mathf.Min(
            PreviewChunkSize,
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

        return chunk;
    }

    private bool IsValidPreviewBatch(
        string transferId,
        int chunkIndex,
        int chunkCount,
        byte[] chunk)
    {
        return !string.IsNullOrEmpty(transferId)
            && chunk != null
            && chunk.Length > 0
            && chunk.Length <= PreviewChunkSize
            && chunkCount > 0
            && chunkCount <= MaxPreviewChunkCount
            && chunkIndex >= 0
            && chunkIndex < chunkCount;
    }

    private void ReceivePreviewBatch(
        string transferId,
        int chunkIndex,
        int chunkCount,
        byte[] chunk,
        bool applyAsScreenshot)
    {
        CleanupExpiredPreviewTransfers();

        if (!previewBatchBuffers.TryGetValue(transferId, out var buffer))
        {
            buffer = new PreviewBatchBuffer(chunkCount, applyAsScreenshot);
            previewBatchBuffers.Add(transferId, buffer);
        }

        if (buffer.Chunks.Length != chunkCount ||
            buffer.ApplyAsScreenshot != applyAsScreenshot)
        {
            previewBatchBuffers.Remove(transferId);
            return;
        }

        if (buffer.Chunks[chunkIndex] != null)
            return;

        buffer.Chunks[chunkIndex] = chunk;
        buffer.ReceivedCount++;
        buffer.TotalBytes += chunk.Length;
        buffer.LastUpdatedAt = Time.time;

        if (buffer.TotalBytes > MaxPreviewSize)
        {
            previewBatchBuffers.Remove(transferId);
            return;
        }

        if (buffer.ReceivedCount != chunkCount)
            return;

        byte[] imageBytes = new byte[buffer.TotalBytes];
        int offset = 0;

        for (int i = 0; i < buffer.Chunks.Length; i++)
        {
            byte[] currentChunk = buffer.Chunks[i];

            if (currentChunk == null)
            {
                previewBatchBuffers.Remove(transferId);
                return;
            }

            Buffer.BlockCopy(
                currentChunk,
                0,
                imageBytes,
                offset,
                currentChunk.Length
            );

            offset += currentChunk.Length;
        }

        bool applyScreenshot = buffer.ApplyAsScreenshot;

        previewBatchBuffers.Remove(transferId);

        if (applyScreenshot)
        {
            ApplyReceivedScreenshot(imageBytes);
        }
        else
        {
            tutorialPresenter.SetPreviewImage(imageBytes);
        }
    }

    private void ApplyReceivedScreenshot(byte[] imageBytes)
    {
        bool previousSuppressState = suppressNetworkEvents;

        try
        {
            suppressNetworkEvents = true;
            tutorialPresenter.ApplySynchronizedScreenshot(imageBytes);
        }
        finally
        {
            suppressNetworkEvents = previousSuppressState;
        }
    }

    private void CleanupExpiredPreviewTransfers()
    {
        var expiredTransfers = new List<string>();

        foreach (var entry in previewBatchBuffers)
        {
            if (Time.time - entry.Value.LastUpdatedAt > 30f)
                expiredTransfers.Add(entry.Key);
        }

        foreach (string transferId in expiredTransfers)
        {
            previewBatchBuffers.Remove(transferId);
        }
    }
    
    public void OnTutorialTitleChanged(string title)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialTitle(title);
    }

    public void OnTutorialDescriptionChanged(string description)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialDescription(description);
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        Unsubscribe();
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();

        if (Instance == this) Instance = null;
    }

    private void Unsubscribe()
    {
        if (tutorialPresenter == null)
            return;

        tutorialPresenter.RemoveListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.RemoveListenerOnTutorialModeChanged(OnTutorialModeChanged);
        tutorialPresenter.RemoveListenerOnSpawnPointChanged(OnSpawnPointChanged);
        tutorialPresenter.RemoveListenerOnIsCoopChanged(OnIsCoopChanged);
        tutorialPresenter.RemoveListenerOnIsFinalizedChanged(OnIsFinalizedChanged);
        tutorialPresenter.RemoveListenerOnTutorialGuidePrepared(OnTutorialGuidePrepared);
        tutorialPresenter.RemoveListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
        tutorialPresenter.RemoveListenerOnTutorialScreenshotDeleted(OnTutorialScreenshotDeleted);
        tutorialPresenter.RemoveListenerOnTutorialTitleChanged(OnTutorialTitleChanged);
        tutorialPresenter.RemoveListenerOnTutorialDescriptionChanged(OnTutorialDescriptionChanged);
        tutorialTaskPresenter.RemoveListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        tutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
        targetAreaPresenter.RemoveListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        targetAreaPresenter.RemoveListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
    }
}
