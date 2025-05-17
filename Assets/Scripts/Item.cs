using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    [SerializeField] string itemName;
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] ItemObject itemPrefab;

    void Start()
    {
        textField.text = itemName;
        GetComponent<Button>().onClick.AddListener(Spawn);
    }

    public void Spawn()
    {
        Vector3 camPos = Camera.main.transform.position;
        var camDir = Camera.main.transform.forward;
        var pos = camPos + camDir;
        var itemObject = Instantiate(itemPrefab, new Vector3(pos.x, camPos.y - 0.5f, pos.z), Quaternion.identity);
        itemObject.ItemName = itemName;
    }

    public string GetName()
    {
        return itemName;
    }
    public Dictionary<string, object> GetItemProperties()
    {
        return itemPrefab.itemProperties;
    }

    public void InitItemProperties()
    {
        itemPrefab.InitProperties();
    }
}
