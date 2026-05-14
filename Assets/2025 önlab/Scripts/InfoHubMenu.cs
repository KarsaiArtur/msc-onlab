using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoHubMenu : MonoBehaviour
{
    [SerializeField] List<InfoHubView> views = new List<InfoHubView>();
    [SerializeField] InfoHub infoHub;
    [SerializeField] SwitchViewButton menuButtonPrefab;
    private List<SwitchViewButton> menubuttons;
    public PlayerPresenter playerPresenter 
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }


    void Start()
    {
        InitListeners();
        menubuttons = new();
        foreach (var view in views)
        {
            var viewButton = Instantiate(menuButtonPrefab, gameObject.transform);
            viewButton.SetView(view);
            Utilities.ResetTransform(viewButton.transform, view.transform);
            menubuttons.Add(viewButton);
            viewButton.AddListener(() =>
            {
                menubuttons.ForEach(b => b.SetSelected(b == viewButton));
            });
        }
        
        if (menubuttons.Count > 0)
        {
            menubuttons[0].SetSelected(true);
        }
        

        var isAuthenticated = playerPresenter.IsAuthenticated();
        if (!isAuthenticated)
        {
            this.gameObject.SetActive(false);
        }
    }

    public void OnUserLoggedin(UserLoggedinEventArgs args)
    {
        if (args.success)
        {
            this.gameObject.SetActive(true);
        }
    }

    void InitListeners()
    {
        playerPresenter.AddListenerOnUserLoggedin(OnUserLoggedin);
    }

    void OnDestroy()
    {
        playerPresenter.RemoveListenerOnUserLoggedin(OnUserLoggedin);
    }
}
