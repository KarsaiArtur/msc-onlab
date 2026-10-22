using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialShareView : InfoHubView
{
    [SerializeField] IHListView sharedUsersListView;
    [SerializeField] TextMeshProUGUI sharedWithCountText;
    [SerializeField] TMP_InputField friendSearchInputField;
    [SerializeField] IHListView friendsListView;
    Coroutine searchCoroutine;
    int searchVersion;

    public TutorialSharePresenter tutorialSharePresenter
    {
        get
        {
            return AppInit.Instance.TutorialSharePresenter;
        }
    }

    void Awake()
    {
        friendSearchInputField.onValueChanged.AddListener(OnFriendSearchChanged);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        BuildView();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView();
    }

    private void BuildView()
    {
        BuildSharedUsers();
        BuildFriends();
    }

    private async void BuildSharedUsers()
    {
        var sharedUsers = await sharedUsersListView.GetElements();

        sharedWithCountText.text = (sharedUsers.Count - 1).ToString();
        sharedUsersListView.BuildView(sharedUsers);
    }

    private async void BuildFriends()
    {
        var version = ++searchVersion;

        var friends = await friendsListView.GetElements();
        if (version != searchVersion) return;

        friendsListView.BuildView(friends);
    }

    private void OnFriendSearchChanged(string searchText)
    {
        tutorialSharePresenter.SetFriendSearchText(searchText);

        searchVersion++;

        if (searchCoroutine != null)
            StopCoroutine(searchCoroutine);

        searchCoroutine = StartCoroutine(DebounceFriendSearch());
    }

    private IEnumerator DebounceFriendSearch()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        searchCoroutine = null;
        BuildFriends();
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        tutorialSharePresenter.AddListenerOnTutorialShared(OnTutorialShared);
        tutorialSharePresenter.AddListenerOnShareRemoved(OnShareRemoved);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        tutorialSharePresenter.RemoveListenerOnTutorialShared(OnTutorialShared);
        tutorialSharePresenter.RemoveListenerOnShareRemoved(OnShareRemoved);
    }

    public void OnTutorialShared(TutorialSharedEventArgs args)
    {
        BuildView();
    }

    public void OnShareRemoved(TutorialShareRemovedEventArgs args)
    {
        BuildView();
    }

    public override void DestroyView()
    {
        sharedUsersListView.DestroyView();
        friendsListView.DestroyView();
        base.DestroyView();
    }
}