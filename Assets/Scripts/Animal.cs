using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static CoordManager;

public class Animal : ItemObject
{
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] Transform followPlayer;
    [SerializeField] Transform infoButtonsPanel;
    [SerializeField] InfoButton infoButtonPrefab;
    [SerializeField] Transform interactiveButtonsPanel;
    [SerializeField] InteractiveButton interactiveButtonPrefab;
    [SerializeField] AnimalFood foodPrefab;
    [SerializeField] TerrainType preferredTerrainType;
    [SerializeField] GameObject feedableAnimalPrefab;
    Transform cam;
    TextMeshProUGUI text;

    async void Start()
    {
        text = GameObject.FindGameObjectWithTag("Test").GetComponent<TextMeshProUGUI>();
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        Vector3 direction = cam.transform.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);

        ///SZERVER
        //var animalData = await WebClient.RunAsync();

        ///LOCAL
        var animalData = AnimalData.LoadJson(ItemName);
        text.text = (animalData == null).ToString();
        if (animalData != null)
        {
            LoadData(animalData);
        }
    }

    void LateUpdate()
    {
        Vector3 targetPosition = followPlayer.position + cam.forward;

        targetPosition.y = followPlayer.position.y;

        followPlayer.LookAt(targetPosition);
    }

    void LoadData(AnimalData animalData)
    {
        textField.text = animalData.name;
        foreach (var infoButtonData in animalData.infoButtons)
        {
            var newInfoButton = Instantiate(infoButtonPrefab);
            newInfoButton.transform.SetParent(infoButtonsPanel);
            newInfoButton.SetData(infoButtonData);
            newInfoButton.transform.localScale = new Vector3(1, 1, 1);
            newInfoButton.transform.localRotation = new Quaternion(0, 0, 0, 0);
            newInfoButton.transform.localPosition = new Vector3(infoButtonData.offset.x, infoButtonData.offset.y, infoButtonData.offset.z);
        }

        foreach (var interactionButtonData in animalData.interactionButtons)
        {
            var newInteractionButton = Instantiate(interactiveButtonPrefab);
            newInteractionButton.transform.SetParent(interactiveButtonsPanel);
            newInteractionButton.SetData(interactionButtonData, this);
            newInteractionButton.transform.localScale = new Vector3(1, 1, 1);
            newInteractionButton.transform.localRotation = new Quaternion(0, 0, 0, 0);
            newInteractionButton.transform.localPosition = new Vector3(interactionButtonData.offset.x, interactionButtonData.offset.y, interactionButtonData.offset.z);
        }
    }

    override public void InitProperties()
    {
        base.InitProperties();
        itemProperties["foodPrefab"] = foodPrefab;
        itemProperties["preferredTerrainType"] = preferredTerrainType;
        itemProperties["feedableAnimalPrefab"] = feedableAnimalPrefab;
    }
}
