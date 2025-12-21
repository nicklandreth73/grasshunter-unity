using UnityEngine;
using DG.Tweening;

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

            if (musicSource.isPlaying)
            {
                // Crossfade to new music
                musicSource.DOFade(0f, fadeDuration).OnComplete(() =>
                {
                    musicSource.clip = clip;
                    musicSource.Play();
                    musicSource.DOFade(musicVolume, fadeDuration);
                });
            }
            else
            {
                musicSource.clip = clip;
                musicSource.volume = 0f;
                musicSource.Play();
                musicSource.DOFade(musicVolume, fadeDuration);
            }
        }

        public void PlayMenuMusic() => PlayMusic(menuMusic);
        public void PlayExplorationMusic() => PlayMusic(explorationMusic);
        public void PlayCombatMusic() => PlayMusic(combatMusic);
        public void PlayFarmingMusic() => PlayMusic(farmingMusic);

        public void StopMusic(float fadeDuration = 1f)
        {
            musicSource.DOFade(0f, fadeDuration).OnComplete(() =>
            {
                musicSource.Stop();
            });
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
