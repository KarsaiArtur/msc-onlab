using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class InfoHub_old : MonoBehaviour
{
    [SerializeField] MainCategory[] _mainCategories;
    public static List<MainCategory> mainCategories;
    [SerializeField] List<Button> tabs;
    [SerializeField] GameObject tabBackground;
    [SerializeField] GameObject windowsPanel;
    [SerializeField] RectTransform background;
    GameObject currentWindow;
    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable xRGrabInteractable;
    [SerializeField] Window[] windows;

    public void OnGrab(SelectEnterEventArgs args)
    {
        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {
            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                if (background.localPosition.x < 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x + background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                if (background.localPosition.x > 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x - background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
        }
    }

    void Awake()
    {
        mainCategories = new List<MainCategory>();
        mainCategories.AddRange(_mainCategories);
        xRGrabInteractable = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        for (int i = 0; i < windows.Length; i++)
        {
            var newWindow = Instantiate(windows[i]);
            newWindow.transform.SetParent(windowsPanel.transform);
            newWindow.transform.localScale = windows[i].transform.localScale;
            newWindow.transform.localRotation = windows[i].transform.localRotation;
            newWindow.transform.localPosition = windows[i].transform.localPosition;
            windows[i] = newWindow;

            if (i == 0)
            {
                newWindow.gameObject.SetActive(true);
            }
            else
            {
                newWindow.gameObject.SetActive(false);
            }
        }

        foreach (var tab in tabs)
        {
            tab.onClick.AddListener(() => SelectTab(tab));
        }
    }

    public void SelectTab(Button tab)
    {
        var pos = tab.transform.localPosition.x;
        tabBackground.transform.DOLocalMoveX(pos, 0.2f);
        currentWindow ??= windowsPanel.transform.GetChild(0).gameObject;
        currentWindow.SetActive(false);
        currentWindow = windowsPanel.transform.GetChild(tabs.IndexOf(tab)).gameObject;
        currentWindow.SetActive(true);
    }

    public void OnGrab()
    {
        TutorialManager_old.instance.grabbedInfoHub = this;
        foreach (var window in windows)
        {
            window.OnGrab();
        }
    }

    public void OnTutorialComplete()
    {
        foreach (var window in windows)
        {
            window.OnTutorialComplete();
        }
    }
}
