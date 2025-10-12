using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoHubMenu : MonoBehaviour
{
    [SerializeField] List<InfoHubView> views = new List<InfoHubView>();
    [SerializeField] InfoHub infoHub;
    [SerializeField] SwitchViewButton menuButtonPrefab;
    InfoHubView currentView;


    void Start()
    {
        foreach (var view in views)
        {
            var viewButton = Instantiate(menuButtonPrefab, gameObject.transform);
            Utilities.ResetTransform(viewButton.transform, view.transform);
        }
    }
}
