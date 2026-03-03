using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using static CoordManager;

public class TerrainTool : MonoBehaviour
{
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rayInteractor;
    CoordManager coordManager;
    LineRenderer lineRenderer;
    public InputActionProperty leftThumbstickAction;
    public InputActionProperty rightThumbstickAction;
    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable xRGrabInteractable;
    int currentTerrainTypeIndex;
    public InputActionProperty rightPrimaryButtonAction;
    public InputActionProperty leftPrimaryButtonAction;
    [SerializeField] GameObject UI;
    [SerializeField] GameObject Laser;
    [SerializeField] SoundController soundController;
    [SerializeField] UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual laserOrigin;
    bool isGrabbed = false;
    void Awake()
    {
        leftThumbstickAction.action.Enable();
        rightThumbstickAction.action.Enable();
        rightPrimaryButtonAction.action.Enable();
        leftPrimaryButtonAction.action.Enable();
        coordManager = GameObject.FindGameObjectWithTag("Terrain").GetComponent<CoordManager>();
        lineRenderer = GetComponent<LineRenderer>();
        xRGrabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        AddEvents();
        currentTerrainTypeIndex = 0;
    }

    private void AddEvents()
    {
        xRGrabInteractable.selectEntered.AddListener((SelectEnterEventArgs eventArgs) =>
        {
            isGrabbed = true;

            if (eventArgs.interactorObject is UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor)
            {
                UI.SetActive(false);
                Laser.SetActive(false);
            }
        });

        xRGrabInteractable.selectExited.AddListener((SelectExitEventArgs eventArgs) =>
        {
            isGrabbed = false;
            lineRenderer.enabled = false;
        });
    }

    public void InitTerrainTypeImages()
    {
        var middleIndex = (int)Mathf.Ceil(images.Count / 2f) - 1;

        int terrainTypeIndex = currentTerrainTypeIndex;
        for (int i = middleIndex; i < images.Count; i++)
        {
            images[i].sprite = GetCurrentTerrainType(terrainTypeIndex).GetIcon();
            terrainTypeIndex++;
            terrainTypeIndex %= TerrainTypeCount();
        }

        terrainTypeIndex = currentTerrainTypeIndex == 0 ? TerrainTypeCount() - 1 : currentTerrainTypeIndex - 1;
        for (int i = middleIndex - 1; i >= 0; i--)
        {
            images[i].sprite = GetCurrentTerrainType(terrainTypeIndex).GetIcon();
            terrainTypeIndex--;
            terrainTypeIndex = terrainTypeIndex < 0 ? TerrainTypeCount() - 1 : terrainTypeIndex;
        }
    }

    private float lastChangeTime = 0f;
    private float changeInterval = 0.5f;

