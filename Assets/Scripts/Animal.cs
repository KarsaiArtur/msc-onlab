using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Animal : ItemObject
{
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] Transform followPlayer;
    Transform cam;

    void Start()
    {
        AnimalData.LoadJson();
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        Vector3 direction = cam.transform.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
        textField.text = ItemName;
    }

    void LateUpdate()
    {
        Vector3 targetPosition = followPlayer.position + cam.forward;

        targetPosition.y = followPlayer.position.y;

        followPlayer.LookAt(targetPosition);
    }
}
