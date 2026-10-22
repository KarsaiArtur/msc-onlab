using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHFriendTabButton : IHTabButton
{
    [SerializeField] TextMeshProUGUI countText;
    [SerializeField] GameObject countTextBackground;
    [SerializeField] Button button;
    FriendTabCountType countType;

    public FriendsPresenter friendsPresenter
    {
        get
        {
            return AppInit.Instance.FriendsPresenter;
        }
    }

    public override void Initialize(string buttonName, Sprite buttonIcon, Action onClick)
    {
        base.Initialize(buttonName, buttonIcon, () =>
        {
            friendsPresenter.ClearSearchText();
            onClick?.Invoke();
        });
        countType = GetCountTypeFromButtonName(buttonName);
        
        countTextBackground.gameObject.SetActive(countType != FriendTabCountType.NONE);
        countText.text = "0";
        InitListeners();
    }

    FriendTabCountType GetCountTypeFromButtonName(string buttonName)
    {
        switch (buttonName)
        {
            case "Friends":
                return FriendTabCountType.FRIENDS;

            case "Pending invites":
                return FriendTabCountType.PENDING;

            case "Incoming invites":
                return FriendTabCountType.INCOMING;

            default:
                return FriendTabCountType.NONE;
        }
    }

    private void UpdateCount()
    {
        countText.text = friendsPresenter.GetCount(countType).ToString();
    }

    private void OnCountsChanged(EventArgs args)
    {
        UpdateCount();
    }

    private void InitListeners()
    {
        friendsPresenter.AddListenerOnCountsChanged(OnCountsChanged);
    }

    public void DisposeListeners()
    {
        friendsPresenter.RemoveListenerOnCountsChanged(OnCountsChanged);
    }

    void OnDestroy()
    {
        DisposeListeners();
    }
}