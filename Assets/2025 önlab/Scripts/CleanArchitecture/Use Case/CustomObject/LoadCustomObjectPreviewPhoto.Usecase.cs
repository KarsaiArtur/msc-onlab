using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class LoadCustomObjectPreviewPhotoUsecase
{
    public event Action<CustomObjectPreviewPhotoLoadedEventArgs> OnSelectedCustomObjectPreviewPhotoLoaded;
    public event Action<CustomObjectPreviewPhotoLoadedEventArgs> OnCustomObjectPreviewPhotoLoaded;

    private readonly ICustomObjectService _service;

    public LoadCustomObjectPreviewPhotoUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task LoadCustomObjectPreviews(List<CustomObjectListItemDto> customObjectDtos)
    {
        using var semaphore = new SemaphoreSlim(2);

        var tasks = customObjectDtos
            .Where(dto => dto.hasPhoto)
            .Select(async dto =>
            {
                await semaphore.WaitAsync();

                try
                {
                    var sprite = await _service.LoadCustomObjectPreview(dto._id);

                    OnCustomObjectPreviewPhotoLoaded?.Invoke(
                        new CustomObjectPreviewPhotoLoadedEventArgs(dto._id, sprite)
                    );
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Failed to load custom object preview {dto._id}: {ex.Message}");
                }
                finally
                {
                    semaphore.Release();
                }
            });

        await Task.WhenAll(tasks);
    }

    public async Task LoadCustomObjectPreview(CustomObjectListItemDto customObjectDto)
    {
        try
        {
            _service.ClearPreviewImage();

            if (!customObjectDto.hasPhoto)
            {
                OnSelectedCustomObjectPreviewPhotoLoaded?.Invoke(
                    new CustomObjectPreviewPhotoLoadedEventArgs(customObjectDto._id, null)
                );

                return;
            }

            var sprite = await _service.LoadCustomObjectPreview(
                customObjectDto._id,
                true
            );

            OnSelectedCustomObjectPreviewPhotoLoaded?.Invoke(
                new CustomObjectPreviewPhotoLoadedEventArgs(customObjectDto._id, sprite)
            );
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load custom object preview {customObjectDto._id}: {ex}");
        }
    }

    public void OnChange(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        OnCustomObjectPreviewPhotoLoaded += listener;
    }

    public void OnSelectedCustomObjectPreviewPhotoChanged(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        OnSelectedCustomObjectPreviewPhotoLoaded += listener;
    }

    public void RemoveListener(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        OnCustomObjectPreviewPhotoLoaded -= listener;
    }

    public void RemoveSelectedCustomObjectPreviewPhotoLoadedListener(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        OnSelectedCustomObjectPreviewPhotoLoaded -= listener;
    }
}