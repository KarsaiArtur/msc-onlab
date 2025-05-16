using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class InfoHub : MonoBehaviour
{
    [SerializeField] MainCategory[] mainCategories;
    [SerializeField] Transform mainCategoriesPanel;
    [SerializeField] Transform itemsPanel;
    [SerializeField] Color defaultCategoryColor;
    [SerializeField] Color activeCategoryColor;
    [SerializeField] Color defaultCategoryTitleColor;
    [SerializeField] Color activeCategoryTitleColor;
    [SerializeField] List<Button> tabs;
    [SerializeField] GameObject tabBackground;
    [SerializeField] GameObject windowsPanel;
    [SerializeField] Tutorials tutorialWindow;
    [SerializeField] RectTransform background;
    GameObject currentWindow;
    XRGrabInteractable xRGrabInteractable;

    public void OnGrab(SelectEnterEventArgs args)
    {
        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {
            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                if(background.localPosition.x < 0){
                    background.localPosition = new Vector3(background.localPosition.x + background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                if(background.localPosition.x > 0){
                    background.localPosition = new Vector3(background.localPosition.x - background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
        }
    }

    void Awake()
    {
        xRGrabInteractable = GetComponentInParent<XRGrabInteractable>();
        foreach(var mainCategory in mainCategories){
            var newMainCategory = Instantiate(mainCategory);
            newMainCategory.transform.SetParent(mainCategoriesPanel);
            AddOnClickEvent(newMainCategory);
            newMainCategory.transform.localScale = new Vector3(1,1,1);
            newMainCategory.transform.localRotation = new Quaternion(0,0,0,0);
            newMainCategory.transform.localPosition = new Vector3(0,0,0);
        }

        foreach(var tab in tabs){
            tab.onClick.AddListener(() => SelectTab(tab));
        }
    }

    public void SelectTab(Button tab){
        var pos = tab.transform.localPosition.x;
        tabBackground.transform.DOLocalMoveX(pos,0.2f);
        currentWindow ??= windowsPanel.transform.GetChild(0).gameObject;
        currentWindow.SetActive(false);
        currentWindow = windowsPanel.transform.GetChild(tabs.IndexOf(tab)).gameObject;
        currentWindow.SetActive(true);
    }

    void AddOnClickEvent(MainCategory mainCategory){
        mainCategory.GetComponent<Button>().onClick.AddListener(() => {
            foreach(var item in itemsPanel.GetComponentsInChildren<Item>()){
                Destroy(item.gameObject);
            }

            foreach(var mainCategoryObject in mainCategoriesPanel.GetComponentsInChildren<MainCategory>()){
                mainCategoryObject.GetComponent<Image>().color = defaultCategoryColor;
                mainCategoryObject.GetComponentInChildren<TextMeshProUGUI>().color = defaultCategoryTitleColor;
            }
            mainCategory.GetComponent<Image>().color = activeCategoryColor;
            mainCategory.GetComponentInChildren<TextMeshProUGUI>().color = activeCategoryTitleColor;

            foreach(var item in mainCategory.GetItems()){
                var newItem = Instantiate(item);
                newItem.GetComponent<Button>().onClick.AddListener(() => {
                    foreach(var itemObject in itemsPanel.GetComponentsInChildren<Item>()){
                        itemObject.GetComponent<Image>().color = defaultCategoryColor;
                        itemObject.GetComponentInChildren<TextMeshProUGUI>().color = defaultCategoryTitleColor;
                    }
                    newItem.GetComponent<Image>().color = activeCategoryColor;
                    newItem.GetComponentInChildren<TextMeshProUGUI>().color = activeCategoryTitleColor;
                });
                newItem.transform.SetParent(itemsPanel);
                newItem.transform.localScale = new Vector3(1,1,1);
                newItem.transform.localRotation = new Quaternion(0,0,0,0);
                newItem.transform.localPosition = new Vector3(0,0,0);
            }
        });
    }

    public void CreateOrUpdateTutorials(string tutorialItemCategory){
        var items = mainCategories.Where((e) => e.GetName().Equals(tutorialItemCategory)).First().GetItems().ToList();

        tutorialWindow.initializeOrUpdateTutorials(items);
    }
}
