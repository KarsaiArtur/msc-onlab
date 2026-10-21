using Newtonsoft.Json;
using System.Collections.Generic;

public class TutorialTimeData
{
    public string _id { get; set; }
    public string tutorialId { get; set; }
    public List<string> playerIds = new List<string>();
    public double timeInSeconds;

    public TutorialTimeData(string id, string tutorialId, List<string> playerIds, double timeInSeconds)
    {
        this._id = id;
        this.tutorialId = tutorialId;
        this.playerIds = playerIds;
        this.timeInSeconds = timeInSeconds;
    }
}