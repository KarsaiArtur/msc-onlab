using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendsForInviteSearchBar : MonoBehaviour
{
    [SerializeField] private CustomInput searchInputField;
    [SerializeField] private Button cancelButton;
    [SerializeField] private float debounceTime = 0.5f;

    private Coroutine searchCoroutine;

    public PartyPresenter partyPresenter =>
        AppInit.Instance.PartyPresenter;

    private void Awake()
    {
        searchInputField.onValueChanged.AddListener(OnValueChanged);
        cancelButton.onClick.AddListener(CancelSearch);

        cancelButton.gameObject.SetActive(
            !string.IsNullOrEmpty(searchInputField.text)
        );
    }

    private void OnEnable()
    {
        partyPresenter.AddListenerOnSearchTextCleared(OnSearchTextCleared);
    }

    private void OnValueChanged(string searchText)
    {
        cancelButton.gameObject.SetActive(
            !string.IsNullOrEmpty(searchText)
        );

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
        partyPresenter.SetSearchText(searchText);
    }

    private void CancelSearch()
    {
        Clear();
    }

    public void Clear()
    {
        partyPresenter.ClearSearchText();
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

    private void OnDisable()
    {
        partyPresenter.RemoveListenerOnSearchTextCleared(OnSearchTextCleared);

        if (searchCoroutine != null)
        {
            StopCoroutine(searchCoroutine);
            searchCoroutine = null;
        }
    }

    private void OnDestroy()
    {
        searchInputField.onValueChanged.RemoveListener(OnValueChanged);
        cancelButton.onClick.RemoveListener(CancelSearch);
    }
}