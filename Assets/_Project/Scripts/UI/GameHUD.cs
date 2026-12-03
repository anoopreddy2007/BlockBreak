using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// In-game HUD showing HP bar, ammo, weapon name, run timer, score, and kill feed (PRD F8).
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [Header("Health & Ammo")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text ammoText;
        [SerializeField] private TMP_Text weaponNameText;

        [Header("Run Stats")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text scoreText;

        [Header("Kill Feed & Room Banner")]
        [SerializeField] private TMP_Text killFeedText;
        [SerializeField] private int maxKillFeedLines = 4;
        [SerializeField] private float killFeedLifetime = 4f;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private float bannerDuration = 2.5f;

        private struct KillFeedEntry
        {
            public string Text;
            public float ExpireTime;
        }

        private readonly List<KillFeedEntry> _killFeed = new List<KillFeedEntry>();
        private readonly StringBuilder _sb = new StringBuilder();
        private float _bannerTimer;

        private void OnEnable()
        {
            GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
            GameEvents.OnAmmoChanged += HandleAmmoChanged;
            GameEvents.OnWeaponSwitched += HandleWeaponSwitched;
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
            GameEvents.OnRoomCleared += HandleRoomCleared;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
            GameEvents.OnAmmoChanged -= HandleAmmoChanged;
            GameEvents.OnWeaponSwitched -= HandleWeaponSwitched;
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
            GameEvents.OnRoomCleared -= HandleRoomCleared;
        }

        private void Start()
        {
            if (bannerText != null) bannerText.gameObject.SetActive(false);
            if (killFeedText != null) killFeedText.text = string.Empty;
        }

        private void Update()
        {
            if (GameManager.Instance != null)
            {
                if (timerText != null)
                {
                    float t = GameManager.Instance.RunTimer;
                    int mins = Mathf.FloorToInt(t / 60f);
                    float secs = t % 60f;
                    timerText.text = $"{mins:00}:{secs:00.0}";
                }

                if (scoreText != null)
                {
                    scoreText.text = $"SCORE {GameManager.Instance.KillScore}";
                }
            }

            UpdateKillFeed();
            UpdateBanner();
        }

        private void HandleHealthChanged(float current, float max)
        {
            if (healthSlider != null)
            {
                healthSlider.maxValue = max;
                healthSlider.value = current;
            }

            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
            }
        }

        private void HandleAmmoChanged(int currentMag, int reserveAmmo, bool isReloading)
        {
            if (ammoText != null)
            {
                ammoText.text = isReloading ? "RELOADING..." : $"{currentMag} / {reserveAmmo}";
            }
        }

        private void HandleWeaponSwitched(string weaponName, int slotIndex)
        {
            if (weaponNameText != null)
            {
                weaponNameText.text = $"[{slotIndex + 1}] {weaponName}";
            }
        }

        private void HandleEnemyKilled(string enemyName, bool isHeadshot, int points)
        {
            string tag = isHeadshot ? " [HS]" : string.Empty;
            _killFeed.Add(new KillFeedEntry
            {
                Text = $"+{points} {enemyName}{tag}",
                ExpireTime = Time.unscaledTime + killFeedLifetime
            });

            while (_killFeed.Count > maxKillFeedLines)
            {
                _killFeed.RemoveAt(0);
            }

            RefreshKillFeedText();
        }

        private void HandleRoomCleared(int roomIndex, float clearTime)
        {
            if (bannerText == null) return;
            bannerText.text = $"ROOM {roomIndex + 1} CLEARED ({clearTime:0.0}s)";
            bannerText.gameObject.SetActive(true);
            _bannerTimer = bannerDuration;
        }

        private void UpdateKillFeed()
        {
            if (_killFeed.Count == 0) return;

            int before = _killFeed.Count;
            _killFeed.RemoveAll(e => Time.unscaledTime >= e.ExpireTime);
            if (_killFeed.Count != before)
            {
                RefreshKillFeedText();
            }
        }

        private void RefreshKillFeedText()
        {
            if (killFeedText == null) return;
            _sb.Clear();
            for (int i = 0; i < _killFeed.Count; i++)
            {
                if (i > 0) _sb.AppendLine();
                _sb.Append(_killFeed[i].Text);
            }
            killFeedText.text = _sb.ToString();
        }

        private void UpdateBanner()
        {
            if (bannerText == null || _bannerTimer <= 0f) return;

            _bannerTimer -= Time.deltaTime;
            if (_bannerTimer <= 0f)
            {
                bannerText.gameObject.SetActive(false);
            }
        }
    }
}
