using System;
using Newtonsoft.Json;

[Serializable]
public class PartyInviteDto
{
    public string partyInviteId;
    public CachedUserData user;
    public string partyCode;
    public string tutorialTitle;
}