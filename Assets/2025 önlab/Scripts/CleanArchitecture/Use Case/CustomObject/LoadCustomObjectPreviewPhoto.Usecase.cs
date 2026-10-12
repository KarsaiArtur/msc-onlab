using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class LoadCustomObjectPreviewPhotoUsecase
{
    public event Action<CustomObjectPreviewPhotoLoadedEventArgs> OnCustomObjectPreviewPhotoLoaded;
    private readonly ICustomObjectService _service;
    public LoadCustomObjectPreviewPhotoUsecase(ICustomObjectService service)
    {
        _service = service;
    }

 public async Task LoadCustomObjectPreviews(List<string> customObjectIds)
    {
        using var semaphore = new SemaphoreSlim(2);

        var tasks = customObjectIds.Select(async id =>
        {
            await semaphore.WaitAsync();

            try
            {
                var sprite = await _service.LoadCustomObjectPreview(id);

                OnCustomObjectPreviewPhotoLoaded?.Invoke(
                    new CustomObjectPreviewPhotoLoadedEventArgs(id, sprite)
                );
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to load preview {id}: {ex.Message}");
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
    }
    
    public void OnChange(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        OnCustomObjectPreviewPhotoLoaded += listener;
    }

    public void RemoveListener(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        OnCustomObjectPreviewPhotoLoaded -= listener;
    }
}