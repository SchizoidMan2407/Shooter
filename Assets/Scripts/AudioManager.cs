using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; // Singleton instance

    private void Awake()
    {
        instance = this;
    }

    public void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        StartCoroutine(PlaySFXCoroutine(audioClip, volume));
    }

    private IEnumerator PlaySFXCoroutine(AudioClip audioClip, float volume)
    {
        // Dynamically add an AudioSource component to the AudioManager object
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();

        // Wait for twice the duration of the audio clip before destroying the component
        yield return new WaitForSeconds(audioClip.length * 2f);

        Destroy(audioSource);
    }
}