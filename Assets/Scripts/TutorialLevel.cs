using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialLevel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelName;
    [SerializeField] Image statusImage;
    [SerializeField] Sprite lockedSprite;
    [SerializeField] Sprite incompletedSprite;
    [SerializeField] Sprite completedSprite;
    public TutorialLevelStatus currentStatus;
    public Tutorial currentTutorial;
    
    public void initializeTutorialLevel(string scene, TutorialLevelStatus status){
        levelName.text = scene;
        setStatus(status);
        gameObject.SetActive(false);
        GetComponent<Button>().onClick.AddListener(() => {
            if(currentStatus == TutorialLevelStatus.Locked)
                return;

            TutorialManager.instance.LoadScene(scene);


            //setStatus(TutorialLevelStatus.Completed);
        });
    }

    
    public void setCurrentTutorialLevelStatuses(Tutorial tutorial){
        currentTutorial = tutorial;
        setStatus(TutorialManager.instance.tutorialProgression[tutorial.item.GetName()][levelName.text]);
    }

    public void setStatus(TutorialLevelStatus newStatus){
        currentStatus = newStatus;
        switch(newStatus){
            case TutorialLevelStatus.Locked:
                statusImage.sprite = lockedSprite;
                break;
            case TutorialLevelStatus.Incompleted:
                statusImage.sprite = incompletedSprite;
                break;
            case TutorialLevelStatus.Completed:
                statusImage.sprite = completedSprite;
                break;
            default:
                return;
        }
        
        if(currentTutorial != null){
            TutorialManager.instance.tutorialProgression[currentTutorial.item.GetName()][levelName.text] = newStatus;
        }
    }
}

public enum TutorialLevelStatus{
    Locked,
    Incompleted,
    Completed
}
