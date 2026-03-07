using Meta.WitAi.TTS.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;


public class TTS : MonoBehaviour
{
    public TTSSpeaker speaker;
    void Start()
    {

        speaker.Events.OnStartSpeaking.AddListener((a, b) =>
        {
            Debug.Log("TTS STARTED");
        });

        speaker.Events.OnFinishedSpeaking.AddListener((a, b) =>
        {
            Debug.Log("TTS FINISHED");
        });
        Debug.Log("LEFUT");
        Debug.Log("speaker: " + speaker);
    }

    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("HUH");
            speaker.Speak("Testing one two three.");
        }
    }
}
