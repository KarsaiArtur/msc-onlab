using System;
using System.Collections.Generic;

public class IHTutorialTimeLeaderboardItem: IHViewElement
{
    public string tutorialTimeId;
    public int rank;
    public List<string> playerNames;
    public List<string> playerIds;
    public double timeInSeconds;
    public DateTime createdAt;

    public IHTutorialTimeLeaderboardItem() { }

    public IHTutorialTimeLeaderboardItem(string tutorialTimeId, int rank, List<string> playerNames, List<string> playerIds, double timeInSeconds, DateTime createdAt)
    {
        this.tutorialTimeId = tutorialTimeId;
        this.rank = rank;
        this.playerNames = playerNames;
        this.playerIds = playerIds;
        this.timeInSeconds = timeInSeconds;
        this.createdAt = createdAt;
    }
}