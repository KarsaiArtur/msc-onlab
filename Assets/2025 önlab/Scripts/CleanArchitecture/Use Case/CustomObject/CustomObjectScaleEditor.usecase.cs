using System;
using System.Threading.Tasks;

public class CustomObjectScaleEditorUsecase
{
    private readonly ICustomObjectService _service;
    private readonly EditCustomObjectScaleUsecase _editScaleUsecase;
    private readonly UpdateCustomObjectScalePresetsUsecase _scalePresetsUsecase;

    public event Action<EventArgs> OnScaleEditorChanged;

    public CustomObjectScaleEditorUsecase(
        ICustomObjectService service,
        EditCustomObjectScaleUsecase editScaleUsecase,
        UpdateCustomObjectScalePresetsUsecase scalePresetsUsecase)
    {
        _service = service;
        _editScaleUsecase = editScaleUsecase;
        _scalePresetsUsecase = scalePresetsUsecase;
    }

    public void StartEditDefaultSize()
    {
        _service.StartScaleEdit(CustomObjectScaleEditMode.Default);
        OnScaleEditorChanged?.Invoke(EventArgs.Empty);
    }

    public void StartEditPreset(int index)
    {
        _service.StartScaleEdit(CustomObjectScaleEditMode.Preset, index);
        OnScaleEditorChanged?.Invoke(EventArgs.Empty);
    }

    public CustomObjectScaleEditMode GetEditMode()
    {
        return _service.GetScaleEditMode();
    }

    public int GetPresetIndex()
    {
        return _service.GetScaleEditPresetIndex();
    }

    public Vector3Data GetSelectedScale()
    {
        return _service.GetScaleBeingEdited();
    }

    public bool GetProportionalScale()
    {
        return _service.GetProportionalScale();
    }

    public bool ToggleProportionalScale()
    {
        var value = _service.ToggleProportionalScale();
        OnScaleEditorChanged?.Invoke(EventArgs.Empty);
        return value;
    }

    public async Task Save(Vector3Data scale)
    {
        var customObject = _service.GetCustomObject();

        if (customObject == null)
            throw new InvalidOperationException("No custom object selected.");

        var mode = _service.GetScaleEditMode();

        if (mode == CustomObjectScaleEditMode.Default)
        {
            await _editScaleUsecase.EditCustomObjectScale(customObject._id, scale);
        }
        else if (mode == CustomObjectScaleEditMode.Preset)
        {
            await _scalePresetsUsecase.EditPreset(
                customObject._id,
                _service.GetScaleEditPresetIndex(),
                scale
            );
        }
        else
        {
            throw new InvalidOperationException("Scale editor is not active.");
        }
    }

    public void Exit()
    {
        _service.ExitScaleEdit();
        OnScaleEditorChanged?.Invoke(EventArgs.Empty);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnScaleEditorChanged += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnScaleEditorChanged -= listener;
    }
}