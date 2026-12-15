using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip, 2f);
    }

    public IEnumerator PlayMusicCoroutine(AudioClip clip, float volume = 1f)
    {
        musicSource.clip = clip;
        musicSource.volume = volume * 0.1f;
        musicSource.Play();
        yield break;
    }

    public IEnumerator PlaySFXCoroutine(AudioClip clip, float volume = 1f)
    {
        sfxSource.PlayOneShot(clip, volume * 0.1f);
        yield break;
    }

    public IEnumerator FadeOut(AudioSource audioSource, float duration)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(startVolume, 0, elapsed / duration);
            yield return null;
        }

        audioSource.volume = 0;
        audioSource.Stop();
    }
}
