using UnityEngine;

namespace Blockbreak.Core
{
    /// <summary>
    /// Manages music loop, gameplay feedback SFX, and saved volume settings (PRD F10).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const string MasterVolKey = "Blockbreak_MasterVol";
        private const string MusicVolKey = "Blockbreak_MusicVol";
        private const string SfxVolKey = "Blockbreak_SfxVol";

        public static AudioManager Instance { get; private set; }

        [Header("Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clips")]
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField] private AudioClip hitConfirmClip;
        [SerializeField] private AudioClip headshotConfirmClip;
        [SerializeField] private AudioClip roomClearedClip;
        [SerializeField] private AudioClip playerHurtClip;
        [SerializeField] private AudioClip playerDeathClip;

        public float MasterVolume { get; private set; } = 1f;
        public float MusicVolume { get; private set; } = 0.5f;
        public float SfxVolume { get; private set; } = 0.85f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadVolumes();
            ApplyVolumes();
        }

        private void OnEnable()
        {
            GameEvents.OnHitConfirmed += HandleHitConfirmed;
            GameEvents.OnRoomCleared += HandleRoomCleared;
            GameEvents.OnPlayerDamaged += HandlePlayerDamaged;
            GameEvents.OnPlayerDied += HandlePlayerDied;
        }

        private void OnDisable()
        {
            GameEvents.OnHitConfirmed -= HandleHitConfirmed;
            GameEvents.OnRoomCleared -= HandleRoomCleared;
            GameEvents.OnPlayerDamaged -= HandlePlayerDamaged;
            GameEvents.OnPlayerDied -= HandlePlayerDied;
        }

        private void Start()
        {
            if (musicSource != null && backgroundMusic != null && !musicSource.isPlaying)
            {
                musicSource.clip = backgroundMusic;
                musicSource.loop = true;
                musicSource.Play();
            }
        }

        public void SetVolumes(float master, float music, float sfx)
        {
            MasterVolume = Mathf.Clamp01(master);
            MusicVolume = Mathf.Clamp01(music);
            SfxVolume = Mathf.Clamp01(sfx);

            PlayerPrefs.SetFloat(MasterVolKey, MasterVolume);
            PlayerPrefs.SetFloat(MusicVolKey, MusicVolume);
            PlayerPrefs.SetFloat(SfxVolKey, SfxVolume);
            PlayerPrefs.Save();

            ApplyVolumes();
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
            }
        }

        private void LoadVolumes()
        {
            MasterVolume = PlayerPrefs.GetFloat(MasterVolKey, 1f);
            MusicVolume = PlayerPrefs.GetFloat(MusicVolKey, 0.5f);
            SfxVolume = PlayerPrefs.GetFloat(SfxVolKey, 0.85f);
        }

        private void ApplyVolumes()
        {
            AudioListener.volume = MasterVolume;
            if (musicSource != null) musicSource.volume = MusicVolume;
            if (sfxSource != null) sfxSource.volume = SfxVolume;
        }

        private void HandleHitConfirmed(bool isHeadshot, bool isKill)
        {
            PlaySfx(isHeadshot && headshotConfirmClip != null ? headshotConfirmClip : hitConfirmClip);
        }

        private void HandleRoomCleared(int roomIndex, float clearTime)
        {
            PlaySfx(roomClearedClip);
        }

        private void HandlePlayerDamaged(Vector3 origin)
        {
            PlaySfx(playerHurtClip);
        }

        private void HandlePlayerDied()
        {
            PlaySfx(playerDeathClip);
        }
    }
}
