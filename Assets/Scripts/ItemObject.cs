using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] protected TextMeshProUGUI textField;
    [SerializeField] protected Transform followPlayer;
    [SerializeField] protected Transform infoButtonsPanel;
    [SerializeField] protected InfoButton infoButtonPrefab;
    [SerializeField] protected Transform interactiveButtonsPanel;
    [SerializeField] protected InteractiveButton interactiveButtonPrefab;
    public Dictionary<string, object> itemProperties;
    public string ItemName { set; get; }
    Transform cam;
    virtual public void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        Vector3 direction = cam.transform.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void LateUpdate()
    {
        Vector3 targetPosition = followPlayer.position + cam.forward;

        targetPosition.y = followPlayer.position.y;

        followPlayer.LookAt(targetPosition);
    }
    virtual public void InitProperties()
    {
        itemProperties = new Dictionary<string, object>();
    }
}
