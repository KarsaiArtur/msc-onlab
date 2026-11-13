using System;

public class TutorialModeToggledEventArgs : EventArgs
{
    public bool isEditorMode;

    public TutorialModeToggledEventArgs(bool isEditorMode)
    {
        this.isEditorMode = isEditorMode;
    }
}