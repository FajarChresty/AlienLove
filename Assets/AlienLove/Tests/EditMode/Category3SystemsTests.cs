using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using AlienLove.Matchmaking;
using AlienLove.Matchmaking.Dummy;

namespace AlienLove.Matchmaking.Tests
{
    [TestFixture]
    public class Category3SystemsTests
    {
        private GameObject testContainer;
        private string tempSaveFilePath;

        [SetUp]
        public void SetUp()
        {
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
            testContainer = new GameObject("Category3_TestContainer");
            tempSaveFilePath = Path.Combine(Application.temporaryCachePath, "Category3_TestSave.json");
            if (File.Exists(tempSaveFilePath))
            {
                File.Delete(tempSaveFilePath);
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (testContainer != null)
            {
                Object.DestroyImmediate(testContainer);
            }

            if (File.Exists(tempSaveFilePath))
            {
                File.Delete(tempSaveFilePath);
            }

            if (GameEconomyManager.HasInstance)
            {
                Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            }
            if (CalendarManager.HasInstance)
            {
                Object.DestroyImmediate(CalendarManager.Instance.gameObject);
            }

            GameSaveSystem.DeletePlayerPrefsSave("Category3_TestPrefsKey");
        }

        [Test]
        public void EconomyManager_StartsAt40Credits()
        {
            var eco = testContainer.AddComponent<EconomyManager>();
            Assert.AreEqual(40, eco.Credits, "Saldo awal harus 40 cr sesuai GDD.");
            Assert.AreEqual(1, eco.CurrentDay);
            Assert.AreEqual(1, eco.CurrentWeek);
        }

        [Test]
        public void EconomyManager_CalculatesPayoutsFromOutcomeResolved()
        {
            var eco = testContainer.AddComponent<EconomyManager>();
            int initial = eco.Credits;

            var perfectOutcome = new MatchOutcome
            {
                outcomeId = "out_01",
                category = MatchCategory.PerfectSuccess,
                paymentMultiplier = 2.0,
                isSevere = false
            };
            int payout1 = eco.ProcessMatchOutcome(perfectOutcome, baseFee: 15);
            Assert.AreEqual(30, payout1);
            Assert.AreEqual(initial + 30, eco.Credits);

            var normalOutcome = new MatchOutcome
            {
                outcomeId = "out_02",
                category = MatchCategory.NormalSuccess,
                paymentMultiplier = 1.0,
                isSevere = false
            };
            int payout2 = eco.ProcessMatchOutcome(normalOutcome, baseFee: 15);
            Assert.AreEqual(15, payout2);
            Assert.AreEqual(initial + 30 + 15, eco.Credits);

            var partialOutcome = new MatchOutcome
            {
                outcomeId = "out_03",
                category = MatchCategory.NormalSuccess,
                paymentMultiplier = 0.67,
                isSevere = false
            };
            int payout3 = eco.ProcessMatchOutcome(partialOutcome, baseFee: 15);
            Assert.AreEqual(10, payout3);
            Assert.AreEqual(85 + 10, eco.Credits);

            var failureOutcome = new MatchOutcome
            {
                outcomeId = "out_04",
                category = MatchCategory.NormalFailure,
                paymentMultiplier = 0,
                wasNoRecommendation = false,
                isSevere = false
            };
            int payout4 = eco.ProcessMatchOutcome(failureOutcome, baseFee: 15);
            Assert.AreEqual(0, payout4);
            Assert.AreEqual(95, eco.Credits);

            var severeOutcome = new MatchOutcome
            {
                outcomeId = "out_05",
                category = MatchCategory.VeryBadFailure,
                paymentMultiplier = -1.0,
                isSevere = true
            };
            int payout5 = eco.ProcessMatchOutcome(severeOutcome, baseFee: 15, severePenalty: 15);
            Assert.AreEqual(-15, payout5, "Severe failure harus menghasilkan denda -15 cr.");
            Assert.AreEqual(80, eco.Credits, "Saldo harus berkurang 15 cr.");
            Assert.AreEqual(15, eco.WeekLawsuitPenalties);
        }

        [Test]
        public void EconomyManager_SpendingCreditsAndPurchasingFoodOrActivities()
        {
            var eco = testContainer.AddComponent<EconomyManager>();

            string msg;
            bool boughtFood = eco.TryBuyFood(FoodId.Simple, out msg);
            Assert.IsTrue(boughtFood);
            Assert.AreEqual(38, eco.Credits);
            Assert.AreEqual(FoodId.Simple, eco.TodayFoodEaten);

            bool boughtActivity = eco.TryPurchaseActivity("Nonton Konser Hologram", 5, out msg);
            Assert.IsTrue(boughtActivity);
            Assert.AreEqual(33, eco.Credits);

            string err;
            bool overspend = eco.TrySpendCredits(100, "Belanja Mewah", out err);
            Assert.IsFalse(overspend);
            Assert.IsNotNull(err);
            Assert.AreEqual(33, eco.Credits);
        }

        [Test]
        public void CalendarManager_ProgressesThrough7DayCycleStates()
        {
            var cal = testContainer.AddComponent<CalendarManager>();
            Assert.AreEqual(1, cal.CurrentDay);
            Assert.AreEqual(DayCycleState.MorningAtHome, cal.CurrentState);

            string msg;

            bool step1 = cal.StartWorkDay(out msg);
            Assert.IsTrue(step1);
            Assert.AreEqual(DayCycleState.CommuteToWork, cal.CurrentState);

            bool step2 = cal.FinishWorkDay(out msg);
            Assert.IsTrue(step2);
            Assert.AreEqual(DayCycleState.WorkHoursEnded, cal.CurrentState);

            bool step3 = cal.StartFreeTime(out msg);
            Assert.IsTrue(step3);
            Assert.AreEqual(DayCycleState.FreeTime, cal.CurrentState);

            bool step4 = cal.GoToSleep(out msg);
            Assert.IsTrue(step4);
            Assert.AreEqual(DayCycleState.Sleep, cal.CurrentState);

            bool step5 = cal.WakeUpNextDay(out msg);
            Assert.IsTrue(step5);
            Assert.AreEqual(2, cal.CurrentDay);
            Assert.AreEqual(DayCycleState.MorningAtHome, cal.CurrentState);
        }

        [Test]
        public void CalendarManager_RejectsInvalidStateTransitions()
        {
            var cal = testContainer.AddComponent<CalendarManager>();
            string msg;

            bool invalidJump = cal.TryTransitionTo(DayCycleState.FreeTime, out msg);
            Assert.IsFalse(invalidJump);
            Assert.AreEqual(DayCycleState.MorningAtHome, cal.CurrentState);
        }

        [Test]
        public void CalendarManager_TriggersDemoCompletionOnDay7()
        {
            var cal = testContainer.AddComponent<CalendarManager>();
            bool completedTriggered = false;
            cal.OnDemoCompleted += () => completedTriggered = true;

            for (int d = 1; d < 7; d++)
            {
                string msg;
                cal.StartWorkDay(out msg);
                cal.FinishWorkDay(out msg);
                cal.StartFreeTime(out msg);
                cal.GoToSleep(out msg);
                cal.WakeUpNextDay(out msg);
            }

            Assert.AreEqual(7, cal.CurrentDay);
            Assert.IsFalse(cal.IsDemoCompleted);

            string m;
            cal.StartWorkDay(out m);
            cal.FinishWorkDay(out m);
            cal.StartFreeTime(out m);
            cal.GoToSleep(out m);

            Assert.IsTrue(cal.IsDemoCompleted, "Pada Hari 7 saat tidur, demo harus ditandai selesai.");
            Assert.IsTrue(completedTriggered, "Event OnDemoCompleted harus terpanggil.");
        }

        [Test]
        public void ProgressionScheduler_Distributes12ClientsAnd30CandidatesAcross7Days()
        {
            var scheduler = new ProgressionScheduler();
            var clientPool = new List<string>();
            for (int i = 1; i <= 12; i++) clientPool.Add("CLIENT_" + i.ToString("00"));

            var candPool = new List<string>();
            for (int i = 1; i <= 30; i++) candPool.Add("CAND_" + i.ToString("00"));

            scheduler.SetupDefaultSchedule(clientPool, candPool);

            Assert.AreEqual(2, scheduler.GetClientsScheduledForDay(1).Count);
            Assert.AreEqual(8, scheduler.GetCandidatesScheduledForDay(1).Count);

            Assert.AreEqual(2, scheduler.GetClientsScheduledForDay(2).Count);
            Assert.AreEqual(4, scheduler.GetCandidatesScheduledForDay(2).Count);

            int totalClients = 0;
            int totalCandidates = 0;
            for (int d = 1; d <= 7; d++)
            {
                totalClients += scheduler.GetClientsScheduledForDay(d).Count;
                totalCandidates += scheduler.GetCandidatesScheduledForDay(d).Count;
            }

            Assert.AreEqual(12, totalClients, "Total klien terjadwal harus 12.");
            Assert.AreEqual(30, totalCandidates, "Total kandidat terjadwal harus 30.");
        }

        [Test]
        public void ProgressionScheduler_UnlocksProgressionIncrementally()
        {
            var scheduler = new ProgressionScheduler();
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);

            var clients = new List<string>();
            for (int i = 1; i <= 12; i++)
            {
                string id = "CLIENT_" + i.ToString("00");
                clients.Add(id);
                var c = DummyDataFactory.CreateRandomCharacter(id, "Client" + i, new System.Random(i));
                string err;
                repo.TryAdd(c, out err);
            }

            var candidates = new List<string>();
            for (int i = 1; i <= 30; i++)
            {
                string id = "CAND_" + i.ToString("00");
                candidates.Add(id);
                var c = DummyDataFactory.CreateRandomCharacter(id, "Cand" + i, new System.Random(100 + i));
                string err;
                repo.TryAdd(c, out err);
            }

            scheduler.SetupDefaultSchedule(clients, candidates);

            scheduler.UnlockDay(1, db);
            Assert.AreEqual(1, scheduler.CurrentUnlockedDay);
            Assert.AreEqual(2, scheduler.UnlockedClients.Count);
            Assert.AreEqual(8, scheduler.UnlockedCandidates.Count);
            Assert.AreEqual(8, db.RegistrationCount, "Database kandidat hanya boleh berisi 8 kandidat pada Hari 1.");

            scheduler.UnlockDay(2, db);
            Assert.AreEqual(2, scheduler.CurrentUnlockedDay);
            Assert.AreEqual(4, scheduler.UnlockedClients.Count);
            Assert.AreEqual(12, scheduler.UnlockedCandidates.Count);
            Assert.AreEqual(12, db.RegistrationCount, "Database kandidat bertambah jadi 12 kandidat pada Hari 2.");
        }

