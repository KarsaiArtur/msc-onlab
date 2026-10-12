using System.Threading.Tasks;
using UnityEngine;

public interface IScreenshotService
{
    Task<byte[]> Capture(Camera camera, int width = 1024, int height = 576);
}