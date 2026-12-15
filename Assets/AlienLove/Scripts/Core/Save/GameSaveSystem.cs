using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public static class GameSaveSystem
    {
        public const string DefaultPlayerPrefsKey = "ALM_DemoSaveData";

        public static string DefaultSaveFilePath
        {
            get
            {
                return Path.Combine(Application.persistentDataPath, "AlienLove_SaveData.json");
            }
        }

        public static GameSaveData CaptureGameState(
            GameEconomyManager eco,
            CalendarManager cal,
            CandidateDatabase db,
            ProgressionScheduler scheduler = null,
            IEnumerable<string> completedClients = null,
            IEnumerable<CompletedCaseRecord> completedCases = null)
        {
            var data = new GameSaveData
            {
                saveVersion = 1,
                saveTimestamp = DateTime.UtcNow.ToString("o")
            };

            if (cal != null)
            {
                data.currentDay = cal.CurrentDay;
                data.currentWeek = cal.CurrentWeek;
                data.currentDayState = cal.CurrentState;
                data.isDemoCompleted = cal.IsDemoCompleted;
                data.remainingActionSlots = cal.RemainingActionSlots;
            }

            if (eco != null)
            {
                data.credits = eco.Credits;
                data.currentLocation = eco.CurrentLocation;
                data.todayFoodEaten = eco.TodayFoodEaten;
                data.activeNutritionFood = eco.ActiveNutritionFood;
                data.consecutiveDaysStarved = eco.ConsecutiveDaysStarved;
                data.snackBonusUsedToday = eco.SnackBonusUsedToday;

                data.weekStartingCredits = eco.WeekStartingCredits;
                data.weekGrossEarnings = eco.WeekGrossEarnings;
                data.weekFoodExpenses = eco.WeekFoodExpenses;
                data.weekLawsuitPenalties = eco.WeekLawsuitPenalties;
                data.clientsServedThisWeek = eco.ClientsServedThisWeek;
                data.successfulMatchesThisWeek = eco.SuccessfulMatchesThisWeek;
                data.daysStarved = eco.DaysStarved;

                data.totalLifetimeEarnings = eco.TotalLifetimeEarnings;
                data.totalClientsMatched = eco.TotalClientsMatched;
                data.totalDaysSurvived = eco.TotalDaysSurvived;
            }

            if (db != null)
            {
                foreach (var cId in db.RegisteredCharacterIds)
                {
                    var reg = db.GetRegistration(cId);
                    if (reg == null) continue;

                    var entry = new CandidateSaveRecord
                    {
                        characterId = cId,
                        source = reg.source,
                        availability = db.IsEligible(cId) ? AvailabilityStatus.Available : AvailabilityStatus.Unavailable
                    };

                    if (!db.IsEligible(cId))
                    {
                        var record = typeof(CandidateDatabase)
                            .GetField("repo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                            ?.GetValue(db) as CharacterRepository;

                        var c = record?.Get(cId);
                        if (c != null)
                        {
                            entry.availability = c.availability;
                            entry.history.AddRange(c.history);
                        }
                    }

                    data.candidateStates.Add(entry);
                }
            }

            if (scheduler != null)
            {
                data.currentUnlockedDay = scheduler.CurrentUnlockedDay;
                data.unlockedClientIds.AddRange(scheduler.UnlockedClients);
                data.unlockedCandidateIds.AddRange(scheduler.UnlockedCandidates);
            }

            if (completedClients != null)
            {
                data.completedClientIds.AddRange(completedClients);
            }

            if (completedCases != null)
            {
                data.completedCases.AddRange(completedCases);
            }

            var socialMgr = UnityEngine.Object.FindFirstObjectByType<SocialInteractionManager>();
            if (socialMgr != null)
            {
                data.socialRelationships = socialMgr.GetStatesSnapshot();
            }

            var newsMgr = UnityEngine.Object.FindFirstObjectByType<NeraNewsManager>();
            if (newsMgr != null)
            {
                data.lastReadNewsDay = newsMgr.LastReadDay;
                data.readNewsDays = newsMgr.GetReadDaysSnapshot();
            }

            return data;
        }

        public static bool ApplyGameState(
            GameSaveData data,
            GameEconomyManager eco,
            CalendarManager cal,
            CandidateDatabase db,
            ProgressionScheduler scheduler = null)
        {
            if (data == null) return false;

            if (cal != null)
            {
                cal.RestoreCalendarState(data.currentDay, data.currentWeek, data.currentDayState, data.isDemoCompleted, data.remainingActionSlots);
            }

            if (eco != null)
            {
                DayPhase phase = DayPhase.WorkHours;
                if (data.currentDayState == DayCycleState.FreeTime) phase = DayPhase.Evening;
                else if (data.currentDayState == DayCycleState.Sleep) phase = DayPhase.Night;

                eco.RestoreEconomyState(
                    data.credits,
                    data.currentDay,
                    data.currentWeek,
                    phase,
                    data.currentLocation,
                    data.todayFoodEaten,
                    data.weekGrossEarnings,
                    data.weekFoodExpenses,
                    data.weekLawsuitPenalties,
                    data.clientsServedThisWeek,
                    data.successfulMatchesThisWeek,
                    data.daysStarved,
                    data.totalLifetimeEarnings,
                    data.totalClientsMatched,
                    data.totalDaysSurvived,
                    data.activeNutritionFood,
                    data.consecutiveDaysStarved,
                    data.snackBonusUsedToday
                );
            }

            if (db != null && data.candidateStates != null)
            {
                foreach (var entry in data.candidateStates)
                {
                    db.RestoreCandidateState(entry.characterId, entry.availability, entry.source, entry.history);
                }
            }

            if (scheduler != null)
            {
                scheduler.RestoreProgressionState(data.currentUnlockedDay, data.unlockedClientIds, data.unlockedCandidateIds);
            }

            var socialMgr = UnityEngine.Object.FindFirstObjectByType<SocialInteractionManager>();
            if (socialMgr != null && data.socialRelationships != null)
            {
                socialMgr.RestoreStates(data.socialRelationships);
            }

            var newsMgr = UnityEngine.Object.FindFirstObjectByType<NeraNewsManager>();
            if (newsMgr != null)
            {
                newsMgr.RestoreState(data.lastReadNewsDay, data.readNewsDays);
            }

            return true;
        }

        public static string ToJson(GameSaveData data, bool prettyPrint = true)
        {
            if (data == null) return "";
            return JsonUtility.ToJson(data, prettyPrint);
        }

        public static GameSaveData FromJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            return JsonUtility.FromJson<GameSaveData>(json);
        }

        public static bool SaveToFile(GameSaveData data, string filePath = null)
        {
            string path = string.IsNullOrEmpty(filePath) ? DefaultSaveFilePath : filePath;
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string json = ToJson(data, true);
                File.WriteAllText(path, json, System.Text.Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError("[GameSaveSystem] Gagal menyimpan file: " + ex.Message);
                return false;
            }
        }

        public static GameSaveData LoadFromFile(string filePath = null)
        {
            string path = string.IsNullOrEmpty(filePath) ? DefaultSaveFilePath : filePath;
            if (!File.Exists(path)) return null;

            try
            {
                string json = File.ReadAllText(path, System.Text.Encoding.UTF8);
                return FromJson(json);
            }
            catch (Exception ex)
            {
                Debug.LogError("[GameSaveSystem] Gagal memuat file: " + ex.Message);
                return null;
            }
        }

        public static bool HasSaveFile(string filePath = null)
        {
            string path = string.IsNullOrEmpty(filePath) ? DefaultSaveFilePath : filePath;
            return File.Exists(path);
        }

        public static bool DeleteSaveFile(string filePath = null)
        {
            string path = string.IsNullOrEmpty(filePath) ? DefaultSaveFilePath : filePath;
            if (File.Exists(path))
            {
                File.Delete(path);
                return true;
            }
            return false;
        }

        public static void SaveToPlayerPrefs(GameSaveData data, string prefKey = DefaultPlayerPrefsKey)
        {
            if (data == null) return;
            string json = ToJson(data, false);
            PlayerPrefs.SetString(prefKey, json);
            PlayerPrefs.Save();
        }

        public static GameSaveData LoadFromPlayerPrefs(string prefKey = DefaultPlayerPrefsKey)
        {
            if (!PlayerPrefs.HasKey(prefKey)) return null;
            string json = PlayerPrefs.GetString(prefKey, "");
            return FromJson(json);
        }

        public static bool HasPlayerPrefsSave(string prefKey = DefaultPlayerPrefsKey)
        {
            return PlayerPrefs.HasKey(prefKey) && !string.IsNullOrEmpty(PlayerPrefs.GetString(prefKey, ""));
        }

        public static void DeletePlayerPrefsSave(string prefKey = DefaultPlayerPrefsKey)
        {
            PlayerPrefs.DeleteKey(prefKey);
            PlayerPrefs.Save();
        }
    }
}
