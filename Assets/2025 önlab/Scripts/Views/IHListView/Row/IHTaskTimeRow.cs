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
        if (element is IHTaskTime taskTime)
        {
            BuildRow(taskTime);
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

    private void BuildRow(IHTaskTime taskTime)
    {
        taskNameText.text = taskTime.taskName;
        int minutes = (int)(taskTime.timeInSeconds / 60);
        int seconds = (int)(taskTime.timeInSeconds % 60);
        int milliseconds = (int)((taskTime.timeInSeconds % 1) * 1000);
        timeText.text = $"{minutes:D2}:{seconds:D2}.{milliseconds:D3}";
    }
}
