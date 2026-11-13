using System;

public class PrivateLobbyToggledEventArgs : EventArgs
{
    public bool isPrivateLobby;

    public PrivateLobbyToggledEventArgs(bool isPrivateLobby)
    {
        this.isPrivateLobby = isPrivateLobby;
    }
}