using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    private SaveTutorialUsecase _saveTutorialTaskUsecase;

    public void SetUsecases(
        SaveTutorialUsecase saveUsecase
    ) {
        _saveTutorialTaskUsecase = saveUsecase;
    }

    public void AddTutorialTask(TutorialTaskDto tutorialTask)
    {
        _saveTutorialTaskUsecase.SaveTutorial();
    }
}