    private void ChangeTerrainType()
    {
        Vector2 thumbstickValue = new(0, 0);

        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {
            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                thumbstickValue = leftThumbstickAction.action.ReadValue<Vector2>();
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                thumbstickValue = rightThumbstickAction.action.ReadValue<Vector2>();
            }

            if (thumbstickValue.x >= 0.3f && Time.time - lastChangeTime >= changeInterval)
            {
                currentTerrainTypeIndex++;
                currentTerrainTypeIndex %= TerrainTypeCount();
                RearrangeImages(true);

                lastChangeTime = Time.time;
            }
            else if (thumbstickValue.x <= -0.3f && Time.time - lastChangeTime >= changeInterval)
            {
                currentTerrainTypeIndex--;
                currentTerrainTypeIndex = currentTerrainTypeIndex < 0 ? TerrainTypeCount() - 1 : currentTerrainTypeIndex;
                RearrangeImages(false);

                lastChangeTime = Time.time;
            }
        }
    }

    private void UseTool()
    {
        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {

            float primaryButtonValue = 0f;
            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                primaryButtonValue = leftPrimaryButtonAction.action.ReadValue<float>();
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                primaryButtonValue = rightPrimaryButtonAction.action.ReadValue<float>();
            }

            if (Mathf.Approximately(primaryButtonValue, 1))
            {
                coordManager.ChangeTerrainType(GetCurrentTerrainType(null), currentGridCoords);
                if (isUsed == false)
                {
                    isUsed = true;
                    soundController.PlayActivationSound();
                    ChangeLaser(wideLaser, onLaser);
                }
            }
            else if (isUsed)
            {
                isUsed = false;
                ChangeLaser(narrowLaser, offLaser);
                soundController.PlayDeactivationSound();
            }
        }
    }


    List<Vector3> currentGridCoords;
    void Update()
    {
        //Debug.Log(isGrabbed);
        if (isGrabbed)
        {
            ChangeTerrainType();
            if (rayInteractor.TryGetHitInfo(out Vector3 hitPosition, out Vector3 hitNormal, out int hitIndex, out bool isValidTarget))
            {
                if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
                {
                    if (hit.collider.tag.Equals("Terrain"))
                    {
                        lineRenderer.enabled = true;
                        currentGridCoords = coordManager.GetGrid(hit.point);

                        lineRenderer.SetPositions(currentGridCoords.ToArray());
                    }
                    else
                    {
                        lineRenderer.enabled = false;
                    }
                }
            }
            UseTool();
        }
    }

    int TerrainTypeCount()
    {
        return ((TerrainType[])Enum.GetValues(typeof(TerrainType))).Length;
    }

    TerrainType GetCurrentTerrainType(int? index)
    {
        index ??= currentTerrainTypeIndex;
        var terrainTypes = (TerrainType[])Enum.GetValues(typeof(TerrainType));
        return terrainTypes[(int)index];
    }

    public List<Image> images;
    public List<float> xPositions;
    public float smallSize;
    public float bigSize;

    public void RearrangeImages(bool toLeft)
    {
        int count = images.Count;
        int afterMiddleIndex = (int)Mathf.Ceil(count / 2f);

        int dir = toLeft ? 1 : -1;

        for (int i = 0; i < count; i++)
        {
            int fromIndex = (i - dir + count) % count;
            images[i].rectTransform.DOLocalMoveX(xPositions[fromIndex] - 50, 0.15f);

            int middleCheckIndex = (toLeft ? i : fromIndex + 1);
            bool isBig = middleCheckIndex == afterMiddleIndex;
            float size = isBig ? bigSize : smallSize;

            images[i].rectTransform.DOSizeDelta(new Vector2(size, size), 0.15f);
        }

        int movedIndex = toLeft ? 0 : count - 1;
        int newPosIndex = toLeft ? count - 1 : 0;

        var img = images[movedIndex];
        Vector3 pos = img.rectTransform.localPosition;
        pos.x = xPositions[newPosIndex] - 50;
        img.rectTransform.localPosition = pos;
        img.rectTransform.DOSizeDelta(new Vector2(smallSize, smallSize), 0.15f);

        int terrainOffset = (toLeft ? afterMiddleIndex - 1 : -afterMiddleIndex + 1 + TerrainTypeCount()) % TerrainTypeCount();
        img.sprite = GetCurrentTerrainType((currentTerrainTypeIndex + terrainOffset) % TerrainTypeCount()).GetIcon();

        images.RemoveAt(movedIndex);
        if (toLeft) images.Add(img);
        else images.Insert(0, img);
    }

    float wideLaser = 0.03f;
    float narrowLaser = 0.01f;
    Color onLaser = new Color(0, 0, 255);
    Color offLaser = new Color(0, 255, 0);

    void ChangeLaser(float width, Color color)
    {
        laserOrigin.lineWidth = width;
        laserOrigin.invalidColorGradient = SingleColorGradient(color);
        if (color == onLaser)
        {
            CreateGradientBeam();
        }
    }

    Color startColorA = Color.blue;
    Color startColorB = Color.green;
    Color colorA;
    Color colorB;
    bool isUsed = false;

    void CreateGradientBeam()
    {
        colorA = startColorA;
        colorB = Color.Lerp(startColorA, startColorB, 0.5f);

        StartCoroutine(AnimateColor(() => colorA, c => colorA = c));
        StartCoroutine(AnimateColor(() => colorB, c => colorB = c));
    }

    Gradient SingleColorGradient(Color color)
    {
        Gradient gradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[1];
        colorKeys[0] = new GradientColorKey(color, 0f);
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[1];
        alphaKeys[0] = new GradientAlphaKey(color.a, 0f);
        gradient.SetKeys(colorKeys, alphaKeys);
        return gradient;
    }

    Gradient TwoColorGradient(Color a, Color b)
    {
        Gradient g = new Gradient();

        GradientColorKey[] colorKeys = new GradientColorKey[2];
        colorKeys[0] = new GradientColorKey(a, 0f);
        colorKeys[1] = new GradientColorKey(b, 1f);

        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(a.a, 0f);
        alphaKeys[1] = new GradientAlphaKey(b.a, 1f);

        g.SetKeys(colorKeys, alphaKeys);
        return g;
    }

    bool SameColor(Color a, Color b)
    {
        return Mathf.Approximately(a.r, b.r) &&
            Mathf.Approximately(a.g, b.g) &&
            Mathf.Approximately(a.b, b.b);
    }

    float steps = 100f;
    float speed = 2f;
    Color MixColor(Color aC, Color bC)
    {
        var diff = (1 / steps) * speed;
        var r = Mathf.Clamp(aC.r + (aC.r < bC.r ? diff : -diff), aC.r < bC.r ? aC.r : bC.r , aC.r > bC.r ? aC.r : bC.r);
        var g = Mathf.Clamp(aC.g + (aC.g < bC.g ? diff : -diff), aC.g < bC.g ? aC.g : bC.g , aC.g > bC.g ? aC.g : bC.g);
        var b = Mathf.Clamp(aC.b + (aC.b < bC.b ? diff : -diff), aC.b < bC.b ? aC.b : bC.b , aC.b > bC.b ? aC.b : bC.b);
        return new Color(r, g, b, 1f);
    }

    IEnumerator AnimateColor(Func<Color> getter, Action<Color> setter)
    {
        while (isUsed)
        {
            while (!SameColor(getter(), startColorB) && isUsed)
            {
                Color next = MixColor(getter(), startColorB);
                setter(next);
                laserOrigin.invalidColorGradient = TwoColorGradient(colorA, colorB);
                yield return new WaitForSeconds(1 / steps);
            }

            while (!SameColor(getter(), startColorA) && isUsed)
            {
                Color next = MixColor(getter(), startColorA);
                setter(next);
                laserOrigin.invalidColorGradient = TwoColorGradient(colorA, colorB);
                yield return new WaitForSeconds(1 / steps);
            }
        }
    }
}
