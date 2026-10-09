using System;
using System.Collections.Generic;

[Serializable]
public class DeletedListsData
{
    public List<string> deletedTargetAreaIds;
    public List<string> deletedTutorialObjectIds;
    public List<string> deletedTutorialTaskIds;

    public DeletedListsData()
    {
        this.deletedTargetAreaIds = new List<string>();
        this.deletedTutorialObjectIds = new List<string>();
        this.deletedTutorialTaskIds = new List<string>();
    }
}