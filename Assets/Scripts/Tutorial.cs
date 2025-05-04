using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    public Item item;
    [SerializeField] TextMeshProUGUI tutorialName;
    [SerializeField] TextMeshProUGUI tutorialDataPanel;

    public void initializeTutorial(Item item, List<string> scenes, List<string> lockedScenes){
      //tutorialProgression ??= new Dictionary<string, TutorialLevelStatus>();
      this.item = item; 
      
      tutorialName.text = item.GetName();

      if(!TutorialManager.instance.tutorialProgression.ContainsKey(tutorialName.text)){
        TutorialManager.instance.tutorialProgression[tutorialName.text] = new Dictionary<string, TutorialLevelStatus>();
        foreach(var scene in scenes){
          TutorialManager.instance.tutorialProgression[tutorialName.text][scene] = TutorialLevelStatus.Incompleted;
        }
        foreach(var scene in lockedScenes){
          TutorialManager.instance.tutorialProgression[tutorialName.text][scene] = TutorialLevelStatus.Locked;
        }
      }
    }
}
