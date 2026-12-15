using System;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public class CalendarManager : MonoBehaviour
    {
        private static CalendarManager instance;
        public static bool HasInstance
        {
            get
            {
                if (instance != null) return true;
                instance = FindFirstObjectByType<CalendarManager>();
                return instance != null;
            }
        }
        public static CalendarManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<CalendarManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("CalendarManager");
                        instance = go.AddComponent<CalendarManager>();
                    }
                }
                return instance;
            }
        }

        public const int MaxDemoDays = 7;

        [Header("State Kalender")]
        [SerializeField] private int currentDay = 1;
        [SerializeField] private int currentWeek = 1;
        [SerializeField] private DayCycleState currentState = DayCycleState.MorningAtHome;
        [SerializeField] private bool isDemoCompleted = false;
        [SerializeField] private int remainingActionSlots = DailyScheduleService.MaxDailyActionSlots;
        private bool isSyncing = false;

        public event Action<int, DayCycleState> OnDayCycleChanged;
        public event Action<int> OnDayChanged;
        public event Action<DayCycleState> OnStateChanged;
        public event Action<int, int> OnActionSlotsChanged;
        public event Action OnDemoCompleted;

        public int CurrentDay => currentDay;
        public int CurrentWeek => currentWeek;
        public DayCycleState CurrentState => currentState;
        public bool IsDemoCompleted => isDemoCompleted;
        public int RemainingActionSlots => remainingActionSlots;
        public int MaxActionSlots => DailyScheduleService.MaxDailyActionSlots;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void Start()
        {
            SyncWithEconomyLocation();
        }

        public bool CanTransitionTo(DayCycleState nextState)
        {
            switch (currentState)
            {
                case DayCycleState.MorningAtHome:
                    return nextState == DayCycleState.CommuteToWork;

                case DayCycleState.CommuteToWork:
                    return nextState == DayCycleState.WorkHoursEnded;

                case DayCycleState.WorkHoursEnded:
                    return nextState == DayCycleState.FreeTime;

                case DayCycleState.FreeTime:
                    return nextState == DayCycleState.Sleep;

                case DayCycleState.Sleep:
                    return nextState == DayCycleState.MorningAtHome;

                default:
                    return false;
            }
        }

        public bool AdvanceToNextState(out string feedback)
        {
            DayCycleState targetState;
            switch (currentState)
            {
                case DayCycleState.MorningAtHome:
                    targetState = DayCycleState.CommuteToWork;
                    break;
                case DayCycleState.CommuteToWork:
                    targetState = DayCycleState.WorkHoursEnded;
                    break;
                case DayCycleState.WorkHoursEnded:
                    targetState = DayCycleState.FreeTime;
                    break;
                case DayCycleState.FreeTime:
                    targetState = DayCycleState.Sleep;
                    break;
                case DayCycleState.Sleep:
                    return WakeUpNextDay(out feedback);
                default:
                    feedback = "State tidak dikenali.";
                    return false;
            }

            return TryTransitionTo(targetState, out feedback);
        }

        public bool TryTransitionTo(DayCycleState nextState, out string message)
        {
            if (!CanTransitionTo(nextState))
            {
                message = string.Format("Transisi tidak valid dari {0} ke {1}.", currentState, nextState);
                return false;
            }

            currentState = nextState;
            SyncWithEconomyLocation();
            SyncEconomyDayAndPhase();

            message = GetStateDescription(currentState);
            OnStateChanged?.Invoke(currentState);
            OnDayCycleChanged?.Invoke(currentDay, currentState);

            if (currentState == DayCycleState.Sleep && currentDay >= MaxDemoDays)
            {
                isDemoCompleted = true;
                OnDemoCompleted?.Invoke();
            }

            return true;
        }

        public bool StartWorkDay(out string message)
        {
            return TryTransitionTo(DayCycleState.CommuteToWork, out message);
        }

        public bool FinishWorkDay(out string message)
        {
            return TryTransitionTo(DayCycleState.WorkHoursEnded, out message);
        }

        public bool StartFreeTime(out string message)
        {
            return TryTransitionTo(DayCycleState.FreeTime, out message);
        }

        public bool GoToSleep(out string message)
        {
            return TryTransitionTo(DayCycleState.Sleep, out message);
        }

        public bool WakeUpNextDay(out string message)
        {
            if (currentState != DayCycleState.Sleep)
            {
                message = "Pemain belum berada dalam kondisi Tidur.";
                return false;
            }

            if (currentDay >= MaxDemoDays)
            {
                isDemoCompleted = true;
                message = string.Format("Demo 7 Hari telah berakhir! Anda telah bertahan selama {0} hari.", MaxDemoDays);
                OnDemoCompleted?.Invoke();
                return false;
            }

            currentDay++;
            currentState = DayCycleState.MorningAtHome;
            remainingActionSlots = DailyScheduleService.MaxDailyActionSlots;
            SyncWithEconomyLocation();

            if (GameEconomyManager.HasInstance)
            {
                var eco = GameEconomyManager.Instance;
                if (eco != null && eco.CurrentDay != currentDay && !isSyncing)
                {
                    isSyncing = true;
                    try
                    {
                        eco.SleepAndAdvanceDay();
                    }
                    finally
                    {
                        isSyncing = false;
                    }
                }
                SyncEconomyDayAndPhase();
            }

            message = string.Format("Selamat pagi! Hari ke-{0} dimulai di Apartemen Anda.", currentDay);
            OnActionSlotsChanged?.Invoke(remainingActionSlots, MaxActionSlots);
            OnDayChanged?.Invoke(currentDay);
            OnStateChanged?.Invoke(currentState);
            OnDayCycleChanged?.Invoke(currentDay, currentState);
            return true;
        }

        public bool HasActionSlot()
        {
            return remainingActionSlots > 0;
        }

        public bool TryConsumeActionSlot(string activityName, out string error)
        {
            if (remainingActionSlots <= 0)
            {
                error = string.Format("Slot waktu bebas hari ini sudah habis (0/{0})! Kembalilah ke Apartemen untuk beristirahat sebelum melakukan '{1}'.",
                    MaxActionSlots, activityName);
                return false;
            }

            remainingActionSlots--;
            error = null;
            OnActionSlotsChanged?.Invoke(remainingActionSlots, MaxActionSlots);
            return true;
        }

        public bool IsLocationAvailable(LocationType location, out string reason)
        {
            DayPhase phase = GameEconomyManager.HasInstance
                ? GameEconomyManager.Instance.CurrentPhase
                : MapCycleStateToDayPhase(currentState);
            return DailyScheduleService.IsLocationAvailable(location, currentDay, phase, out reason);
        }

        public static DayPhase MapCycleStateToDayPhase(DayCycleState state)
        {
            switch (state)
            {
                case DayCycleState.WorkHoursEnded:
                case DayCycleState.FreeTime:
                    return DayPhase.Evening;
                case DayCycleState.Sleep:
                    return DayPhase.Night;
                default:
                    return DayPhase.WorkHours;
            }
        }

        public static DayCycleState MapDayPhaseToCycleState(DayPhase phase)
        {
            switch (phase)
            {
                case DayPhase.Evening:
                    return DayCycleState.FreeTime;
                case DayPhase.Night:
                    return DayCycleState.Sleep;
                default:
                    return DayCycleState.CommuteToWork;
            }
        }

        public void SyncFromEconomy(int day, int week, DayPhase phase)
        {
            if (isSyncing) return;
            isSyncing = true;
            try
            {
                int clampedDay = Mathf.Clamp(day, 1, MaxDemoDays);
                int clampedWeek = Mathf.Max(1, week);
                DayCycleState targetState = MapDayPhaseToCycleState(phase);

                bool dayChanged = currentDay != clampedDay;
                bool stateChanged = currentState != targetState;

                currentDay = clampedDay;
                currentWeek = clampedWeek;
                currentState = targetState;
                if (dayChanged)
                {
                    remainingActionSlots = DailyScheduleService.MaxDailyActionSlots;
                }
                if (currentDay == 1 && phase == DayPhase.WorkHours)
                {
                    isDemoCompleted = false;
                    remainingActionSlots = DailyScheduleService.MaxDailyActionSlots;
                }

                if (dayChanged) OnActionSlotsChanged?.Invoke(remainingActionSlots, MaxActionSlots);
                if (dayChanged) OnDayChanged?.Invoke(currentDay);
                if (stateChanged) OnStateChanged?.Invoke(currentState);
                if (dayChanged || stateChanged) OnDayCycleChanged?.Invoke(currentDay, currentState);

                if (currentState == DayCycleState.Sleep && currentDay >= MaxDemoDays && !isDemoCompleted)
                {
                    isDemoCompleted = true;
                    OnDemoCompleted?.Invoke();
                }
            }
            finally
            {
                isSyncing = false;
            }
        }

        private void SyncEconomyDayAndPhase()
        {
            if (isSyncing || !GameEconomyManager.HasInstance) return;
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            isSyncing = true;
            try
            {
                eco.SyncFromCalendar(currentDay, currentWeek, MapCycleStateToDayPhase(currentState));
            }
            finally
            {
                isSyncing = false;
            }
        }

        private void SyncWithEconomyLocation()
        {
            if (!GameEconomyManager.HasInstance) return;
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            switch (currentState)
            {
                case DayCycleState.MorningAtHome:
                case DayCycleState.Sleep:
                    eco.SetLocation(LocationType.Home);
                    break;

                case DayCycleState.CommuteToWork:
                case DayCycleState.WorkHoursEnded:
                    eco.SetLocation(LocationType.Office);
                    break;

                case DayCycleState.FreeTime:
                    eco.SetLocation(LocationType.Downtown);
                    break;
            }
        }

        private string GetStateDescription(DayCycleState state)
        {
            switch (state)
            {
                case DayCycleState.MorningAtHome:
                    return string.Format("Hari {0} - Pagi di Rumah (Apartemen).", currentDay);
                case DayCycleState.CommuteToWork:
                    return string.Format("Hari {0} - Berangkat Kerja (Kantor Agensi Dibuka).", currentDay);
                case DayCycleState.WorkHoursEnded:
                    return string.Format("Hari {0} - Jam Kerja Selesai (Kantor Ditutup).", currentDay);
                case DayCycleState.FreeTime:
                    return string.Format("Hari {0} - Waktu Bebas / Beli Makan (Pusat Kota).", currentDay);
                case DayCycleState.Sleep:
                    return string.Format("Hari {0} - Waktunya Tidur (Apartemen).", currentDay);
                default:
                    return state.ToString();
            }
        }

        public void ResetCalendar()
        {
            currentDay = 1;
            currentWeek = 1;
            currentState = DayCycleState.MorningAtHome;
            isDemoCompleted = false;
            remainingActionSlots = DailyScheduleService.MaxDailyActionSlots;

            SyncWithEconomyLocation();
            SyncEconomyDayAndPhase();

            OnActionSlotsChanged?.Invoke(remainingActionSlots, MaxActionSlots);
            OnDayChanged?.Invoke(currentDay);
            OnStateChanged?.Invoke(currentState);
            OnDayCycleChanged?.Invoke(currentDay, currentState);
        }

        public void RestoreCalendarState(int loadedDay, int loadedWeek, DayCycleState loadedState, bool completed,
            int loadedActionSlots = DailyScheduleService.MaxDailyActionSlots)
        {
            currentDay = Mathf.Clamp(loadedDay, 1, MaxDemoDays);
            currentWeek = Mathf.Max(1, loadedWeek);
            currentState = loadedState;
            isDemoCompleted = completed;
            remainingActionSlots = Mathf.Clamp(loadedActionSlots, 0, MaxActionSlots);

            SyncWithEconomyLocation();
            SyncEconomyDayAndPhase();

            OnActionSlotsChanged?.Invoke(remainingActionSlots, MaxActionSlots);
            OnDayChanged?.Invoke(currentDay);
            OnStateChanged?.Invoke(currentState);
            OnDayCycleChanged?.Invoke(currentDay, currentState);
        }
    }

    public class DayCycleController : CalendarManager { }
}
