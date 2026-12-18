using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Blockbreak.Core
{
    [Serializable]
    public class RoomSaveEntry
    {
        public int roomIndex;
        public float bestTimeSeconds;
        public int bestScore;
    }

    [Serializable]
    public class LeaderboardEntry
    {
        public int score;
        public float timeSeconds;
        public int kills;
    }

    [Serializable]
    public class SaveData
    {
        public float bestRunTimeSeconds;
        public int bestRunScore;
        public List<RoomSaveEntry> rooms = new List<RoomSaveEntry>();
        public List<LeaderboardEntry> leaderboard = new List<LeaderboardEntry>();
    }

    /// <summary>
    /// Persists best times and scores per room and overall run via JSON + PlayerPrefs (PRD F11).
    /// </summary>
    public static class SaveSystem
    {
        private const string SavePrefKey = "Blockbreak_SaveJson";
        private static SaveData _cached;

        private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "blockbreak_save.json");

        public static SaveData Load()
        {
            if (_cached != null)
            {
                return _cached;
            }

            string json = null;

#if !UNITY_WEBGL || UNITY_EDITOR
            if (File.Exists(SaveFilePath))
            {
                json = File.ReadAllText(SaveFilePath);
            }
#endif
            if (string.IsNullOrEmpty(json) && PlayerPrefs.HasKey(SavePrefKey))
            {
                json = PlayerPrefs.GetString(SavePrefKey);
            }

            _cached = !string.IsNullOrEmpty(json)
                ? JsonUtility.FromJson<SaveData>(json) ?? new SaveData()
                : new SaveData();

            if (_cached.rooms == null)
            {
                _cached.rooms = new List<RoomSaveEntry>();
            }
            if (_cached.leaderboard == null)
            {
                _cached.leaderboard = new List<LeaderboardEntry>();
            }

            return _cached;
        }

        public static void Save(SaveData data)
        {
            _cached = data ?? new SaveData();
            string json = JsonUtility.ToJson(_cached, true);

            PlayerPrefs.SetString(SavePrefKey, json);
            PlayerPrefs.Save();

#if !UNITY_WEBGL || UNITY_EDITOR
            File.WriteAllText(SaveFilePath, json);
#endif
        }

        public static void RecordRoomResult(int roomIndex, float clearTimeSeconds, int score)
        {
            SaveData data = Load();
            RoomSaveEntry entry = data.rooms.Find(r => r.roomIndex == roomIndex);

            if (entry == null)
            {
                entry = new RoomSaveEntry
                {
                    roomIndex = roomIndex,
                    bestTimeSeconds = clearTimeSeconds,
                    bestScore = score
                };
                data.rooms.Add(entry);
            }
            else
            {
                if (entry.bestTimeSeconds <= 0f || clearTimeSeconds < entry.bestTimeSeconds)
                {
                    entry.bestTimeSeconds = clearTimeSeconds;
                }
                if (score > entry.bestScore)
                {
                    entry.bestScore = score;
                }
            }

            Save(data);
        }

        public static void RecordOverallRun(float runTimeSeconds, int score)
        {
            SaveData data = Load();
            if (data.bestRunTimeSeconds <= 0f || runTimeSeconds < data.bestRunTimeSeconds)
            {
                data.bestRunTimeSeconds = runTimeSeconds;
            }
            if (score > data.bestRunScore)
            {
                data.bestRunScore = score;
            }
            Save(data);
        }

        public static RoomSaveEntry GetRoomBest(int roomIndex)
        {
            return Load().rooms.Find(r => r.roomIndex == roomIndex);
        }

        public static void RecordLeaderboardRun(int score, float timeSeconds, int kills, int maxEntries = 5)
        {
            SaveData data = Load();
            data.leaderboard.Add(new LeaderboardEntry
            {
                score = score,
                timeSeconds = timeSeconds,
                kills = kills
            });
            data.leaderboard.Sort((a, b) => b.score.CompareTo(a.score));
            if (data.leaderboard.Count > maxEntries)
            {
                data.leaderboard.RemoveRange(maxEntries, data.leaderboard.Count - maxEntries);
            }
            Save(data);
        }

        public static void ClearCache()
        {
            _cached = null;
        }
    }
}
