using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static CoordManager;

public class TutorialProgressionWindow : Window
{
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI tutorialProgText;
    [SerializeField] TextMeshProUGUI taskProgText;
    [SerializeField] Image foodImage;
    [SerializeField] Image terrainImage;
    [SerializeField] Button exitTutorialButton;

    private void Start()
    {
        if (TutorialManager_old.instance.currentTutorialController != null)
        {
            UpdateWindow(null, null);

            foreach (var task in TutorialManager_old.instance.currentTutorialController.tasks)
            {
                task.ProgressChanged += UpdateWindow;
            }
        }
        
        exitTutorialButton.onClick.AddListener(() => SceneManager.LoadScene("MainHub"));
    }

    public void UpdateWindow(object sender, EventArgs e)
    {
        var tutorialController = TutorialManager_old.instance.currentTutorialController;
        descriptionText.text = tutorialController.GetDescription();
        foodImage.sprite = ((AnimalFood)TutorialManager_old.instance.currentTutorialItemProperties["foodPrefab"]).foodIcon;
        terrainImage.sprite = ((TerrainType)TutorialManager_old.instance.currentTutorialItemProperties["preferredTerrainType"]).GetIcon();
        tutorialProgText.text = "Tutorial progression: " + tutorialController.GetTutorialProg();
        taskProgText.text = "Task progression: " + tutorialController.GetTaskProg();
    }
}
