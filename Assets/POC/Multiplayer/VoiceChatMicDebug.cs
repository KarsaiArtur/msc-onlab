
using System.Collections;
using UnityEngine;
using MetaVoiceChat.Input.Mic;
using System.Linq;

public class VoiceChatMicDebug : MonoBehaviour
{
    [SerializeField] private VcMicAudioInput micInput;
    [SerializeField] private AudioSource audioSource;

    private IEnumerator Start()
    {
        while (micInput == null || !micInput.IsInitialized)
            yield return null;

        //Debug.Log("=== AVAILABLE MICROPHONES ===");

        var selectedDevice = micInput.Mic.Devices.FirstOrDefault();
        foreach (var device in micInput.Mic.Devices)
        {
            //Debug.Log($"Microphone: {device}");
            if (device.ToLower().Contains("broadcast"))
                selectedDevice = device;
        }
        micInput.SetSelectedDevice(selectedDevice);
        audioSource.volume = 4f;

        //Debug.Log($"ACTIVE MICROPHONE: {micInput.ActiveDevice}");
    }
}