using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static CoordManager;

public class TutorialProgressionWindow : Window
{
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI tutorialProgText;
    [SerializeField] TextMeshProUGUI taskProgText;
    [SerializeField] Image foodImage;
    [SerializeField] Image terrainImage;

    private void Start()
    {
        if (TutorialManager.instance.currentTutorialController != null)
        {
            UpdateWindow(null, null);

            foreach (var task in TutorialManager.instance.currentTutorialController.tasks)
            {
                task.ProgressChanged += UpdateWindow;
            }
        }
    }

    public void UpdateWindow(object sender, EventArgs e)
    {
        var tutorialController = TutorialManager.instance.currentTutorialController;
        descriptionText.text = tutorialController.GetDescription();
        foodImage.sprite = ((AnimalFood)TutorialManager.instance.currentTutorialItemProperties["foodPrefab"]).foodIcon;
        Debug.Log(TutorialManager.instance.currentTutorialItemProperties["preferredTerrainType"]);
        terrainImage.sprite = ((TerrainType)TutorialManager.instance.currentTutorialItemProperties["preferredTerrainType"]).GetIcon();
        tutorialProgText.text = "Tutorial progression: " + tutorialController.GetTutorialProg();
        taskProgText.text = "Task progression: " + tutorialController.GetTaskProg();
    }
}
