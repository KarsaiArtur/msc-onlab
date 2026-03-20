

using System.Linq;
using UnityEngine;

public class InteractiveObjectService : IInteractiveObjectService
{
    private Repository<TutorialObjectData> _tutorialObjectRepository;
    private Repository<TargetAreaData> _targetAreaRepository;

    public InteractiveObjectService(Repository<TutorialObjectData> tutorialObjectRepository, Repository<TargetAreaData> targetAreaRepository)
    {
        _tutorialObjectRepository = tutorialObjectRepository;
        _targetAreaRepository = targetAreaRepository;
    }

    public SelectedChangedEventArgs SelectTutorialObject(string objectId)
    {
        var isObjectIdNull = string.IsNullOrEmpty(objectId);

        _targetAreaRepository.UpdateByFilter(item =>
        {
            item.isSelected = false;
            return item;
        });
        _tutorialObjectRepository.UpdateByFilter(item =>
        {
            if ((item.Id != objectId || isObjectIdNull) && item.isSelected)
            {
                item.isSelected = false;
            } else if (item.Id == objectId && !isObjectIdNull)
            {
                item.isSelected = true;
            }
            return item;
        });
        return new SelectedChangedEventArgs(objectId);
    }

    public SelectedChangedEventArgs SelectTargetArea(string objectId)
    {
        var isObjectIdNull = string.IsNullOrEmpty(objectId);

        _tutorialObjectRepository.UpdateByFilter(item =>
        {
            item.isSelected = false;
            return item;
        });
        _targetAreaRepository.UpdateByFilter(item =>
        {
            if ((item.Id != objectId || isObjectIdNull) && item.isSelected)
            {
                item.isSelected = false;
            } else if (item.Id == objectId && !isObjectIdNull)
            {
                item.isSelected = true;
            }
            return item;
        });
        return new SelectedChangedEventArgs(objectId);
    }
}