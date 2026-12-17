using System;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public class GameEconomyManager : MonoBehaviour
    {
        private static GameEconomyManager instance;
        private static bool isApplicationQuitting = false;

        public static bool HasInstance
        {
            get
            {
                if (instance != null) return true;
                if (isApplicationQuitting) return false;
                instance = FindFirstObjectByType<GameEconomyManager>();
                return instance != null;
            }
        }

        public static GameEconomyManager Instance
        {
            get
            {
                if (isApplicationQuitting) return instance;

                if (instance == null)
                {
                    instance = FindFirstObjectByType<GameEconomyManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("GameEconomyManager");
                        instance = go.AddComponent<GameEconomyManager>();
                    }
                }
                return instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            instance = null;
            isApplicationQuitting = false;
        }

        public const int DefaultStartingCredits = 40;
        public const int WeeklyRentFee = 50;
        public const int TotalDaysInWeek = 7;
        public const int DefaultBaseMatchmakingFee = 15;
        public const int DefaultSevereLawsuitPenalty = 15;
        public const int MaxConsecutiveStarvedDays = 3;

        [Header("State Ekonomi")]
        [SerializeField] private int credits = DefaultStartingCredits;
        [SerializeField] private int currentDay = 1;
        [SerializeField] private int currentWeek = 1;
        [SerializeField] private DayPhase currentPhase = DayPhase.WorkHours;
        [SerializeField] private LocationType currentLocation = LocationType.Office;
        [SerializeField] private FoodId todayFoodEaten = FoodId.None;

        [Header("State Stamina & Nutrisi")]
        [SerializeField] private FoodId activeNutritionFood = FoodId.Standard;
        [SerializeField] private int consecutiveDaysStarved = 0;
        [SerializeField] private bool snackBonusUsedToday = false;

        [Header("Statistik Minggu Ini")]
        [SerializeField] private int weekStartingCredits = DefaultStartingCredits;
        [SerializeField] private int weekGrossEarnings = 0;
        [SerializeField] private int weekFoodExpenses = 0;
        [SerializeField] private int weekLawsuitPenalties = 0;
        [SerializeField] private int clientsServedThisWeek = 0;
        [SerializeField] private int successfulMatchesThisWeek = 0;
        [SerializeField] private int daysStarved = 0;

        [Header("Statistik Karir Keseluruhan")]
        [SerializeField] private int totalLifetimeEarnings = 0;
        [SerializeField] private int totalClientsMatched = 0;
        [SerializeField] private int totalDaysSurvived = 1;

        public event Action<int, int, string> OnCreditsChanged;
        public event Action<int, DayPhase> OnDayOrPhaseChanged;
        public event Action<LocationType> OnLocationChanged;
        public event Action<FoodId, string> OnFoodConsumed;
        public event Action OnStaminaChanged;
        public event Action<string> OnStarvationCollapse;
        public event Action<WeeklySummaryReport> OnWeeklyEvaluationTriggered;
        public event Action<string> OnGameOverEviction;

        private bool isSyncingCalendar = false;

        public int Credits => credits;
        public int CurrentDay => currentDay;
        public int CurrentWeek => currentWeek;
        public DayPhase CurrentPhase => currentPhase;
        public LocationType CurrentLocation => currentLocation;
        public FoodId TodayFoodEaten => todayFoodEaten;
        public FoodId ActiveNutritionFood => activeNutritionFood;
        public int ConsecutiveDaysStarved => consecutiveDaysStarved;
        public bool SnackBonusUsedToday => snackBonusUsedToday;
        public int WeekStartingCredits => weekStartingCredits;
        public int WeekGrossEarnings => weekGrossEarnings;
        public int WeekFoodExpenses => weekFoodExpenses;
        public int WeekLawsuitPenalties => weekLawsuitPenalties;
        public int ClientsServedThisWeek => clientsServedThisWeek;
        public int SuccessfulMatchesThisWeek => successfulMatchesThisWeek;
        public int DaysStarved => daysStarved;
        public int TotalLifetimeEarnings => totalLifetimeEarnings;
        public int TotalClientsMatched => totalClientsMatched;
        public int TotalDaysSurvived => totalDaysSurvived;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }

        private void OnApplicationQuit()
        {
            isApplicationQuitting = true;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        public static int CalculateOutcomeCreditDelta(
            MatchOutcome outcome,
            int baseFee = DefaultBaseMatchmakingFee,
            int severePenalty = DefaultSevereLawsuitPenalty)
        {
            if (outcome == null) return 0;
            if (outcome.isSevere) return -severePenalty;
            if (outcome.wasNoRecommendation || outcome.category == MatchCategory.NormalFailure) return 0;
            return Mathf.RoundToInt((float)(baseFee * outcome.paymentMultiplier));
        }

        public int ProcessMatchOutcome(MatchOutcome outcome, int baseFee = DefaultBaseMatchmakingFee, int severePenalty = DefaultSevereLawsuitPenalty)
        {
            if (outcome == null) return 0;

            int delta = CalculateOutcomeCreditDelta(outcome, baseFee, severePenalty);
            string reason;

            if (outcome.isSevere)
            {
                credits += delta;
                weekLawsuitPenalties += -delta;
                clientsServedThisWeek++;
                totalClientsMatched++;
                reason = string.Format("Denda Tuntutan Hukum (Severe Failure): {0} cr", delta);
            }
            else if (outcome.wasNoRecommendation || outcome.category == MatchCategory.NormalFailure)
            {
                clientsServedThisWeek++;
                reason = "Hasil Matchmaking: Normal Failure / Tanpa Rekomendasi (0 cr)";
            }
            else
            {
                credits += delta;
                if (delta > 0)
                {
                    weekGrossEarnings += delta;
                    totalLifetimeEarnings += delta;
                    successfulMatchesThisWeek++;
                }
                else if (delta < 0)
                {
                    weekLawsuitPenalties += -delta;
                }
                clientsServedThisWeek++;
                totalClientsMatched++;
                string label = outcome.category == MatchCategory.PerfectSuccess ? "Perfect Match" : outcome.category.ToString();
                reason = string.Format("Honor Matchmaking: {0} ({1}{2} cr)", label, delta >= 0 ? "+" : "", delta);
            }

            OnCreditsChanged?.Invoke(credits, delta, reason);
            return delta;
        }

        public void AddMatchmakingIncome(int amount, string details = "Honor Matchmaking")
        {
            if (amount <= 0) return;

            credits += amount;
            weekGrossEarnings += amount;
            totalLifetimeEarnings += amount;
            clientsServedThisWeek++;
            successfulMatchesThisWeek++;
            totalClientsMatched++;

            OnCreditsChanged?.Invoke(credits, amount, details);
        }

        public bool TrySpendCredits(int amount, string reason, out string error)
        {
            if (amount <= 0)
            {
                error = null;
                return true;
            }

            if (credits < amount)
            {
                error = string.Format("Kredit tidak mencukupi! Butuh {0} cr, saldo Anda {1} cr.", amount, credits);
                return false;
            }

            credits -= amount;
            error = null;
            OnCreditsChanged?.Invoke(credits, -amount, reason);
            return true;
        }

        public bool TryPurchaseActivity(string activityName, int cost, out string feedbackMessage)
        {
            if (cost <= 0)
            {
                feedbackMessage = "Biaya kegiatan tidak valid.";
                return false;
            }

            string err;
            if (!TrySpendCredits(cost, "Kegiatan: " + activityName, out err))
            {
                feedbackMessage = err;
                return false;
            }

            feedbackMessage = string.Format("Berhasil melakukan kegiatan '{0}' (-{1} cr). Menikmati waktu santai!", activityName, cost);
            return true;
        }

        public bool TryBuyFood(FoodId foodId, out string feedbackMessage)
        {
            if (foodId == FoodId.None)
            {
                feedbackMessage = "Pilihan makanan tidak valid.";
                return false;
            }

            FoodDefinition def = null;
            foreach (var item in FoodDefinition.GetCatalog())
            {
                if (item.foodId == foodId)
                {
                    def = item;
                    break;
                }
            }

            if (def == null)
            {
                feedbackMessage = "Makanan tidak ditemukan dalam katalog.";
                return false;
            }

            if (credits < def.cost)
            {
                feedbackMessage = string.Format("Saldo kredit tidak cukup untuk membeli {0} ({1} cr). Saldo Anda: {2} cr.",
                    def.displayName, def.cost, credits);
                return false;
            }

            if (foodId == FoodId.Snack)
            {
                credits -= def.cost;
                weekFoodExpenses += def.cost;
                bool gainedBonus = !snackBonusUsedToday;
                snackBonusUsedToday = true;
                feedbackMessage = gainedBonus
                    ? string.Format("Menikmati {0} (-{1} cr). Stamina bertambah (+1 kuota pertanyaan hari ini)!", def.displayName, def.cost)
                    : string.Format("Menikmati {0} (-{1} cr). Rasa renyah gurih memulihkan semangat!", def.displayName, def.cost);
                OnCreditsChanged?.Invoke(credits, -def.cost, "Beli Snack: " + def.displayName);
                OnFoodConsumed?.Invoke(foodId, feedbackMessage);
                OnStaminaChanged?.Invoke();
                return true;
            }

            if (todayFoodEaten != FoodId.None && todayFoodEaten != FoodId.Snack)
            {
                feedbackMessage = string.Format("Anda sudah menyantap menu utama hari ini. Perut Anda sudah kenyang!");
                return false;
            }

            credits -= def.cost;
            weekFoodExpenses += def.cost;
            todayFoodEaten = foodId;
            activeNutritionFood = foodId;
            consecutiveDaysStarved = 0;

            feedbackMessage = string.Format("Berhasil membeli {0} (-{1} cr). {2} (Kuota Tanya: {3}/sesi)",
                def.displayName, def.cost, def.effectDescription, GetInterviewQuestionQuota());
            OnCreditsChanged?.Invoke(credits, -def.cost, "Makan Harian: " + def.displayName);
            OnFoodConsumed?.Invoke(foodId, feedbackMessage);
            OnStaminaChanged?.Invoke();
            return true;
        }

        public void SetLocation(LocationType newLocation)
        {
            if (currentLocation == newLocation) return;
            currentLocation = newLocation;
            OnLocationChanged?.Invoke(currentLocation);
        }

        public void AdvancePhase()
        {
            if (currentPhase == DayPhase.WorkHours)
            {
                currentPhase = DayPhase.Evening;
            }
            else if (currentPhase == DayPhase.Evening)
            {
                currentPhase = DayPhase.Night;
            }
            else
            {
                SleepAndAdvanceDay();
                return;
            }

            SyncCalendarFromEconomy();
            OnDayOrPhaseChanged?.Invoke(currentDay, currentPhase);
        }

        public void SleepAndAdvanceDay()
        {
            if (todayFoodEaten == FoodId.None)
            {
                daysStarved++;
                consecutiveDaysStarved++;
                activeNutritionFood = FoodId.None;
                Debug.LogWarning("[GameEconomy] Pemain tidur tanpa makan di Hari ke-" + currentDay + " (Kelaparan beruntun: " + consecutiveDaysStarved + " hari)!");

                if (consecutiveDaysStarved >= MaxConsecutiveStarvedDays)
                {
                    snackBonusUsedToday = false;
                    OnStaminaChanged?.Invoke();
                    string reason = string.Format(
                        "Anda kolaps karena kelaparan selama {0} hari berturut-turut! Agensi perjodohan Anda ditutup oleh Otoritas Kesehatan Distrik Nera.",
                        consecutiveDaysStarved);
                    OnStarvationCollapse?.Invoke(reason);
                    TriggerEviction(reason);
                }
            }
            else
            {
                consecutiveDaysStarved = 0;
                activeNutritionFood = todayFoodEaten;
            }

            if (currentDay >= TotalDaysInWeek)
            {
                snackBonusUsedToday = false;
                OnStaminaChanged?.Invoke();
                var report = GenerateWeeklyReport();
                OnWeeklyEvaluationTriggered?.Invoke(report);
                return;
            }

            currentDay++;
            totalDaysSurvived++;
            currentPhase = DayPhase.WorkHours;
            todayFoodEaten = FoodId.None;
            snackBonusUsedToday = false;

            SyncCalendarFromEconomy();
            OnDayOrPhaseChanged?.Invoke(currentDay, currentPhase);
            OnStaminaChanged?.Invoke();
        }

        public WeeklySummaryReport GenerateWeeklyReport()
        {
            var report = new WeeklySummaryReport
            {
                weekNumber = currentWeek,
                startingCredits = weekStartingCredits,
                matchmakingEarnings = weekGrossEarnings,
                foodExpenses = weekFoodExpenses,
                otherExpenses = weekLawsuitPenalties,
                rentFee = WeeklyRentFee,
                finalCreditsBeforeRent = credits,
                netBalanceAfterRent = credits - WeeklyRentFee,
                canAffordRent = credits >= WeeklyRentFee,
                clientsServed = clientsServedThisWeek,
                successfulMatches = successfulMatchesThisWeek,
                daysStarved = daysStarved
            };
            return report;
        }

        public bool PayRentAndStartNextWeek(out string message)
        {
            if (credits < WeeklyRentFee)
            {
                message = string.Format("Kredit Anda ({0} cr) tidak cukup untuk membayar sewa apartemen {1} cr!", credits, WeeklyRentFee);
                TriggerEviction(message);
                return false;
            }

            credits -= WeeklyRentFee;
            OnCreditsChanged?.Invoke(credits, -WeeklyRentFee, "Pembayaran Sewa Mingguan");

            currentWeek++;
            currentDay = 1;
            totalDaysSurvived++;
            currentPhase = DayPhase.WorkHours;
            todayFoodEaten = FoodId.None;
            activeNutritionFood = FoodId.Standard;
            consecutiveDaysStarved = 0;
            snackBonusUsedToday = false;

            weekStartingCredits = credits;
            weekGrossEarnings = 0;
            weekFoodExpenses = 0;
            weekLawsuitPenalties = 0;
            clientsServedThisWeek = 0;
            successfulMatchesThisWeek = 0;
            daysStarved = 0;

            message = string.Format("Sewa 50 cr berhasil dibayar! Selamat datang di Minggu ke-{0}.", currentWeek);
            SyncCalendarFromEconomy();
            OnDayOrPhaseChanged?.Invoke(currentDay, currentPhase);
            return true;
        }

        public void TriggerEviction(string reason)
        {
            Debug.LogWarning("[GameEconomy] GAME OVER: " + reason);
            OnGameOverEviction?.Invoke(reason);
        }

        public void RestartGame()
        {
            credits = DefaultStartingCredits;
            currentDay = 1;
            currentWeek = 1;
            currentPhase = DayPhase.WorkHours;
            currentLocation = LocationType.Office;
            todayFoodEaten = FoodId.None;
            activeNutritionFood = FoodId.Standard;
            consecutiveDaysStarved = 0;
            snackBonusUsedToday = false;

            weekStartingCredits = DefaultStartingCredits;
            weekGrossEarnings = 0;
            weekFoodExpenses = 0;
            weekLawsuitPenalties = 0;
            clientsServedThisWeek = 0;
            successfulMatchesThisWeek = 0;
            daysStarved = 0;

            totalLifetimeEarnings = 0;
            totalClientsMatched = 0;
            totalDaysSurvived = 1;

            SyncCalendarFromEconomy();
            OnCreditsChanged?.Invoke(credits, 0, "Mulai Ulang Permainan");
            OnDayOrPhaseChanged?.Invoke(currentDay, currentPhase);
            OnLocationChanged?.Invoke(currentLocation);
            OnStaminaChanged?.Invoke();
        }

        public int GetInterviewQuestionQuota()
        {
            if (consecutiveDaysStarved >= 2)
            {
                return 0;
            }

            int baseQuota;
            if (consecutiveDaysStarved == 1)
            {
                baseQuota = 1;
            }
            else
            {
                switch (activeNutritionFood)
                {
                    case FoodId.Premium:
                        baseQuota = 4;
                        break;
                    case FoodId.Standard:
                        baseQuota = 3;
                        break;
                    case FoodId.Simple:
                        baseQuota = 2;
                        break;
                    default:
                        baseQuota = 1;
                        break;
                }
            }

            if (snackBonusUsedToday)
            {
                baseQuota += 1;
            }

            return baseQuota;
        }

        public string GetStaminaStatusLabel()
        {
            if (consecutiveDaysStarved >= MaxConsecutiveStarvedDays)
                return "Kolaps (Kelaparan)";
            if (consecutiveDaysStarved == 2)
                return "Kritis (Lapar 2 Hari)";
            if (consecutiveDaysStarved == 1)
                return "Lemah (Lapar 1 Hari)";

            switch (activeNutritionFood)
            {
                case FoodId.Premium:
                    return snackBonusUsedToday ? "Optimal+ (Premium & Snack)" : "Optimal (Premium)";
                case FoodId.Standard:
                    return snackBonusUsedToday ? "Prima+ (Seimbang & Snack)" : "Prima (Seimbang)";
                case FoodId.Simple:
                    return snackBonusUsedToday ? "Cukup+ (Ransum & Snack)" : "Cukup (Ransum)";
                default:
                    return snackBonusUsedToday ? "Lemah+ (Snack)" : "Lemah (Butuh Makan)";
            }
        }

        public void SyncFromCalendar(int day, int week, DayPhase phase)
        {
            if (isSyncingCalendar) return;
            isSyncingCalendar = true;
            try
            {
                bool changed = currentDay != day || currentWeek != week || currentPhase != phase;
                currentDay = day;
                currentWeek = week;
                currentPhase = phase;
                if (changed)
                {
                    OnDayOrPhaseChanged?.Invoke(currentDay, currentPhase);
                }
            }
            finally
            {
                isSyncingCalendar = false;
            }
        }

        private void SyncCalendarFromEconomy()
        {
            if (isSyncingCalendar || !CalendarManager.HasInstance) return;
            var cal = CalendarManager.Instance;
            if (cal == null) return;

            isSyncingCalendar = true;
            try
            {
                cal.SyncFromEconomy(currentDay, currentWeek, currentPhase);
            }
            finally
            {
                isSyncingCalendar = false;
            }
        }

        public void RestoreEconomyState(int loadedCredits, int day, int week, DayPhase phase, LocationType location,
            FoodId foodEaten, int weekGross, int weekFood, int weekPenalties, int clientsServed, int matchesSuccessful,
            int starved, int totalEarnings, int totalMatched, int totalSurvived,
            FoodId loadedActiveNutrition = FoodId.Standard, int loadedConsecutiveStarved = 0, bool loadedSnackBonus = false)
        {
            credits = loadedCredits;
            currentDay = day;
            currentWeek = week;
            currentPhase = phase;
            currentLocation = location;
            todayFoodEaten = foodEaten;
            activeNutritionFood = loadedActiveNutrition;
            consecutiveDaysStarved = loadedConsecutiveStarved;
            snackBonusUsedToday = loadedSnackBonus;

            weekGrossEarnings = weekGross;
            weekFoodExpenses = weekFood;
            weekLawsuitPenalties = weekPenalties;
            clientsServedThisWeek = clientsServed;
            successfulMatchesThisWeek = matchesSuccessful;
            daysStarved = starved;

            totalLifetimeEarnings = totalEarnings;
            totalClientsMatched = totalMatched;
            totalDaysSurvived = totalSurvived;

            SyncCalendarFromEconomy();
            OnCreditsChanged?.Invoke(credits, 0, "Muat Status Ekonomi");
            OnDayOrPhaseChanged?.Invoke(currentDay, currentPhase);
            OnLocationChanged?.Invoke(currentLocation);
            OnStaminaChanged?.Invoke();
        }
    }
}
