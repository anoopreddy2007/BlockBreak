using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;
using Blockbreak.Player;

namespace Blockbreak.UI
{
    /// <summary>
    /// Controls Main Menu, Pause Menu (with sensitivity & volume sliders), and Results Screen (PRD F8).
    /// </summary>
    public class MenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject resultsPanel;

        [Header("Settings Sliders")]
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;

        [Header("Results Screen")]
        [SerializeField] private TMP_Text resultsTitleText;
        [SerializeField] private TMP_Text resultsStatsText;

        private PlayerLook _playerLook;

        private void Awake()
        {
            _playerLook = FindFirstObjectByType<PlayerLook>();
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
        }

        private void Start()
        {
            InitializeSliders();
            if (GameManager.Instance != null)
            {
                HandleGameStateChanged(GameManager.Instance.CurrentState);
            }
        }

        public void StartGame()
        {
            GameManager.Instance?.SetState(GameState.Playing);
        }

        public void ResumeGame()
        {
            GameManager.Instance?.SetState(GameState.Playing);
        }

        public void RestartRun()
        {
            GameManager.Instance?.RestartScene();
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void OnSensitivityChanged(float value)
        {
            _playerLook?.SetSensitivity(value);
        }

        public void OnVolumeSlidersChanged()
        {
            if (AudioManager.Instance == null) return;
            float master = masterVolumeSlider != null ? masterVolumeSlider.value : AudioManager.Instance.MasterVolume;
            float music = musicVolumeSlider != null ? musicVolumeSlider.value : AudioManager.Instance.MusicVolume;
            float sfx = sfxVolumeSlider != null ? sfxVolumeSlider.value : AudioManager.Instance.SfxVolume;
            AudioManager.Instance.SetVolumes(master, music, sfx);
        }

        private void InitializeSliders()
        {
            if (sensitivitySlider != null && _playerLook != null)
            {
                sensitivitySlider.SetValueWithoutNotify(_playerLook.Sensitivity);
            }

            if (AudioManager.Instance != null)
            {
                if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.MasterVolume);
                if (musicVolumeSlider != null) musicVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
                if (sfxVolumeSlider != null) sfxVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameState.Menu);
            if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing || state == GameState.RoomCleared);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);

            bool showResults = state == GameState.GameOver || state == GameState.Victory;
            if (resultsPanel != null) resultsPanel.SetActive(showResults);

            if (showResults)
            {
                PopulateResults(state == GameState.Victory);
            }
        }

        private void PopulateResults(bool victory)
        {
            if (resultsTitleText != null)
            {
                resultsTitleText.text = victory ? "VICTORY" : "GAME OVER";
            }

            if (resultsStatsText == null || GameManager.Instance == null)
            {
                return;
            }

            GameManager gm = GameManager.Instance;
            SaveData save = SaveSystem.Load();
            int totalScore = gm.ComputeTotalScore();
            string bestTimeLabel = save.bestRunTimeSeconds > 0f ? $"{save.bestRunTimeSeconds:0.0}s" : "--";

            resultsStatsText.text =
                $"Time: {gm.RunTimer:0.0}s\n" +
                $"Kills: {gm.Kills} (Headshots: {gm.Headshots})\n" +
                $"Accuracy: {gm.Accuracy01 * 100f:0.0}%\n" +
                $"Total Score: {totalScore}\n\n" +
                $"Best Score: {save.bestRunScore} | Best Time: {bestTimeLabel}";
        }
    }
}
