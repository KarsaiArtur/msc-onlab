using System;
using System.Collections.Generic;

[Serializable]
public class UpdateCustomObjectScalePresetsRequestDto
{
    public List<Vector3Data> scalePresets;

    public UpdateCustomObjectScalePresetsRequestDto(
        List<Vector3Data> scalePresets)
    {
        this.scalePresets = scalePresets;
    }
}