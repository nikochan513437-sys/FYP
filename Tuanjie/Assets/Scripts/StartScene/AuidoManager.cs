using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource moveAudioSource;

    public AudioClip cargoMoveClip;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        if (moveAudioSource != null)
        {
            moveAudioSource.clip = cargoMoveClip;
            moveAudioSource.loop = true;
            moveAudioSource.playOnAwake = false;
            moveAudioSource.Stop();
        }
    }

    public void PlayMoveSound()

    {
        if (moveAudioSource.clip != cargoMoveClip) {
            moveAudioSource.clip = cargoMoveClip;
        }
        if (moveAudioSource != null && !moveAudioSource.isPlaying)
        {
            moveAudioSource.Play();
        }
    }

    public void StopMoveSound()
    {
        if (moveAudioSource != null && moveAudioSource.isPlaying)
        {
            moveAudioSource.Stop();
        }
    }
}