using System;

public class CustomObjectSetEventArgs : EventArgs
{
    public CustomObjectListItemDto customObjectDto;

    public CustomObjectSetEventArgs(CustomObjectListItemDto customObjectDto)
    {
        this.customObjectDto = customObjectDto;
    }
}