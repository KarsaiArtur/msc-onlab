using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHFriendViewSearchBar : MonoBehaviour
{
    [SerializeField] CustomInput searchInputField;
    [SerializeField] Button cancelButton;
    [SerializeField] float debounceTime = 0.5f;

    Coroutine searchCoroutine;

    public FriendsPresenter friendsPresenter
    {
        get
        {
            return AppInit.Instance.FriendsPresenter;
        }
    }

    void Awake()
    {
        searchInputField.onValueChanged.AddListener(OnValueChanged);
        cancelButton.onClick.AddListener(CancelSearch);

        cancelButton.gameObject.SetActive(!string.IsNullOrEmpty(searchInputField.text));
    }

    void OnEnable()
    {
        friendsPresenter.AddListenerOnSearchTextCleared(OnSearchTextCleared);
    }

    private void OnValueChanged(string searchText)
    {
        cancelButton.gameObject.SetActive(!string.IsNullOrEmpty(searchText));

        if (searchCoroutine != null)
        {
            StopCoroutine(searchCoroutine);
            searchCoroutine = null;
        }

        searchCoroutine = StartCoroutine(DebounceSearch(searchText));
    }

    private IEnumerator DebounceSearch(string searchText)
    {
        yield return new WaitForSecondsRealtime(debounceTime);

        searchCoroutine = null;
        friendsPresenter.SetSearchText(searchText);
    }

    private void CancelSearch()
    {
        Clear();
    }

    public void Clear()
    {
        friendsPresenter.ClearSearchText();
    }

    private void OnSearchTextCleared(EventArgs args)
    {
        ClearInput();
    }

    private void ClearInput()
    {
        if (searchCoroutine != null)
        {
            StopCoroutine(searchCoroutine);
            searchCoroutine = null;
        }

        searchInputField.Clear();
        cancelButton.gameObject.SetActive(false);
    }

    void OnDisable()
    {
        friendsPresenter.RemoveListenerOnSearchTextCleared(OnSearchTextCleared);

        if (searchCoroutine != null)
        {
            StopCoroutine(searchCoroutine);
            searchCoroutine = null;
        }
    }

    void OnDestroy()
    {
        searchInputField.onValueChanged.RemoveListener(OnValueChanged);
        cancelButton.onClick.RemoveListener(CancelSearch);
    }
}