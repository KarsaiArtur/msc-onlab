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
    private SetTutorialUsecase _setTutorialTaskUsecase;

    public void SetUsecases(SaveTutorialUsecase saveUsecase, SetTutorialUsecase setTutorialTaskUsecase)
    {
        _saveTutorialTaskUsecase = saveUsecase;
        _setTutorialTaskUsecase = setTutorialTaskUsecase;
    }

    public void SaveTutorial()
    {
        _saveTutorialTaskUsecase.SaveTutorial();
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        _setTutorialTaskUsecase.SetTutorial(tutorial);
    }
}