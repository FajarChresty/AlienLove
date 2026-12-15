using NUnit.Framework;
using UnityEngine;
using AlienLove.Matchmaking;
using AlienLove.Matchmaking.Dummy;

namespace AlienLove.Matchmaking.Tests
{
    [TestFixture]
    public class FoodStaminaAndScheduleTests
    {
        private GameObject testRoot;

        [SetUp]
        public void SetUp()
        {
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
            testRoot = new GameObject("FoodStaminaSchedule_TestRoot");
        }

        [TearDown]
        public void TearDown()
        {
            if (testRoot != null) Object.DestroyImmediate(testRoot);
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
        }

        [Test]
        public void FoodQuality_AffectsInterviewQuestionQuota()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            Assert.AreEqual(3, eco.GetInterviewQuestionQuota(), "Hari 1 baseline harus 3 kuota.");

            string msg;
            Assert.IsTrue(eco.TryBuyFood(FoodId.Simple, out msg));
            Assert.AreEqual(2, eco.GetInterviewQuestionQuota(), "Makanan Simple harus memberi kuota 2.");

            Assert.IsTrue(eco.TryBuyFood(FoodId.Snack, out msg));
            Assert.AreEqual(3, eco.GetInterviewQuestionQuota(), "Snack harus memberi bonus +1 kuota hari ini.");

            eco.SleepAndAdvanceDay();
            Assert.AreEqual(2, eco.GetInterviewQuestionQuota(), "Setelah tidur, bonus snack hilang dan kualitas makanan Simple terbawa.");

            Assert.IsTrue(eco.TryBuyFood(FoodId.Premium, out msg));
            Assert.AreEqual(4, eco.GetInterviewQuestionQuota(), "Makanan Premium harus memberi kuota 4.");

            eco.SleepAndAdvanceDay();
            Assert.AreEqual(4, eco.GetInterviewQuestionQuota(), "Kualitas Premium terbawa ke hari berikutnya.");
        }

        [Test]
        public void Starvation_ReducesQuotaAndTriggersCollapseAt3ConsecutiveDays()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            bool collapseTriggered = false;
            bool evictionTriggered = false;
            eco.OnStarvationCollapse += _ => collapseTriggered = true;
            eco.OnGameOverEviction += _ => evictionTriggered = true;

            // Hari 1 tidur tanpa makan -> 1 hari kelaparan
            eco.SleepAndAdvanceDay();
            Assert.AreEqual(1, eco.DaysStarved);
            Assert.AreEqual(1, eco.ConsecutiveDaysStarved);
            Assert.AreEqual(1, eco.GetInterviewQuestionQuota(), "Kelaparan 1 hari menurunkan kuota menjadi 1.");

            // Hari 2 tidur tanpa makan -> 2 hari kelaparan
            eco.SleepAndAdvanceDay();
            Assert.AreEqual(2, eco.DaysStarved);
            Assert.AreEqual(2, eco.ConsecutiveDaysStarved);
            Assert.AreEqual(0, eco.GetInterviewQuestionQuota(), "Kelaparan 2 hari berturut-turut menurunkan kuota menjadi 0.");

            // Makan memulihkan kelaparan beruntun, tetapi total daysStarved tetap tercatat
            string msg;
            Assert.IsTrue(eco.TryBuyFood(FoodId.Standard, out msg));
            Assert.AreEqual(0, eco.ConsecutiveDaysStarved);
            Assert.AreEqual(2, eco.DaysStarved);
            Assert.AreEqual(3, eco.GetInterviewQuestionQuota());

            // Sekarang coba kelaparan 3 hari berturut-turut
            eco.SleepAndAdvanceDay(); // akhir hari 3 (makan Standard) -> hari 4
            eco.SleepAndAdvanceDay(); // hari 4 tanpa makan -> 1
            eco.SleepAndAdvanceDay(); // hari 5 tanpa makan -> 2
            Assert.IsFalse(collapseTriggered);

