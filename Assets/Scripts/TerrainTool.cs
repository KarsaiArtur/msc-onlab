using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using static CoordManager;

public class TerrainTool : TutorialTask
{
    public XRRayInteractor rayInteractor;
    CoordManager coordManager;
    LineRenderer lineRenderer;
    public InputActionProperty leftThumbstickAction;
    public InputActionProperty rightThumbstickAction;
    XRGrabInteractable xRGrabInteractable;
    int currentTerrainTypeIndex;
    public InputActionProperty rightPrimaryButtonAction;
    public InputActionProperty leftPrimaryButtonAction;
    [SerializeField] GameObject UI;
    [SerializeField] GameObject Laser;

    void Awake()
    {
        leftThumbstickAction.action.Enable();
        rightThumbstickAction.action.Enable();
        rightPrimaryButtonAction.action.Enable();
        leftPrimaryButtonAction.action.Enable();
        coordManager = GameObject.FindGameObjectWithTag("Terrain").GetComponent<CoordManager>();
        lineRenderer = GetComponent<LineRenderer>();
        xRGrabInteractable = GetComponent<XRGrabInteractable>();
        xRGrabInteractable.selectEntered.AddListener(OnGrab);
        currentTerrainTypeIndex = 0;
        tutorialController = GameObject.FindGameObjectWithTag("Terrain").GetComponent<TutorialController>();
    }

    private void OnDestroy()
    {
        xRGrabInteractable.selectEntered.RemoveListener(OnGrab);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRSocketInteractor)
        {
            UI.SetActive(false);
            Laser.SetActive(false);
        }
    }

    public void InitTerrainTypeImages(){
        var middleIndex =  (int)Mathf.Ceil(images.Count / 2f) - 1;

        int terrainTypeIndex = currentTerrainTypeIndex;
        for(int i = middleIndex; i < images.Count; i++){
            images[i].sprite = GetCurrentTerrainType(terrainTypeIndex).GetIcon();
            terrainTypeIndex++;
            terrainTypeIndex %= TerrainTypeCount();
        }

        terrainTypeIndex = currentTerrainTypeIndex == 0 ? TerrainTypeCount() - 1 : currentTerrainTypeIndex - 1;
        for(int i = middleIndex - 1; i >= 0; i--){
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
            } else if (thumbstickValue.x <= -0.3f && Time.time - lastChangeTime >= changeInterval)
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
        if (xRGrabInteractable.interactorsSelecting.Count == 1){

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
            }
        }
    }


    List<Vector3> currentGridCoords;
    void Update()
    {
        ChangeTerrainType();
        if (rayInteractor.TryGetHitInfo(out Vector3 hitPosition, out Vector3 hitNormal, out int hitIndex, out bool isValidTarget))
        {
            if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
            {
                if(hit.collider.tag.Equals("Terrain")){
                    lineRenderer.enabled = true;
                    currentGridCoords = coordManager.GetGrid(hit.point);
                    
                    lineRenderer.SetPositions(currentGridCoords.ToArray());
                }
                else{
                    lineRenderer.enabled = false;
                }
            }
        }
        UseTool();
    }

    int TerrainTypeCount(){
        return ((TerrainType[])Enum.GetValues(typeof(TerrainType))).Length;
    }

    TerrainType GetCurrentTerrainType(int? index){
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
}
