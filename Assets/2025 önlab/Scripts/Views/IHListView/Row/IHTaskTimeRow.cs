using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class IHTaskTimeRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI taskNameText;
    [SerializeField] TextMeshProUGUI timeText;

    void Awake()
    {

    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHViewElement)
        {
            BuildRow();
        }
        else
        {
            Debug.LogError("IHPlacementRow csak  elemekkel használható!");
        }
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        return null;
    }

    private void BuildRow()
    {

    }
}