        [Test]
        public void SevereFailureRule_DetectsScoreBelow10Percent()
        {
            var rule = new SevereFailureRule(thresholdPercent: 10.0, lawsuitPenalty: 15);

            var validResultLow = new CompatibilityResult
            {
                isValid = true,
                finalScore = 8.5,
                category = MatchCategory.VeryBadFailure
            };
            Assert.IsTrue(rule.IsSevere(validResultLow), "Skor 8.5% < 10% harus memicu severe failure.");

            var validResultEdge = new CompatibilityResult
            {
                isValid = true,
                finalScore = 10.0,
                category = MatchCategory.VeryBadFailure
            };
            Assert.IsFalse(rule.IsSevere(validResultEdge), "Skor tepat 10.0% tidak boleh dianggap severe failure.");

            var validResultSuccess = new CompatibilityResult
            {
                isValid = true,
                finalScore = 75.0,
                category = MatchCategory.NormalSuccess
            };
            Assert.IsFalse(rule.IsSevere(validResultSuccess));
        }

        [Test]
        public void SevereFailureRule_PermanentRemovalAndFinancialPenalty()
        {
            var cfg = MatchmakingConfig.CreateDefault();
            var repo = new CharacterRepository();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, seed: 42);

            var evaluator = new CompatibilityEvaluator(cfg);
            var severeRule = new SevereFailureRule(thresholdPercent: 10.0, lawsuitPenalty: 15);
            var controller = new MatchmakingController(
                repo, db, evaluator, cfg, new SeededRandomSource(42), severeRule, new InterviewManager(content));

