using System.Collections;
using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioSource activationSound;
    public AudioSource loopSound;
    public AudioSource deactivationSound;

    private bool isPlayingLoop = false;

    public void PlayActivationSound()
    {
        if (activationSound != null && !isPlayingLoop)
        {
            StartCoroutine(PlayActivationAndStartLoop());
        }
    }

    private IEnumerator PlayActivationAndStartLoop()
    {
        isPlayingLoop = true;

        activationSound.Play();

        yield return new WaitForSeconds(activationSound.clip.length);

        if (loopSound != null)
        {
            loopSound.loop = true;
            loopSound.Play();
        }
    }

    public void PlayDeactivationSound()
    {
        if (deactivationSound != null && isPlayingLoop)
        {
            if (loopSound.isPlaying)
                loopSound.Stop();

            deactivationSound.Play();
            isPlayingLoop = false;
        }
    }
}