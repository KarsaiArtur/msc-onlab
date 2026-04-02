using System;

public class GetSelectedTutorialObjectDto
{
    public int index;
    public string objectId;

    public GetSelectedTutorialObjectDto(int index, string objectId)
    {
        this.index = index;
        this.objectId = objectId;
    }
}