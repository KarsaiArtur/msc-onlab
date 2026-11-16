using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class PingPrefab : NetworkBehaviour
{
    private const float LifetimeSeconds = 12f;

    private static readonly int BaseColorProperty =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorProperty =
        Shader.PropertyToID("_Color");

    private static readonly int EmissionColorProperty =
        Shader.PropertyToID("_EmissionColor");

    [Header("Visuals")]
    [SerializeField] private Transform anchor;
    [SerializeField] private PingVisualCollection visualCollection;
    [Header("Surface Ring")]
    [SerializeField] private Transform surfaceRing;
    [SerializeField] private Renderer surfaceRingRenderer;

    [SyncVar] private PingType pingType;
    [SyncVar] private Vector3 surfaceNormal = Vector3.up;

    private PingVisual spawnedVisual;

    private Vector3 surfaceRingBaseScale;
    private MaterialPropertyBlock ringPropertyBlock;

    // Szerveroldalon játékosonként egy aktív ping.
    private static readonly Dictionary<uint, PingPrefab> activePings = new();

    // Annak a játékosnak a netId-ja, aki lerakta.
    private uint ownerNetId;

    public void Initialize(PingType type, Vector3 normal, uint playerNetId)
    {
        pingType = type;
        surfaceNormal = normal.normalized;
        ownerNetId = playerNetId;
    }

    public static void ReplaceCurrent(uint playerNetId, PingPrefab newPing)
    {
        if (!NetworkServer.active)
            return;

        if (activePings.TryGetValue(playerNetId, out PingPrefab previousPing))
        {
            if (previousPing != null && previousPing != newPing)
            {
                NetworkServer.Destroy(previousPing.gameObject);
            }
        }

        activePings[playerNetId] = newPing;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        StartCoroutine(DestroyAfterLifetime());
    }

    private IEnumerator DestroyAfterLifetime()
    {
        yield return new WaitForSecondsRealtime(LifetimeSeconds);

        if (this != null && NetworkServer.active)
        {
            NetworkServer.Destroy(gameObject);
        }
    }

    public override void OnStopServer()
    {
        base.OnStopServer();

        if (activePings.TryGetValue(ownerNetId, out PingPrefab activePing)
            && activePing == this)
        {
            activePings.Remove(ownerNetId);
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (surfaceRing != null)
        {
            surfaceRingBaseScale = surfaceRing.localScale;

            if (surfaceRingRenderer == null)
            {
                surfaceRingRenderer =
                    surfaceRing.GetComponentInChildren<Renderer>(true);
            }
        }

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

        if (visualCollection == null)
        {
            Debug.LogError("PingVisualCollection is not assigned!");
            return;
        }

        PingVisual selectedVisual = visualCollection.GetVisual(pingType);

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

        ApplyRingColor();
    }

    private void ApplyRingColor()
    {
        if (surfaceRingRenderer == null || spawnedVisual == null)
            return;

        if (ringPropertyBlock == null)
            ringPropertyBlock = new MaterialPropertyBlock();

        Color color = spawnedVisual.RingColor;

        ringPropertyBlock.Clear();
        surfaceRingRenderer.GetPropertyBlock(ringPropertyBlock);

        foreach (Material material in surfaceRingRenderer.sharedMaterials)
        {
            if (material == null)
                continue;

            if (material.HasProperty(BaseColorProperty))
                ringPropertyBlock.SetColor(BaseColorProperty, color);

            if (material.HasProperty(ColorProperty))
                ringPropertyBlock.SetColor(ColorProperty, color);

            if (material.HasProperty(EmissionColorProperty))
                ringPropertyBlock.SetColor(EmissionColorProperty, color);
        }

        surfaceRingRenderer.SetPropertyBlock(ringPropertyBlock);
    }

    private void LateUpdate()
    {
        UpdateFacingDirection();
        UpdateRingAnimation();
    }

    private void UpdateRingAnimation()
    {
        if (surfaceRing == null || spawnedVisual == null)
            return;

        float scale = spawnedVisual.RingScale;

        // Csak a kör síkjában skálázunk, a vastagságát megtartjuk.
        surfaceRing.localScale = new Vector3(
            surfaceRingBaseScale.x * scale,
            surfaceRingBaseScale.y,
            surfaceRingBaseScale.z * scale
        );
    }

    private void UpdateFacingDirection()
    {
        if (spawnedVisual == null)
            return;

        TestPlayer localPlayer = TestPlayer.LocalPlayer;

        if (localPlayer == null || localPlayer.xrHead == null)
            return;

        Vector3 direction =
            localPlayer.xrHead.position - spawnedVisual.transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        spawnedVisual.transform.rotation = Quaternion.LookRotation(
            direction.normalized,
            Vector3.up
        );
    }
}