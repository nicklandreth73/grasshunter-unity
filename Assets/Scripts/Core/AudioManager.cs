using UnityEngine;
using System.Collections;

namespace GrassHunter.Core
{
    /// <summary>
    /// Manages background music and sound effects
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Settings")]
        [Range(0f, 1f)]
        [SerializeField] private float musicVolume = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float sfxVolume = 1f;

        [Header("Music Clips")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip explorationMusic;
        [SerializeField] private AudioClip combatMusic;
        [SerializeField] private AudioClip farmingMusic;

        private Coroutine fadeCoroutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Create audio sources if not assigned
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            musicSource.volume = musicVolume;
            PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        }

        public void SetSfxVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            sfxSource.volume = sfxVolume;
            PlayerPrefs.SetFloat("SfxVolume", sfxVolume);
        }

        public void PlayMusic(AudioClip clip, float fadeDuration = 1f)
        {
            if (clip == null) return;

            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(CrossfadeMusic(clip, fadeDuration));
        }

        private IEnumerator CrossfadeMusic(AudioClip newClip, float duration)
        {
            // Fade out current music
            if (musicSource.isPlaying)
            {
                float startVolume = musicSource.volume;
                float elapsed = 0f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
                    yield return null;
                }
            }

            // Switch clip and fade in
            musicSource.clip = newClip;
            musicSource.volume = 0f;
            musicSource.Play();

            float fadeInElapsed = 0f;
            while (fadeInElapsed < duration)
            {
                fadeInElapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0f, musicVolume, fadeInElapsed / duration);
                yield return null;
            }

            musicSource.volume = musicVolume;
        }

        public void PlayMenuMusic() => PlayMusic(menuMusic);
        public void PlayExplorationMusic() => PlayMusic(explorationMusic);
        public void PlayCombatMusic() => PlayMusic(combatMusic);
        public void PlayFarmingMusic() => PlayMusic(farmingMusic);

        public void StopMusic(float fadeDuration = 1f)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(FadeOutAndStop(fadeDuration));
        }

        private IEnumerator FadeOutAndStop(float duration)
        {
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
                yield return null;
            }

            musicSource.Stop();
            musicSource.volume = musicVolume;
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        public void PlaySfx(AudioClip clip, float volumeScale)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }

        private void Start()
        {
            // Load saved volume settings
            musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 1f);
            musicSource.volume = musicVolume;
            sfxSource.volume = sfxVolume;
        }
    }
}