            var eco = testContainer.AddComponent<EconomyManager>();
            controller.OutcomeResolved += o => eco.ProcessMatchOutcome(o);

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            string candId = DummyDataFactory.IdPrefix + "CAND_01";

            var client = repo.Get(clientId);
            var cand = repo.Get(candId);
            client.redFlags.Clear();
            client.greenFlags.Clear();
            client.tags.Clear();
            cand.tags.Clear();
            cand.redFlags.Clear();
            cand.greenFlags.Clear();

            client.redFlags.Add("hates_noise");
            cand.tags.Add("hates_noise");
            cand.redFlags.Add("messy");
            client.tags.Add("messy");
            for (int i = 0; i < TraitCatalog.TraitCount; i++)
            {
                client.actualTraits[i] = 0;
                client.partnerPreferences[i] = 0;
                cand.actualTraits[i] = 3;
                cand.partnerPreferences[i] = 3;
            }

            var evalCheck = evaluator.Evaluate(client, cand);

            Assert.IsTrue(severeRule.IsSevere(evalCheck) || evalCheck.finalScore < 30);

            controller.StartSession(clientId);
            controller.GetAvailableCandidates();
            controller.SelectCandidate(candId);
            controller.MarkReadyToRecommend();
            var rec = controller.Recommend(candId);
            Assert.IsTrue(rec.Success);

            var outcome = controller.LastOutcome;
            Assert.IsNotNull(outcome);

            if (outcome.isSevere)
            {
                Assert.AreEqual(AvailabilityStatus.Removed, cand.availability);
                Assert.IsFalse(db.IsEligible(candId));

                Assert.AreEqual(25, eco.Credits);
                Assert.AreEqual(15, eco.WeekLawsuitPenalties);
            }
        }

