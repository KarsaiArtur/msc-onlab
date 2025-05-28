using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class InteractiveButton : MonoBehaviour
{
    protected Transform cam;
    protected ItemObject itemObject;
    protected InteractionButtonData infoButtonData;
    protected bool isDisabled = false;

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
    }
    void LateUpdate()
    {
        Vector3 direction = transform.position + cam.forward;

        transform.LookAt(direction);
    }

    public virtual void OnValueChanged(bool value)
    {
        
    }

    public void SetData(InteractionButtonData infoButtonData, ItemObject itemObject){
        this.itemObject = itemObject;
        this.infoButtonData = infoButtonData;
    }
}