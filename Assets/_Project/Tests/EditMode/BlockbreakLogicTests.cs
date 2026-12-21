using NUnit.Framework;
using UnityEngine;
using Blockbreak.Core;
using Blockbreak.Weapons;

namespace Blockbreak.Tests
{
    public class BlockbreakLogicTests
    {
        private GameObject _tempGo;

        [TearDown]
        public void TearDown()
        {
            if (_tempGo != null)
            {
                Object.DestroyImmediate(_tempGo);
            }
        }

        [Test]
        public void Health_TakeDamage_ReducesHealthAndTriggersDeathAtZero()
        {
            _tempGo = new GameObject("DummyHealth");
            Health health = _tempGo.AddComponent<Health>();
            health.ResetHealth();

            bool died = false;
            health.OnDied += _ => died = true;

            health.TakeDamage(new DamageInfo { Amount = 40f });
            Assert.AreEqual(60f, health.CurrentHealth, 0.01f);
            Assert.IsFalse(health.IsDead);

            health.TakeDamage(new DamageInfo { Amount = 60f });
            Assert.AreEqual(0f, health.CurrentHealth, 0.01f);
            Assert.IsTrue(health.IsDead);
            Assert.IsTrue(died);
        }

        [Test]
        public void Health_Invulnerable_IgnoresDamage()
        {
            _tempGo = new GameObject("InvulnHealth");
            Health health = _tempGo.AddComponent<Health>();
            health.ResetHealth();
            health.IsInvulnerable = true;

            health.TakeDamage(new DamageInfo { Amount = 999f });

            Assert.AreEqual(health.MaxHealth, health.CurrentHealth, 0.01f);
            Assert.IsFalse(health.IsDead);
        }

        [Test]
        public void Health_Heal_ClampsToMaxHealth()
        {
            _tempGo = new GameObject("HealTest");
            Health health = _tempGo.AddComponent<Health>();
            health.ResetHealth();

            health.TakeDamage(new DamageInfo { Amount = 50f });
            health.Heal(999f);

            Assert.AreEqual(health.MaxHealth, health.CurrentHealth, 0.01f);
        }

        [Test]
        public void WeaponData_SecondsBetweenShots_ComputesExpectedInterval()
        {
            WeaponData data = ScriptableObject.CreateInstance<WeaponData>();
            data.fireRateRPM = 600f;

            Assert.AreEqual(0.1f, data.SecondsBetweenShots, 0.0001f);
            Object.DestroyImmediate(data);
        }

        [Test]
        public void SaveSystem_RecordLeaderboardRun_SortsDescendingAndCapsAtMax()
        {
            SaveSystem.ClearCache();
            PlayerPrefs.DeleteKey("Blockbreak_SaveJson");

            SaveSystem.RecordLeaderboardRun(300, 45f, 10, maxEntries: 3);
            SaveSystem.RecordLeaderboardRun(900, 30f, 20, maxEntries: 3);
            SaveSystem.RecordLeaderboardRun(600, 40f, 15, maxEntries: 3);
            SaveSystem.RecordLeaderboardRun(100, 60f, 5, maxEntries: 3);

            SaveData loaded = SaveSystem.Load();
            Assert.AreEqual(3, loaded.leaderboard.Count);
            Assert.AreEqual(900, loaded.leaderboard[0].score);
            Assert.AreEqual(600, loaded.leaderboard[1].score);
            Assert.AreEqual(300, loaded.leaderboard[2].score);

            SaveSystem.ClearCache();
            PlayerPrefs.DeleteKey("Blockbreak_SaveJson");
        }

        [Test]
        public void GameManager_Accuracy01_ComputesExpectedRatio()
        {
            _tempGo = new GameObject("GameManagerTest");
            GameManager gm = _tempGo.AddComponent<GameManager>();
            gm.ResetRunStats();

            Assert.AreEqual(0f, gm.Accuracy01, 0.0001f);

            gm.RegisterShotFired();
            gm.RegisterShotFired();
            gm.RegisterShotHit();

            Assert.AreEqual(0.5f, gm.Accuracy01, 0.0001f);
        }
    }
}
