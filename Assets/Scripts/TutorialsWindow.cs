using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialsWindow : Window
{
    [SerializeField] List<string> tutorialScenes;
    [SerializeField] List<string> lockedScenes;
    [SerializeField] Tutorial tutorialPrefab;
    [SerializeField] GameObject tutorialsPanel;
    [SerializeField] GameObject tutorialsDataPanel;
    List<Tutorial> tutorials;
    List<TutorialLevel> tutorialLevels;
    [SerializeField] Color defaultCategoryColor;
    [SerializeField] Color activeCategoryColor;
    [SerializeField] Color defaultCategoryTitleColor;
    [SerializeField] Color activeCategoryTitleColor;
    [SerializeField] TutorialLevel tutorialLevelPrefab;
    public void initializeOrUpdateTutorials(List<Item> items)
    {
        if (tutorials == null)
        {
            initializeTutorials(items);
        }
        else
        {
            updateTutorials();
        }
    }

    void updateTutorials()
    {
        foreach (var tutorialLevel in tutorialLevels)
        {
            if (tutorialLevel.currentTutorial != null)
            {
                tutorialLevel.setCurrentTutorialLevelStatuses(tutorialLevel.currentTutorial);
            }
        }
        UnlockTutorials();
    }

    void initializeTutorials(List<Item> items)
    {
        tutorials ??= new List<Tutorial>();
        tutorialLevels ??= new List<TutorialLevel>();
        foreach (var scene in tutorialScenes)
        {
            var newTutorialLevel = Instantiate(tutorialLevelPrefab);
            newTutorialLevel.transform.SetParent(tutorialsDataPanel.transform);
            ResetTransform(newTutorialLevel.transform, tutorialLevelPrefab.transform);
            newTutorialLevel.initializeTutorialLevel(scene, TutorialLevelStatus.Incompleted);
            tutorialLevels.Add(newTutorialLevel);
        }
        foreach (var scene in lockedScenes)
        {
            var newTutorialLevel = Instantiate(tutorialLevelPrefab);
            newTutorialLevel.transform.SetParent(tutorialsDataPanel.transform);
            ResetTransform(newTutorialLevel.transform, tutorialLevelPrefab.transform);
            newTutorialLevel.initializeTutorialLevel(scene, TutorialLevelStatus.Locked);
            tutorialLevels.Add(newTutorialLevel);
        }

        foreach (var item in items)
        {
            var newTutorial = Instantiate(tutorialPrefab);
            newTutorial.transform.SetParent(tutorialsPanel.transform);
            ResetTransform(newTutorial.transform, tutorialPrefab.transform);
            newTutorial.initializeTutorial(item, tutorialScenes, lockedScenes);
            tutorials.Add(newTutorial);
            newTutorial.GetComponent<Button>().onClick.AddListener(() => onClick(newTutorial));
        }
    }

    void UnlockTutorials()
    {
        var lockedTutorialLevels = tutorialLevels.Where((e) => e.currentStatus == TutorialLevelStatus.Locked).ToList();
        if (lockedTutorialLevels.Count != 0)
        {
            foreach (var tutorialLevel in tutorialLevels)
            {
                if (tutorialLevel.currentTutorial != null)
                {
                    tutorialLevel.setCurrentTutorialLevelStatuses(tutorialLevel.currentTutorial);
                }
            }
            var incompletedTutorialLevels = tutorialLevels.Where((e) => e.currentStatus == TutorialLevelStatus.Incompleted).ToList();

            if (incompletedTutorialLevels.Count == 0)
                {
                    foreach (var lockedTutorialLevel in lockedTutorialLevels)
                    {
                        lockedTutorialLevel.setStatus(TutorialLevelStatus.Incompleted);
                    }
                }
        }
    }

    void onClick(Tutorial clickedTutorial)
    {
        foreach (var tutorial in tutorials)
        {
            tutorial.GetComponent<Image>().color = defaultCategoryColor;
            tutorial.GetComponentInChildren<TextMeshProUGUI>().color = defaultCategoryTitleColor;
        }
        clickedTutorial.GetComponent<Image>().color = activeCategoryColor;
        clickedTutorial.GetComponentInChildren<TextMeshProUGUI>().color = activeCategoryTitleColor;

        foreach (var tutorialLevel in tutorialLevels)
        {
            tutorialLevel.gameObject.SetActive(true);
            tutorialLevel.setCurrentTutorialLevelStatuses(clickedTutorial);
        }
    }

    void ResetTransform(Transform transform, Transform changeTo)
    {
        transform.transform.localScale = changeTo.localScale;
        transform.transform.localRotation = changeTo.localRotation;
        transform.transform.localPosition = changeTo.localPosition;
    }

    public void CreateOrUpdateTutorials(string tutorialItemCategory)
    {
        var items = InfoHub.mainCategories.Where((e) => e.GetName().Equals(tutorialItemCategory)).First().GetItems().ToList();

        initializeOrUpdateTutorials(items);
    }

    public override void OnGrab()
    {
        CreateOrUpdateTutorials("Animals");
        UnlockTutorials();
    }
    public override string GetName()
    {
        return "TutorialWindow";
    }
    public override void OnTutorialComplete()
    {
        UnlockTutorials();
    }
}


