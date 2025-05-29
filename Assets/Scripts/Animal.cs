using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static CoordManager;

public class Animal : ItemObject
{
    [SerializeField] AnimalFood foodPrefab;
    [SerializeField] TerrainType preferredTerrainType;
    [SerializeField] GameObject feedableAnimalPrefab;

    override public void Start()
    {
        base.Start();
        ///SZERVER
        //var animalData = WebClient.RunAsync();

        ///LOCAL
        var animalData = AnimalData.LoadJson(ItemName);
        if (animalData != null)
        {
            LoadData(animalData);
        }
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
