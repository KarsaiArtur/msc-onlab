using System.Threading.Tasks;
using UnityEngine;

public class ScreenshotService : IScreenshotService
{
    public async Task<byte[]> Capture(Camera camera, int width = 1024, int height = 576)
    {
        if (camera == null)
            return null;

        await Awaitable.EndOfFrameAsync();

        var renderTexture = new RenderTexture(width, height, 24);
        var texture = new Texture2D(width, height, TextureFormat.RGB24, false);

        var previousTarget = camera.targetTexture;
        var previousActive = RenderTexture.active;

        try
        {
            camera.targetTexture = renderTexture;
            camera.Render();

            RenderTexture.active = renderTexture;

            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();

            return texture.EncodeToPNG();
        }
        finally
        {
            camera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;

            renderTexture.Release();
            Object.Destroy(renderTexture);
            Object.Destroy(texture);
        }
    }
}