            eco.SleepAndAdvanceDay(); // hari 6 tanpa makan -> 3 (Kolaps)
            Assert.AreEqual(3, eco.ConsecutiveDaysStarved);
            Assert.IsTrue(collapseTriggered, "3 hari kelaparan berturut-turut harus memicu OnStarvationCollapse.");
            Assert.IsTrue(evictionTriggered, "3 hari kelaparan berturut-turut harus memicu Game Over.");
        }

        [Test]
        public void InterviewManager_EnforcesQuestionQuota()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, 1234);

            var eval = new CompatibilityEvaluator(cfg);
            var controller = new MatchmakingController(
                repo, db, eval, cfg, new SeededRandomSource(1234),
                new NoSevereFailureRule(), new InterviewManager(content, 2));

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            Assert.IsTrue(controller.StartSession(clientId).Success);
            Assert.IsTrue(controller.BeginInterview().Success);
            Assert.AreEqual(2, controller.RemainingInterviewQuestions);

            InterviewResponse resp;
            Assert.IsTrue(controller.Ask(clientId, "intro", out resp).Success);
            Assert.AreEqual(1, controller.RemainingInterviewQuestions);

            Assert.IsTrue(controller.Ask(clientId, "partner", out resp).Success);
            Assert.AreEqual(0, controller.RemainingInterviewQuestions);
            Assert.IsFalse(controller.CanAskMoreQuestions);

            var thirdOp = controller.Ask(clientId, "habit", out resp);
            Assert.IsFalse(thirdOp.Success, "Pertanyaan ke-3 harus ditolak ketika kuota hanya 2.");
        }

        [Test]
        public void TimeManagement_LimitsDailyActionSlotsTo2AndResetsNextDay()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            var cal = testRoot.AddComponent<CalendarManager>();
            var socialMgr = testRoot.AddComponent<SocialInteractionManager>();

            Assert.AreEqual(2, cal.RemainingActionSlots);

            string dlg;
            // FreeChat tidak memakan slot
            Assert.IsTrue(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.FreeChat, out dlg));
            Assert.AreEqual(2, cal.RemainingActionSlots);

            // Kegiatan sosial berbayar ke-1 memakan 1 slot
            Assert.IsTrue(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.SimpleSocial, out dlg));
            Assert.AreEqual(1, cal.RemainingActionSlots);

            // Kegiatan sosial berbayar ke-2 memakan 1 slot (sisa 0)
            Assert.IsTrue(socialMgr.TryInteract("NPC_SERA", SocialActivityType.SimpleSocial, out dlg));
            Assert.AreEqual(0, cal.RemainingActionSlots);
            int creditsAfterTwo = eco.Credits;

            // Kegiatan ke-3 di hari yang sama harus ditolak tanpa memotong kredit
            Assert.IsFalse(socialMgr.TryInteract("NPC_NORA", SocialActivityType.SimpleSocial, out dlg));
            Assert.AreEqual(creditsAfterTwo, eco.Credits);

            // Lanjut ke Hari ke-2 -> slot reset ke 2
            string msg;
            Assert.IsTrue(cal.StartWorkDay(out msg));
            Assert.IsTrue(cal.FinishWorkDay(out msg));
            Assert.IsTrue(cal.StartFreeTime(out msg));
            Assert.IsTrue(cal.GoToSleep(out msg));
            Assert.IsTrue(cal.WakeUpNextDay(out msg));
            Assert.AreEqual(2, cal.CurrentDay);
            Assert.AreEqual(2, cal.RemainingActionSlots);
        }

        [Test]
        public void DailySchedule_EnforcesNpcAndLocationAvailability()
        {
            string reason;
            Assert.IsTrue(DailyScheduleService.IsLocationAvailable(LocationType.Office, 1, DayPhase.WorkHours, out reason));
            Assert.IsFalse(DailyScheduleService.IsLocationAvailable(LocationType.Office, 1, DayPhase.Evening, out reason));
            Assert.IsTrue(DailyScheduleService.IsLocationAvailable(LocationType.Downtown, 1, DayPhase.Evening, out reason));
            Assert.IsFalse(DailyScheduleService.IsLocationAvailable(LocationType.Downtown, 1, DayPhase.Night, out reason));
            Assert.IsTrue(DailyScheduleService.IsLocationAvailable(LocationType.Home, 1, DayPhase.Night, out reason));

            var eco = testRoot.AddComponent<GameEconomyManager>();
            var cal = testRoot.AddComponent<CalendarManager>();
            var socialMgr = testRoot.AddComponent<SocialInteractionManager>();

            // NPC_BRAM tidak hadir di Hari 1, tetapi hadir di Hari 2
            string dlg;
            Assert.IsFalse(DailyScheduleService.IsNpcAvailableOnDay("NPC_BRAM", 1));
            Assert.IsFalse(socialMgr.TryInteract("NPC_BRAM", SocialActivityType.FreeChat, out dlg));

            string msg;
            cal.StartWorkDay(out msg);
            cal.FinishWorkDay(out msg);
            cal.StartFreeTime(out msg);
            cal.GoToSleep(out msg);
            cal.WakeUpNextDay(out msg);

            Assert.IsTrue(DailyScheduleService.IsNpcAvailableOnDay("NPC_BRAM", 2));
            Assert.IsTrue(socialMgr.TryInteract("NPC_BRAM", SocialActivityType.FreeChat, out dlg));
        }

        [Test]
        public void SaveSystem_PreservesStaminaAndActionSlots()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            var cal = testRoot.AddComponent<CalendarManager>();

            eco.SleepAndAdvanceDay(); // 1 hari kelaparan (Hari 2)
            string msg;
            Assert.IsTrue(eco.TryBuyFood(FoodId.Snack, out msg));
            Assert.IsTrue(cal.TryConsumeActionSlot("TestSlot", out msg));

            var snapshot = GameSaveSystem.CaptureGameState(eco, cal, null);
            string json = GameSaveSystem.ToJson(snapshot);
            var loaded = GameSaveSystem.FromJson(json);

            Assert.IsNotNull(loaded);
            Assert.AreEqual(1, loaded.consecutiveDaysStarved);
            Assert.AreEqual(FoodId.None, loaded.activeNutritionFood);
            Assert.IsTrue(loaded.snackBonusUsedToday);
            Assert.AreEqual(1, loaded.remainingActionSlots);

            eco.RestartGame();
            cal.ResetCalendar();

            Assert.IsTrue(GameSaveSystem.ApplyGameState(loaded, eco, cal, null));
            Assert.AreEqual(1, eco.ConsecutiveDaysStarved);
            Assert.IsTrue(eco.SnackBonusUsedToday);
            Assert.AreEqual(2, eco.GetInterviewQuestionQuota()); // 1 (starved 1 day) + 1 (snack)
            Assert.AreEqual(1, cal.RemainingActionSlots);
        }
    }
}
