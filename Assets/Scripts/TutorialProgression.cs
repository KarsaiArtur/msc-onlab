using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialProgression : MonoBehaviour
{
    TutorialController tutorialController;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI tutorialProgText;
    [SerializeField] TextMeshProUGUI taskProgText;

    // Start is called before the first frame update
    void Awake()
    {
        tutorialController = FindObjectOfType<TutorialController>();
    }

    // Update is called once per frame
    void Update()
    {
        descriptionText.text = tutorialController.GetDescription();
        tutorialProgText.text = "Tutorial progression: " + tutorialController.GetTutorialProg();
        taskProgText.text = "Task progression: " + tutorialController.GetTaskProg();
    }
}
