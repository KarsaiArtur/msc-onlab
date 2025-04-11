using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InfoHub : MonoBehaviour
{
    [SerializeField] MainCategory[] mainCategories;
    [SerializeField] Transform mainCategoriesPanel;
    [SerializeField] Transform itemsPanel;

    void Start()
    {
        foreach(var mainCategory in mainCategories){
            var newMainCategory = Instantiate(mainCategory);
            newMainCategory.transform.SetParent(mainCategoriesPanel);
            AddOnClickEvent(newMainCategory);
            newMainCategory.transform.localScale = new Vector3(1,1,1);
            newMainCategory.transform.localRotation = new Quaternion(0,0,0,0);
            newMainCategory.transform.localPosition = new Vector3(0,0,0);
        }
    }

    void Update()
    {
        
    }

    void AddOnClickEvent(MainCategory mainCategory){
        mainCategory.GetComponent<Button>().onClick.AddListener(() => {
            foreach(var item in itemsPanel.GetComponentsInChildren<Item>()){
                Destroy(item.gameObject);
            }

            foreach(var item in mainCategory.GetItems()){
                var newItem = Instantiate(item);
                newItem.transform.SetParent(itemsPanel);
                newItem.transform.localScale = new Vector3(1,1,1);
                newItem.transform.localRotation = new Quaternion(0,0,0,0);
                newItem.transform.localPosition = new Vector3(0,0,0);
            }
        });
    }

    public void SwitchScene()
    {
        SceneManager.LoadScene("tutorial2");
    }
}
