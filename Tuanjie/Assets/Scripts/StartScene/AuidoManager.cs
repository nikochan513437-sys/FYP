using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource moveAudioSource;

    private void Awake()
    {
        if (instance != this)
        {
            Destroy(gameObject);
        }
        if (moveAudioSource != null)
        {
            moveAudioSource.loop = true;
            moveAudioSource.playOnAwake = false;
            moveAudioSource.Stop();
        }
    }

    public void PlayMoveSound()
    {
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