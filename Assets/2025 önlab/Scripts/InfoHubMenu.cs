using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoHubMenu : MonoBehaviour
{
    [SerializeField] List<InfoHubView> views = new List<InfoHubView>();
    [SerializeField] InfoHub infoHub;
    [SerializeField] Button menuButtonPrefab;


    void Start()
    {
        foreach (var view in views)
        {
            var tempView = Instantiate(view);
            var viewButton = Instantiate(menuButtonPrefab);
            viewButton.gameObject.transform.SetParent(gameObject.transform);
            Utilities.ResetTransform(viewButton.transform, view.transform);
            tempView.SetOnSelect(viewButton, () => infoHub.SetView(tempView));
        }
    }
}
