using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    [SerializeField] string itemName;
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] ItemObject itemPrefab;
    float time = 0f;

    void Start()
    {
        textField.text = itemName;
    }

    void Update()
    {
        time += Time.deltaTime;
    }

    public void Spawn()
    {
        if (time > 1)
        {
            Vector3 camPos = Camera.main.transform.position;
            var camDir = Camera.main.transform.forward;
            var pos = camPos + camDir;
            var itemObject = Instantiate(itemPrefab, new Vector3(pos.x, camPos.y - 0.5f, pos.z), Quaternion.identity);
            itemObject.ItemName = itemName;
            time = 0f;
        }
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
