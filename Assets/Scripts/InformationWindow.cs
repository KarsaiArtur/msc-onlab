using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InformationsWindow : Window
{
    [SerializeField] Transform mainCategoriesPanel;
    [SerializeField] Transform itemsPanel;
    [SerializeField] Color defaultCategoryColor;
    [SerializeField] Color activeCategoryColor;
    [SerializeField] Color defaultCategoryTitleColor;
    [SerializeField] Color activeCategoryTitleColor;

    void Start()
    {
        foreach (var mainCategory in InfoHub.mainCategories)
        {
            var newMainCategory = Instantiate(mainCategory);
            newMainCategory.transform.SetParent(mainCategoriesPanel);
            AddOnClickEvent(newMainCategory);
            newMainCategory.transform.localScale = new Vector3(1, 1, 1);
            newMainCategory.transform.localRotation = new Quaternion(0, 0, 0, 0);
            newMainCategory.transform.localPosition = new Vector3(0, 0, 0);
        }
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
                newItem.GetComponent<Button>().onClick.AddListener(() =>
                {
                    foreach (var itemObject in itemsPanel.GetComponentsInChildren<Item>())
                    {
                        itemObject.GetComponent<Image>().color = defaultCategoryColor;
                        itemObject.GetComponentInChildren<TextMeshProUGUI>().color = defaultCategoryTitleColor;
                    }
                    newItem.GetComponent<Image>().color = activeCategoryColor;
                    newItem.GetComponentInChildren<TextMeshProUGUI>().color = activeCategoryTitleColor;

                    newItem.Spawn();
                });
                newItem.transform.SetParent(itemsPanel);
                newItem.transform.localScale = new Vector3(1,1,1);
                newItem.transform.localRotation = new Quaternion(0,0,0,0);
                newItem.transform.localPosition = new Vector3(0,0,0);
            }
        });
    }
}
