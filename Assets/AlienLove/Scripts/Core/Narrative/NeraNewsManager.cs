using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public class NeraNewsManager : MonoBehaviour
    {
        private static NeraNewsManager instance;
        public static NeraNewsManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<NeraNewsManager>();
                    if (instance == null)
                    {
                        var go = new GameObject("NeraNewsManager");
                        instance = go.AddComponent<NeraNewsManager>();
                    }
                }
                return instance;
            }
        }

        private readonly HashSet<int> readDays = new HashSet<int>();
        private int lastReadDay = 0;
        private GameEconomyManager boundEconomy;

        public event Action<DailyNewsEntry> OnNewsRead;
        public event Action<DailyNewsEntry> OnDailyNewsAvailable;

        public int LastReadDay => lastReadDay;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }

        private void Start()
        {
            boundEconomy = GameEconomyManager.Instance;
            if (boundEconomy != null)
            {
                boundEconomy.OnDayOrPhaseChanged += HandleDayOrPhaseChanged;
            }
        }

        private void OnDestroy()
        {
            if (boundEconomy != null)
            {
                boundEconomy.OnDayOrPhaseChanged -= HandleDayOrPhaseChanged;
                boundEconomy = null;
            }
            if (instance == this) instance = null;
        }

        private void HandleDayOrPhaseChanged(int day, DayPhase phase)
        {
            if (phase == DayPhase.WorkHours)
            {
                OnDailyNewsAvailable?.Invoke(GetTodayNews());
            }
        }

        public DailyNewsEntry GetTodayNews()
        {
            var eco = GameEconomyManager.Instance;
            int day = eco != null ? eco.CurrentDay : 1;
            int week = eco != null ? eco.CurrentWeek : 1;
            return NeraNewsCatalog.GetNewsForDay(day, week);
        }

        public bool HasUnreadNewsToday()
        {
            var eco = GameEconomyManager.Instance;
            int day = eco != null ? eco.CurrentDay : 1;
            return !readDays.Contains(day);
        }

        public void MarkTodayAsRead()
        {
            var eco = GameEconomyManager.Instance;
            int day = eco != null ? eco.CurrentDay : 1;
            MarkDayAsRead(day);
        }

        public void MarkDayAsRead(int day)
        {
            if (day <= 0) return;
            readDays.Add(day);
            if (day > lastReadDay) lastReadDay = day;
            OnNewsRead?.Invoke(NeraNewsCatalog.GetNewsForDay(day));
        }

        public List<int> GetReadDaysSnapshot()
        {
            return new List<int>(readDays);
        }

        public void RestoreState(int loadedLastReadDay, IEnumerable<int> loadedReadDays)
        {
            readDays.Clear();
            lastReadDay = loadedLastReadDay;
            if (loadedReadDays != null)
            {
                foreach (var d in loadedReadDays)
                {
                    if (d > 0) readDays.Add(d);
                }
            }
        }

        public void ResetState()
        {
            readDays.Clear();
            lastReadDay = 0;
        }
    }
}
