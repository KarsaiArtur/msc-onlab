using Mirror;

public static class PartyLeaveManager
{
    public static void Leave()
    {
        if (NetworkServer.active && NetworkClient.isConnected)
        {
            // Host (party leader)
            NetworkManager.singleton.StopHost();
        }
        else if (NetworkClient.isConnected)
        {
            // Kliens
            var player = NetworkClient.localPlayer.GetComponent<TestPlayer>();
            player.CmdRemovePlayer(player.playerId);
        }
    }
}