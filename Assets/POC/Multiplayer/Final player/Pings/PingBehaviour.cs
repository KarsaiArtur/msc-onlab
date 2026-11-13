using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class PingPrefab : NetworkBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Transform anchor;
    [SerializeField] private List<PingVisual> visuals = new();

    [SyncVar] private PingType pingType;
    [SyncVar] private Vector3 surfaceNormal = Vector3.up;

    private PingVisual spawnedVisual;

    // Called by the server before NetworkServer.Spawn().
    public void Initialize(PingType type, Vector3 normal)
    {
        pingType = type;
        surfaceNormal = normal.normalized;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        UpdateAnchorOrientation();
        SpawnVisual();
    }

    private void UpdateAnchorOrientation()
    {
        if (anchor == null)
            return;

        anchor.rotation = Quaternion.FromToRotation(
            Vector3.up,
            surfaceNormal
        );
    }

    private void SpawnVisual()
    {
        if (anchor == null)
        {
            Debug.LogError("Ping anchor is not assigned!");
            return;
        }

        PingVisual selectedVisual = visuals.Find(
            visual => visual != null && visual.Type == pingType
        );

        if (selectedVisual == null)
        {
            Debug.LogError($"No visual found for ping type: {pingType}");
            return;
        }

        if (spawnedVisual != null)
            Destroy(spawnedVisual.gameObject);

        spawnedVisual = Instantiate(
            selectedVisual,
            anchor,
            false
        );
    }
}