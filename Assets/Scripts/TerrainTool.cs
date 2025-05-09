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

public class TerrainTool : MonoBehaviour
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
    void Awake()
    {
        leftThumbstickAction.action.Enable();
        rightThumbstickAction.action.Enable();
        rightPrimaryButtonAction.action.Enable();
        leftPrimaryButtonAction.action.Enable();
        coordManager = GameObject.FindGameObjectWithTag("Terrain").GetComponent<CoordManager>();
        lineRenderer = GetComponent<LineRenderer>();
        xRGrabInteractable = GetComponent<XRGrabInteractable>();
        currentTerrainTypeIndex = 0;
    }

    public void InitTerrainTypeImages(){
        var middleIndex =  (int)Mathf.Ceil(images.Count / 2f) - 1;

        int terrainTypeIndex = currentTerrainTypeIndex;
        for(int i = middleIndex; i < images.Count; i++){
            images[i].sprite = GetCurrentTerrainType(terrainTypeIndex).GetIcon();
            Debug.Log(GetCurrentTerrainType(terrainTypeIndex));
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
                RearrangeImages();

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

    public void RearrangeImages()
    {
        var afterMiddleIndex =  (int)Mathf.Ceil(images.Count / 2f);
        Debug.Log(afterMiddleIndex);
        for (var i = 1; i < images.Count; i++) {
            images[i].rectTransform.DOLocalMoveX(xPositions[i - 1] - 50, 0.15f);
            if(i == afterMiddleIndex){
                images[i].rectTransform.DOSizeDelta(new Vector2(bigSize, bigSize), 0.15f);
            } else {
                images[i].rectTransform.DOSizeDelta(new Vector2(smallSize, smallSize), 0.15f);
            }
        }

        Vector3 newPosition = images[0].rectTransform.localPosition;
        newPosition.x = xPositions[xPositions.Count - 1] - 50;
        images[0].rectTransform.localPosition = newPosition;
        images[0].rectTransform.DOSizeDelta(new Vector2(smallSize, smallSize), 0.15f);
        var newTerrainTypeIndex = currentTerrainTypeIndex + afterMiddleIndex - 1;
        newTerrainTypeIndex %= TerrainTypeCount();
        images[0].sprite = GetCurrentTerrainType(newTerrainTypeIndex).GetIcon();


        Image firstImage = images[0];
        images.RemoveAt(0);
        images.Add(firstImage);
    }
}
