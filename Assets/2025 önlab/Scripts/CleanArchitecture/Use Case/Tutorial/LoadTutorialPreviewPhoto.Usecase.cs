using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class LoadTutorialPreviewPhotoUsecase
{
    public event Action<TutorialPreviewPhotoLoadedEventArgs> OnSelectedTutorialPreviewPhotoLoaded;
    public event Action<TutorialPreviewPhotoLoadedEventArgs> OnTutorialPreviewPhotoLoaded;
    private readonly ITutorialService _service;
    private readonly IPlayerService _playerService;
    public LoadTutorialPreviewPhotoUsecase(ITutorialService service, IPlayerService playerService)
    {
        _service = service;
        _playerService = playerService;
    }

    public async Task LoadTutorialPreviews(List<TutorialDto> tutorialDtos)
    {
        using var semaphore = new SemaphoreSlim(2);
        var currentPlayerId = _playerService.GetCurrentPlayer().id;

        var tasks = tutorialDtos.Select(async dto =>
        {
            await semaphore.WaitAsync();

            try
            {
                var sprite = await _service.LoadTutorialPreview(dto, currentPlayerId);

                OnTutorialPreviewPhotoLoaded?.Invoke(new TutorialPreviewPhotoLoadedEventArgs(dto.id, sprite));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to load preview {dto.id}: {ex.Message}");
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
    }

    public async Task LoadTutorialPreview(TutorialDto tutorialDto)
    {
        try
        {
            _service.ClearPendingPreviewImage();
            var currentPlayerId = _playerService.GetCurrentPlayer().id;

            var sprite = await _service.LoadTutorialPreview(
                tutorialDto,
                currentPlayerId,
                true
            );

            OnSelectedTutorialPreviewPhotoLoaded?.Invoke(
                new TutorialPreviewPhotoLoadedEventArgs(tutorialDto.id, sprite)
            );
        }
        catch (Exception ex)
        {
            Debug.LogWarning(
                $"Failed to load preview {tutorialDto.id}: {ex}"
            );
        }
    }
    
    public void OnChange(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        OnTutorialPreviewPhotoLoaded += listener;
    }

    public void OnSelectedTutorialPreviewPhotoChanged(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        OnSelectedTutorialPreviewPhotoLoaded += listener;
    }

    public void RemoveListener(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        OnTutorialPreviewPhotoLoaded -= listener;
    }

    public void RemoveSelectedTutorialPreviewPhotoLoadedListener(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        OnSelectedTutorialPreviewPhotoLoaded -= listener;
    }
}