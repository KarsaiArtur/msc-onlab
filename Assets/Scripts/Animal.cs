using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Animal : ItemObject
{
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] Canvas canvas;
    Transform cam;

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        Vector3 direction = cam.transform.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
        textField.text = ItemName;
    }

    void LateUpdate()
    {
        canvas.transform.LookAt(canvas.transform.position + cam.forward);
    }
}
