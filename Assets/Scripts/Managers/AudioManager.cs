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
        musicSource.volume = volume;
        musicSource.Play();
        yield return new WaitForSeconds(clip.length);
    }

    public IEnumerator PlaySFXCoroutine(AudioClip clip, float volume = 1f)
    {
        sfxSource.PlayOneShot(clip, volume);
        yield return new WaitForSeconds(clip.length);
    }

    public IEnumerator FadeIn(AudioSource source, float duration)
    {
        yield return StartCoroutine(FadeIn(source, source.volume, duration));
    }

    public IEnumerator FadeIn(AudioSource audioSource, float targetVolume, float duration)
    {
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(0, targetVolume, elapsed / duration);
            yield return null;
        }

        audioSource.volume = targetVolume;
        audioSource.Stop();
    }

    public IEnumerator FadeOut(AudioSource source, float duration)
    {
        yield return StartCoroutine(FadeOut(source, source.volume, duration));
    }

    public IEnumerator FadeOut(AudioSource audioSource, float targetVolume, float duration)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }

        audioSource.volume = 0;
        audioSource.Stop();
    }
}
