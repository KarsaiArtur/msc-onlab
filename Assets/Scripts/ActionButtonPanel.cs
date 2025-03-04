using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionButtonPanel : MonoBehaviour
{
    [SerializeField] ActionButton[] mainActionButtons;
    public List<ActionButton> currentButtons;
    void Start()
    {
        CreatemainActionButtons();
    }

    public void CreatemainActionButtons(){
        foreach(var actionButton in currentButtons){
            Destroy(actionButton.gameObject);
        }
        foreach(var actionButton in mainActionButtons){
            var newActionButton = Instantiate(actionButton);
            newActionButton.transform.SetParent(transform);
            newActionButton.transform.localScale = new Vector3(1,1,1);
            newActionButton.transform.localRotation = new Quaternion(0,0,0,0);
            newActionButton.transform.localPosition = new Vector3(0,0,0);
        }
    }
}
