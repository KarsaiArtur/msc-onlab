public interface IInteractiveObjectService
{
    SelectedChangedEventArgs SelectTutorialObject(string objectId);
    SelectedChangedEventArgs SelectTargetArea(string objectId);
    InteractiveObjectDto GetSelectedTutorialObject();
}