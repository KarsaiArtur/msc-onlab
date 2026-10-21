
public class TaskTimeDto : IData
{
    public string id;
    string IData.id => id;
    public string taskId;
    public double timeInSeconds;

    public TaskTimeDto() { }

    public TaskTimeDto(string id, string taskId, double timeInSeconds)
    {
        this.id = id;
        this.taskId = taskId;
        this.timeInSeconds = timeInSeconds;
    }
    public TaskTimeData ToData()
    {
        return new TaskTimeData
        (
            id,
            null,
            taskId,
            timeInSeconds
        );
    }

    public static TaskTimeDto FromData(TaskTimeData data)
    {
        return new TaskTimeDto
        (
            data._id,
            data.taskId,
            data.timeInSeconds
        );
    }
}