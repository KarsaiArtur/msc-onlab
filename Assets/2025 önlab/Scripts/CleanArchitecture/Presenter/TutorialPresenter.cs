using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    private SaveTutorialUsecase _saveTutorialTaskUsecase;
    private SetTutorialUsecase _setTutorialTaskUsecase;
    private GetTutorialUsecase _getTutorialTaskUsecase;
    private LoadTutorialUsecase _loadTutorialTaskUsecase;

    public void SetUsecases
    (
        SaveTutorialUsecase saveUsecase,
        SetTutorialUsecase setTutorialTaskUsecase,
        GetTutorialUsecase getTutorialTaskUsecase,
        LoadTutorialUsecase loadTutorialTaskUsecase
    )
    {
        _saveTutorialTaskUsecase = saveUsecase;
        _setTutorialTaskUsecase = setTutorialTaskUsecase;
        _getTutorialTaskUsecase = getTutorialTaskUsecase;
        _loadTutorialTaskUsecase = loadTutorialTaskUsecase;
    }

    public void SaveTutorial()
    {
        _saveTutorialTaskUsecase.SaveTutorial();
    }

    public void LoadTutorial(string tutorialId)
    {
        _loadTutorialTaskUsecase.LoadTutorial(tutorialId);
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        Debug.Log("presenter " + tutorial.id);
        _setTutorialTaskUsecase.SetTutorial(tutorial);
    }

    public TutorialDto GetTutorial()
    {
        return _getTutorialTaskUsecase.GetTutorial();
    }

    public List<TutorialDto> GetLocalTutorials()
    {
        return _getTutorialTaskUsecase.GetLocalTutorials();
    }

    public Task<List<TutorialDto>> GetUploadedTutorials()
    {
        return _getTutorialTaskUsecase.GetUploadedTutorials();
    }

    //Add Listeners

    public void AddListenerOnTutorialLoaded(Action<TutorialLoadedEventArgs> listener)
    {
        _loadTutorialTaskUsecase.OnTutorialLoaded += listener;
    }
    
    //Remove Listeners

    public void RemoveListenerOnTutorialLoaded(Action<TutorialLoadedEventArgs> listener)
    {
        _loadTutorialTaskUsecase.OnTutorialLoaded -= listener;
    }

}