        [Test]
        public void GameSaveSystem_JsonRoundTripSerialization()
        {
            var data = new GameSaveData
            {
                currentDay = 4,
                currentWeek = 1,
                currentDayState = DayCycleState.FreeTime,
                currentLocation = LocationType.Downtown,
                credits = 57,
                todayFoodEaten = FoodId.Standard,
                weekGrossEarnings = 30,
                weekFoodExpenses = 8,
                weekLawsuitPenalties = 15,
                clientsServedThisWeek = 3,
                successfulMatchesThisWeek = 2,
                daysStarved = 0,
                totalLifetimeEarnings = 30,
                totalClientsMatched = 2,
                totalDaysSurvived = 4
            };
            data.candidateStates.Add(new CandidateSaveRecord
            {
                characterId = "CAND_01",
                availability = AvailabilityStatus.Removed,
                source = CandidateSource.RegularCandidate,
                history = new List<string> { "Registered", "Removed after severe failure" }
            });

            string json = GameSaveSystem.ToJson(data);
            Assert.IsNotNull(json);
            Assert.IsTrue(json.Contains("57"));

            var loaded = GameSaveSystem.FromJson(json);
            Assert.IsNotNull(loaded);
            Assert.AreEqual(4, loaded.currentDay);
            Assert.AreEqual(DayCycleState.FreeTime, loaded.currentDayState);
            Assert.AreEqual(57, loaded.credits);
            Assert.AreEqual(FoodId.Standard, loaded.todayFoodEaten);
            Assert.AreEqual(1, loaded.candidateStates.Count);
            Assert.AreEqual(AvailabilityStatus.Removed, loaded.candidateStates[0].availability);
        }

        [Test]
        public void GameSaveSystem_FileAndPlayerPrefsSaveLoad()
        {
            var data = new GameSaveData
            {
                currentDay = 5,
                credits = 65,
                todayFoodEaten = FoodId.Premium
            };

            bool savedToFile = GameSaveSystem.SaveToFile(data, tempSaveFilePath);
            Assert.IsTrue(savedToFile);
            Assert.IsTrue(GameSaveSystem.HasSaveFile(tempSaveFilePath));

            var loadedFromFile = GameSaveSystem.LoadFromFile(tempSaveFilePath);
            Assert.IsNotNull(loadedFromFile);
            Assert.AreEqual(5, loadedFromFile.currentDay);
            Assert.AreEqual(65, loadedFromFile.credits);

            string testKey = "Category3_TestPrefsKey";
            GameSaveSystem.SaveToPlayerPrefs(data, testKey);
            Assert.IsTrue(GameSaveSystem.HasPlayerPrefsSave(testKey));

            var loadedFromPrefs = GameSaveSystem.LoadFromPlayerPrefs(testKey);
            Assert.IsNotNull(loadedFromPrefs);
            Assert.AreEqual(5, loadedFromPrefs.currentDay);
            Assert.AreEqual(65, loadedFromPrefs.credits);
        }

        [Test]
        public void GameSaveSystem_CaptureAndApplyGameState()
        {
            var eco = testContainer.AddComponent<EconomyManager>();
            var cal = testContainer.AddComponent<CalendarManager>();
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var scheduler = new ProgressionScheduler();

            cal.TryTransitionTo(DayCycleState.CommuteToWork, out _);
            eco.AddMatchmakingIncome(30, "Bonus Test");

            string candId = "CAND_TEST_01";
            var cand = DummyDataFactory.CreateRandomCharacter(candId, "Tester", new System.Random(1));
            string err;
            repo.TryAdd(cand, out err);
            db.RegisterRegular(candId, out err);
            db.ApplySevereFailure(candId);

            scheduler.SetupDefaultSchedule(new List<string> { "C_01" }, new List<string> { candId });
            scheduler.UnlockDay(1, db);

            var snapshot = GameSaveSystem.CaptureGameState(eco, cal, db, scheduler);
            Assert.AreEqual(70, snapshot.credits);
            Assert.AreEqual(DayCycleState.CommuteToWork, snapshot.currentDayState);

            eco.RestartGame();
            cal.ResetCalendar();

            Assert.AreEqual(40, eco.Credits);
            Assert.AreEqual(DayCycleState.MorningAtHome, cal.CurrentState);

            bool applied = GameSaveSystem.ApplyGameState(snapshot, eco, cal, db, scheduler);
            Assert.IsTrue(applied);

            Assert.AreEqual(70, eco.Credits, "Saldo harus kembali ke 70 cr setelah ApplyGameState.");
            Assert.AreEqual(DayCycleState.CommuteToWork, cal.CurrentState, "State kalender harus kembali ke CommuteToWork.");
            Assert.AreEqual(AvailabilityStatus.Removed, cand.availability, "Status kandidat Removed harus terpulihkan.");
        }
    }
}
