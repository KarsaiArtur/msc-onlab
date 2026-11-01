using System;
using System.Collections.Generic;

public class IHTutorialTimeLeaderboardItem: IHViewElement
{
    public int rank;
    public List<CachedUserData> players;
    public double timeInSeconds;
    public DateTime createdAt;
    public string tutorialTimeId;
    public string tutorialId;

    public IHTutorialTimeLeaderboardItem() { }

    public IHTutorialTimeLeaderboardItem(string tutorialTimeId, int rank, List<CachedUserData> players, double timeInSeconds, DateTime createdAt, string tutorialId)
    {
        this.tutorialTimeId = tutorialTimeId;
        this.rank = rank;
        this.players = players;
        this.timeInSeconds = timeInSeconds;
        this.createdAt = createdAt;
        this.tutorialId = tutorialId;
    }

    public TutorialTimeLeaderboardItemDto ToDto()
    {
        return new TutorialTimeLeaderboardItemDto
        (
            tutorialTimeId,
            rank,
            players,
            timeInSeconds,
            createdAt
        );
    }

    public static IHTutorialTimeLeaderboardItem FromDto(TutorialTimeLeaderboardItemDto dto)
    {
        return new IHTutorialTimeLeaderboardItem
        (
            dto.tutorialTimeId,
            dto.rank,
            dto.players,
            dto.timeInSeconds,
            dto.createdAt,
            null
        );
    }
}