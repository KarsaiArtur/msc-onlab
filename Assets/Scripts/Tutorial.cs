using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
  public Item item;
  [SerializeField] TextMeshProUGUI tutorialName;

  public void initializeTutorial(Item item, List<string> scenes, List<string> lockedScenes)
  {
    this.item = item;

    tutorialName.text = item.GetName();

    if (!TutorialManager_old.instance.tutorialProgression.ContainsKey(tutorialName.text))
    {
      TutorialManager_old.instance.tutorialProgression[tutorialName.text] = new Dictionary<string, TutorialLevelStatus>();
      foreach (var scene in scenes)
      {
        TutorialManager_old.instance.tutorialProgression[tutorialName.text][scene] = TutorialLevelStatus.Incompleted;
      }
      foreach (var scene in lockedScenes)
      {
        TutorialManager_old.instance.tutorialProgression[tutorialName.text][scene] = TutorialLevelStatus.Locked;
      }
    }
  }
}
