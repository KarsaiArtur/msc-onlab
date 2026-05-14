using System;

public class UserLoggedinEventArgs : EventArgs
{
    public string errorMessage;
    public bool success;
    public UserLoggedinEventArgs(bool success, string errorMessage)
    {
        this.success = success;
        this.errorMessage = errorMessage;
    }
}