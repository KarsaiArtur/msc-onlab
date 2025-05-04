using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainCategory : MonoBehaviour
{
    [SerializeField] Item[] items;
    [SerializeField] string categoryName;
    [SerializeField] TextMeshProUGUI textField;


    void Start()
    {
        textField.text = categoryName;
    }

    public Item[] GetItems(){
        return items;
    }
    public string GetName(){
        return categoryName;
    }
}
