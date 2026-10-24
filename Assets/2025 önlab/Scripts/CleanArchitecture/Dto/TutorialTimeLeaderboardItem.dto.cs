using System;
using System.Collections.Generic;

public class TutorialTimeLeaderboardItemDto
{
    public string tutorialTimeId;
    public int rank;
    public List<CachedUserData> players;
    public double timeInSeconds;
    public DateTime createdAt;

    public TutorialTimeLeaderboardItemDto() { }

    public TutorialTimeLeaderboardItemDto(string tutorialTimeId, int rank, List<CachedUserData> players, double timeInSeconds, DateTime createdAt)
    {
        this.tutorialTimeId = tutorialTimeId;
        this.rank = rank;
        this.players = players;
        this.timeInSeconds = timeInSeconds;
        this.createdAt = createdAt;
    }
}