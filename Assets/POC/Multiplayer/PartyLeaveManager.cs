using Mirror;

public static class PartyLeaveManager
{
    public static void Leave()
    {
        if (NetworkServer.active && NetworkClient.isConnected)
        {
            NetworkManager.singleton.StopHost();
        }
        else if (NetworkClient.isConnected)
        {
            var player = NetworkClient.localPlayer.GetComponent<TestPlayer>();
            player.CmdRemovePlayer(player.playerId);
        }
    }
}