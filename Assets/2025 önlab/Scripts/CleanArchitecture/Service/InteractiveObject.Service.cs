

using System.Linq;
using UnityEngine;

public class InteractiveObjectService : IInteractiveObjectService
{
    private Repository<TutorialObjectDto> _tutorialObjectRepository;
    private Repository<TargetAreaDto> _targetAreaRepository;

    public InteractiveObjectService(Repository<TutorialObjectDto> tutorialObjectRepository, Repository<TargetAreaDto> targetAreaRepository)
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
            if ((item.id != objectId || isObjectIdNull) && item.isSelected)
            {
                item.isSelected = false;
            } else if (item.id == objectId && !isObjectIdNull)
            {
                item.isSelected = true;
            }
            return item;
        });

        var index = _tutorialObjectRepository.GetIndexByFilter(item => item.id == objectId);


        return new SelectedChangedEventArgs(objectId, index, false);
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
            if ((item.id != objectId || isObjectIdNull) && item.isSelected)
            {
                item.isSelected = false;
            } else if (item.id == objectId && !isObjectIdNull)
            {
                item.isSelected = true;
            }
            return item;
        });
        return new SelectedChangedEventArgs(objectId, -1, true);
    }

    public InteractiveObjectDto GetSelectedTutorialObject()
    {
        var selectedTutorialObject = _tutorialObjectRepository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();

        if (selectedTutorialObject != null)
            return new InteractiveObjectDto(selectedTutorialObject.id, false);

        var selectedTargetArea = _targetAreaRepository.GetItemsByFilter(item => item.isSelected).FirstOrDefault();
        
        if (selectedTargetArea == null)
            return null;

        return new InteractiveObjectDto(selectedTargetArea.id, true);
    }
}