
public class TaskTimeData
{
    public string _id { get; set; }
    public string tutorialTimeId { get; set; }
    public string taskId { get; set; }
    public double timeInSeconds;

    public TaskTimeData(string id, string tutorialTimeId, string taskId, double timeInSeconds)
    {
        this._id = id;
        this.tutorialTimeId = tutorialTimeId;
        this.taskId = taskId;
        this.timeInSeconds = timeInSeconds;
    }
}