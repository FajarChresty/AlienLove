using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using AlienLove.Matchmaking;
using AlienLove.Matchmaking.Dummy;
using AlienLove.UI;

namespace AlienLove.Matchmaking.Tests
{
    public class UITests
    {
        private GameObject testRoot;

        [SetUp]
        public void SetUp()
        {
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
            testRoot = new GameObject("TestRoot_UI");
        }

        [TearDown]
        public void TearDown()
        {
            if (testRoot != null) Object.DestroyImmediate(testRoot);
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
        }

        [Test]
        public void AlienAvatarService_MapsOriginsCorrectly()
        {
            var service = AlienAvatarService.Instance;

            Assert.AreEqual(AlienRaceType.Blue, service.GetRace("Ras Biru (Aquaris)", "C1"));
            Assert.AreEqual(AlienRaceType.Red, service.GetRace("Ras Merah (Pyros)", "C2"));
            Assert.AreEqual(AlienRaceType.Green, service.GetRace("Ras Hijau (Verdant)", "C3"));

            Assert.IsNotNull(service.GetPortrait(AlienRaceType.Blue));
            Assert.IsNotNull(service.GetPortrait(AlienRaceType.Red));
            Assert.IsNotNull(service.GetPortrait(AlienRaceType.Green));
        }

        [Test]
        public void ProfileCardView_CanDisplayCharacter()
        {
            var charObj = new GameObject("ProfileCard", typeof(RectTransform));
            charObj.transform.SetParent(testRoot.transform);

            var profileView = charObj.AddComponent<ProfileCardView>();
            profileView.Initialize();

            var record = DummyDataFactory.CreateRandomCharacter("TEST_01", "Kaelo", new System.Random(42));
            Assert.DoesNotThrow(() => profileView.SetCharacter(record, showAsCv: true));
        }

        [Test]
        public void InterviewView_CanBindAndProcessQuestions()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, 1234);

            var eval = new CompatibilityEvaluator(cfg);
            var controller = new MatchmakingController(
                repo, db, eval, cfg, new SeededRandomSource(1234),
                new NoSevereFailureRule(), new InterviewManager(content));

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            controller.StartSession(clientId);
            controller.BeginInterview();

            var ivObj = new GameObject("InterviewView", typeof(RectTransform));
            ivObj.transform.SetParent(testRoot.transform);
            var iv = ivObj.AddComponent<InterviewView>();
            iv.Initialize();

            var client = repo.Get(clientId);
            Assert.DoesNotThrow(() => iv.Bind(controller, clientId, client));
        }

        [Test]
        public void CandidateSelectionView_CanListAndSelectCandidate()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, 1234);

            var eval = new CompatibilityEvaluator(cfg);
            var controller = new MatchmakingController(
                repo, db, eval, cfg, new SeededRandomSource(1234),
                new NoSevereFailureRule(), new InterviewManager(content));

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            controller.StartSession(clientId);

            var csObj = new GameObject("CandidateSelectionView", typeof(RectTransform));
            csObj.transform.SetParent(testRoot.transform);
            var cs = csObj.AddComponent<CandidateSelectionView>();
            cs.Initialize();

            var client = repo.Get(clientId);
            cs.Bind(controller, repo, clientId, client);

            var candidates = controller.GetAvailableCandidates();
            Assert.IsTrue(candidates.Count > 0);

            string firstCandId = candidates[0].characterId;
            Assert.DoesNotThrow(() => cs.SelectCandidate(firstCandId));
        }

        [Test]
        public void CandidateSelectionView_RecommendButton_TriggersOutcome()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, 1234);

            var eval = new CompatibilityEvaluator(cfg);
            var controller = new MatchmakingController(
                repo, db, eval, cfg, new SeededRandomSource(1234),
                new SevereFailureRule(), new InterviewManager(content));

            MatchOutcome resolvedOutcome = null;
            controller.OutcomeResolved += o => resolvedOutcome = o;

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            controller.StartSession(clientId);

            var csObj = new GameObject("CandidateSelectionView", typeof(RectTransform));
            csObj.transform.SetParent(testRoot.transform);
            var cs = csObj.AddComponent<CandidateSelectionView>();
            cs.Initialize();

            var client = repo.Get(clientId);
            cs.Bind(controller, repo, clientId, client);

            var recommendBtn = csObj.transform.Find("ActionBar/ButtonsRow/RecommendBtn")?.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(recommendBtn, "Tombol RecommendBtn harus ditemukan di ActionBar.");
            Assert.IsTrue(recommendBtn.interactable, "Tombol Recommend harus interactable setelah kandidat dipilih.");

            recommendBtn.onClick.Invoke();

            Assert.IsNotNull(resolvedOutcome, "Klik tombol hijau harus memicu penyelesaian rekomendasi (OutcomeResolved).");
            Assert.AreEqual(SessionState.Completed, controller.CurrentSession.state);
        }

        [Test]
        public void CandidateSelectionView_DeclineButton_TriggersDeclineOutcome()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, 1234);

            var eval = new CompatibilityEvaluator(cfg);
            var controller = new MatchmakingController(
                repo, db, eval, cfg, new SeededRandomSource(1234),
                new SevereFailureRule(), new InterviewManager(content));

            MatchOutcome resolvedOutcome = null;
            controller.OutcomeResolved += o => resolvedOutcome = o;

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            controller.StartSession(clientId);

            var csObj = new GameObject("CandidateSelectionView", typeof(RectTransform));
            csObj.transform.SetParent(testRoot.transform);
            var cs = csObj.AddComponent<CandidateSelectionView>();
            cs.Initialize();

            var client = repo.Get(clientId);
            cs.Bind(controller, repo, clientId, client);

            var declineBtn = csObj.transform.Find("ActionBar/ButtonsRow/DeclineBtn")?.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(declineBtn, "Tombol DeclineBtn harus ditemukan di ActionBar.");
            Assert.IsTrue(declineBtn.interactable);

            declineBtn.onClick.Invoke();

            Assert.IsNotNull(resolvedOutcome, "Klik tombol merah harus memicu penyelesaian penolakan (OutcomeResolved).");
            Assert.IsTrue(resolvedOutcome.wasNoRecommendation);
            Assert.AreEqual(SessionState.Completed, controller.CurrentSession.state);
        }

        [Test]
        public void CandidateSelectionView_DoesNotResetAvailabilityOrAllowReconfirmAfterCompleted()
        {
            var repo = new CharacterRepository();
            var cfg = MatchmakingConfig.CreateDefault();
            var db = new CandidateDatabase(repo, cfg);
            var content = new InterviewContent();
            DummyDataFactory.Populate(repo, db, content, 1234);

            var eval = new CompatibilityEvaluator(cfg);
            var controller = new MatchmakingController(
                repo, db, eval, cfg, new SeededRandomSource(1234),
                new SevereFailureRule(), new InterviewManager(content));

            int outcomeCount = 0;
            controller.OutcomeResolved += o => outcomeCount++;

            string clientId = DummyDataFactory.IdPrefix + "CLIENT_01";
            controller.StartSession(clientId);

            var csObj = new GameObject("CandidateSelectionView", typeof(RectTransform));
            csObj.transform.SetParent(testRoot.transform);
            var cs = csObj.AddComponent<CandidateSelectionView>();
            cs.Initialize();

            var client = repo.Get(clientId);
            cs.Bind(controller, repo, clientId, client);

            var candidates = controller.GetAvailableCandidates();
            Assert.IsTrue(candidates.Count >= 2);

            string cand0 = candidates[0].characterId;
            string cand1 = candidates[1].characterId;

            var recommendBtn = csObj.transform.Find("ActionBar/ButtonsRow/RecommendBtn")?.GetComponent<UnityEngine.UI.Button>();
            var declineBtn = csObj.transform.Find("ActionBar/ButtonsRow/DeclineBtn")?.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(recommendBtn);
            Assert.IsNotNull(declineBtn);

            cs.SelectCandidate(cand0);
            recommendBtn.onClick.Invoke();
            Assert.AreEqual(1, outcomeCount);
            Assert.AreEqual(SessionState.Completed, controller.CurrentSession.state);
            Assert.IsFalse(recommendBtn.interactable, "Tombol Recommend harus nonaktif setelah sesi selesai.");
            Assert.IsFalse(declineBtn.interactable, "Tombol Decline harus nonaktif setelah sesi selesai.");

            var prevClientAvailability = client.availability;
            var prevCandAvailability = repo.Get(cand0).availability;

            cs.SelectCandidate(cand1);
            Assert.IsFalse(recommendBtn.interactable, "Memilih kandidat lain setelah sesi selesai tidak boleh mengaktifkan ulang Recommend.");
            Assert.AreEqual(prevClientAvailability, client.availability, "Availability klien tidak boleh di-reset paksa.");
            Assert.AreEqual(prevCandAvailability, repo.Get(cand0).availability, "Availability kandidat tidak boleh di-reset paksa.");
            Assert.AreEqual(1, outcomeCount);
        }

        [Test]
        public void OutcomePopupView_CanDisplayDifferentOutcomes()
        {
            var popObj = new GameObject("OutcomePopup", typeof(RectTransform));
            popObj.transform.SetParent(testRoot.transform);
            var popup = popObj.AddComponent<OutcomePopupView>();
            popup.Initialize();

            var client = new CharacterRecord { characterId = "C1", displayName = "Test Client" };
            var cand = new CharacterRecord { characterId = "D1", displayName = "Test Candidate" };

            var outcomePerfect = new MatchOutcome
            {
                outcomeId = "out_1",
                category = MatchCategory.PerfectSuccess,
                paymentMultiplier = 1.5,
                hasCompatibilityScore = true,
                finalScore = 92.5,
                traitScore = 85.0,
                flagScore = 15.0
            };

            Assert.DoesNotThrow(() => popup.ShowOutcome(outcomePerfect, client, cand));

            var outcomeDeclined = new MatchOutcome
            {
                outcomeId = "out_2",
                wasNoRecommendation = true,
                clientAcceptedOptIn = true,
                category = MatchCategory.NormalFailure,
                paymentMultiplier = 0.0
            };

            Assert.DoesNotThrow(() => popup.ShowOutcome(outcomeDeclined, client, null));
        }

        [Test]
        public void MenuModalView_CanShowAndHide()
        {
            var menuObj = new GameObject("MenuModal", typeof(RectTransform));
            menuObj.transform.SetParent(testRoot.transform);
            var menu = menuObj.AddComponent<MenuModalView>();
            menu.Initialize();

            Assert.DoesNotThrow(() => menu.Show("Test Client"));
            Assert.DoesNotThrow(() => menu.Hide());
        }

        [Test]
        public void MenuModalView_DisplaysRealSessionStats_InsteadOfHardcodedValues()
        {
            var ecoObj = new GameObject("TestEconomy_Menu");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            var menuObj = new GameObject("MenuModal_Stats", typeof(RectTransform));
            menuObj.transform.SetParent(testRoot.transform);
            var menu = menuObj.AddComponent<MenuModalView>();
            menu.Initialize();

            var cases = new List<CompletedCaseRecord>
            {
                new CompletedCaseRecord { clientId = "C1", category = MatchCategory.PerfectSuccess },
                new CompletedCaseRecord { clientId = "C2", category = MatchCategory.NormalSuccess },
                new CompletedCaseRecord { clientId = "C3", category = MatchCategory.NormalFailure },
                new CompletedCaseRecord { clientId = "C4", wasNoRecommendation = true, category = MatchCategory.NormalFailure }
            };

            menu.Show("Kaelo", cases);

            var repText = menuObj.transform.Find("MenuWindow/BodyRow/McProfileCol/ProfileRow/QuickInfo/Rep")?.GetComponent<UnityEngine.UI.Text>();
            var agentText = menuObj.transform.Find("MenuWindow/BodyRow/McProfileCol/ProfileRow/QuickInfo/AgentName")?.GetComponent<UnityEngine.UI.Text>();
            Assert.IsNotNull(repText);
            Assert.IsNotNull(agentText);
            StringAssert.Contains("50.0% Berhasil", repText.text);
            StringAssert.Contains("2/4 Kasus", repText.text);
            StringAssert.DoesNotContain("98.4%", repText.text);
            StringAssert.DoesNotContain("#042", agentText.text);
            StringAssert.Contains("Hari 1", agentText.text);
        }

        [Test]
        public void OutcomePopupView_MatchesGameEconomyManager_AcrossAllCategories()
        {
            var ecoObj = new GameObject("TestEconomy_Outcome");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            var popObj = new GameObject("OutcomePopup_Sync", typeof(RectTransform));
            popObj.transform.SetParent(testRoot.transform);
            var popup = popObj.AddComponent<OutcomePopupView>();
            popup.Initialize();

            var client = new CharacterRecord { characterId = "C1", displayName = "Test Client" };
            var cand = new CharacterRecord { characterId = "D1", displayName = "Test Candidate" };
            var multText = popObj.transform.Find("ResultDialog/StatsBox/Multiplier")?.GetComponent<UnityEngine.UI.Text>();
            Assert.IsNotNull(multText);

            var outcomes = new[]
            {
                new MatchOutcome { outcomeId = "o1", category = MatchCategory.PerfectSuccess, paymentMultiplier = 1.5 },
                new MatchOutcome { outcomeId = "o2", category = MatchCategory.NormalSuccess, paymentMultiplier = 1.0 },
                new MatchOutcome { outcomeId = "o3", category = MatchCategory.NormalFailure, paymentMultiplier = 0.0 },
                new MatchOutcome { outcomeId = "o4", category = MatchCategory.VeryBadFailure, isSevere = true, paymentMultiplier = 0.0 },
                new MatchOutcome { outcomeId = "o5", wasNoRecommendation = true, category = MatchCategory.NormalFailure, paymentMultiplier = 0.0 }
            };

            foreach (var outcome in outcomes)
            {
                int delta = eco.ProcessMatchOutcome(outcome);
                popup.ShowOutcome(outcome, client, cand, delta);

                string expectedStr = delta > 0 ? "+" + delta + " Credits" : delta + " Credits";
                StringAssert.Contains(expectedStr, multText.text, "Delta di OutcomePopupView harus sama persis dengan GameEconomyManager untuk " + outcome.outcomeId);
            }
        }

        [Test]
        public void GameEconomyManager_InitializesWithGDDValues()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            Assert.AreEqual(40, eco.Credits, "Saldo awal harus 40 credits (GDD Bab 8.5)");
            Assert.AreEqual(1, eco.CurrentDay, "Hari awal harus Hari 1");
            Assert.AreEqual(DayPhase.WorkHours, eco.CurrentPhase, "Fase awal harus Jam Kerja");
            Assert.AreEqual(FoodId.None, eco.TodayFoodEaten, "Belum makan di awal hari");
        }

        [Test]
        public void GameEconomyManager_FoodPurchasesDeductsCredits()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            string feedback;

            bool boughtSimple = eco.TryBuyFood(FoodId.Simple, out feedback);
            Assert.IsTrue(boughtSimple);
            Assert.AreEqual(38, eco.Credits);
            Assert.AreEqual(FoodId.Simple, eco.TodayFoodEaten);

            bool boughtAgain = eco.TryBuyFood(FoodId.Standard, out feedback);
            Assert.IsFalse(boughtAgain, "Tidak bisa beli menu utama 2x di hari yang sama");

            bool boughtSnack = eco.TryBuyFood(FoodId.Snack, out feedback);
            Assert.IsTrue(boughtSnack);
            Assert.AreEqual(36, eco.Credits);
        }

        [Test]
        public void GameEconomyManager_AdvancingDaysAndWeeklyEvaluation()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            WeeklySummaryReport receivedReport = null;
            eco.OnWeeklyEvaluationTriggered += r => receivedReport = r;

            eco.AddMatchmakingIncome(30, "Matchmaking Hari 1");
            Assert.AreEqual(70, eco.Credits);

            for (int i = 1; i <= 6; i++)
            {
                eco.SleepAndAdvanceDay();
            }

            Assert.AreEqual(7, eco.CurrentDay);
            Assert.IsNull(receivedReport, "Hari 7 belum berakhir, belum ada evaluasi");

            eco.SleepAndAdvanceDay();
            Assert.IsNotNull(receivedReport, "Harus memicu Evaluasi Mingguan di akhir Hari ke-7");
            Assert.IsTrue(receivedReport.canAffordRent, "70 credits cukup untuk bayar sewa 50 cr");
            Assert.AreEqual(50, receivedReport.rentFee);

            string msg;
            bool paid = eco.PayRentAndStartNextWeek(out msg);
            Assert.IsTrue(paid);
            Assert.AreEqual(20, eco.Credits, "70 - 50 = 20 credits sisa di Minggu ke-2");
            Assert.AreEqual(2, eco.CurrentWeek);
            Assert.AreEqual(1, eco.CurrentDay);
        }

        [Test]
        public void GameEconomyManager_EvictionWhenCannotAffordRent()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            string evictionReason = null;
            eco.OnGameOverEviction += r => evictionReason = r;

            string msg;
            bool paid = eco.PayRentAndStartNextWeek(out msg);
            Assert.IsFalse(paid, "Saldo 40 cr tidak cukup untuk bayar sewa 50 cr");
            Assert.IsNotNull(evictionReason, "Harus memicu event Game Over Eviction");
        }

        [Test]
        public void MainHUDView_InitializesAndRefreshes()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            ecoObj.AddComponent<GameEconomyManager>();

            var hudObj = new GameObject("MainHUD", typeof(RectTransform));
            hudObj.transform.SetParent(testRoot.transform);
            var hud = hudObj.AddComponent<MainHUDView>();

            Assert.DoesNotThrow(() => hud.Initialize());
            Assert.DoesNotThrow(() => hud.RefreshHUD());
        }

        [Test]
        public void FoodShopView_InitializesAndDisplaysMenu()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            ecoObj.AddComponent<GameEconomyManager>();

            var shopObj = new GameObject("FoodShop", typeof(RectTransform));
            shopObj.transform.SetParent(testRoot.transform);
            var shop = shopObj.AddComponent<FoodShopView>();

            Assert.DoesNotThrow(() => shop.Initialize());
            Assert.DoesNotThrow(() => shop.RefreshStatus());
        }

        [Test]
        public void LocationNavigationManager_SwitchesPanels()
        {
            var navObj = new GameObject("LocationNav", typeof(RectTransform));
            navObj.transform.SetParent(testRoot.transform);

            var officeDummy = new GameObject("OfficeDummy", typeof(RectTransform));
            officeDummy.transform.SetParent(navObj.transform);

            var navMgr = navObj.AddComponent<LocationNavigationManager>();
            navMgr.Initialize(navObj.transform, officeDummy);

            Assert.DoesNotThrow(() => navMgr.SwitchLocation(LocationType.Home));
            Assert.DoesNotThrow(() => navMgr.SwitchLocation(LocationType.Downtown));
            Assert.DoesNotThrow(() => navMgr.SwitchLocation(LocationType.Office));
        }

        [Test]
        public void WeeklySummaryModalView_CanShowReport()
        {
            var modalObj = new GameObject("WeeklyModal", typeof(RectTransform));
            modalObj.transform.SetParent(testRoot.transform);
            var modal = modalObj.AddComponent<WeeklySummaryModalView>();
            modal.Initialize();

            var report = new WeeklySummaryReport
            {
                weekNumber = 1,
                startingCredits = 40,
                matchmakingEarnings = 30,
                foodExpenses = 14,
                rentFee = 50,
                finalCreditsBeforeRent = 56,
                netBalanceAfterRent = 6,
                canAffordRent = true
            };

            Assert.DoesNotThrow(() => modal.ShowReport(report));
        }

        [Test]
        public void EvictionGameOverModalView_CanShowAndRestart()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            ecoObj.AddComponent<GameEconomyManager>();

            var govObj = new GameObject("GameOverModal", typeof(RectTransform));
            govObj.transform.SetParent(testRoot.transform);
            var gov = govObj.AddComponent<EvictionGameOverModalView>();
            gov.Initialize();

            Assert.DoesNotThrow(() => gov.ShowGameOver("Saldo tidak cukup"));
        }

        [Test]
        public void MatchmakingUIPresenter_IntegratesProgressionScheduler_Day1Has2ClientsAnd8Candidates()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            var presenterObj = new GameObject("TestPresenter");
            presenterObj.transform.SetParent(testRoot.transform);
            var presenter = presenterObj.AddComponent<MatchmakingUIPresenter>();
            presenter.InitializeCoreSystem();

            Assert.IsNotNull(presenter.Scheduler);
            Assert.AreEqual(1, presenter.Scheduler.CurrentUnlockedDay);
            Assert.AreEqual(2, presenter.UnlockedClientIds.Count, "Hari 1 harus hanya membuka 2 klien");
            Assert.AreEqual(8, presenter.AvailableCandidateCount, "Hari 1 harus hanya membuka 8 kandidat");

            eco.SleepAndAdvanceDay();

            Assert.AreEqual(2, eco.CurrentDay);
            Assert.AreEqual(2, presenter.Scheduler.CurrentUnlockedDay);
            Assert.AreEqual(4, presenter.UnlockedClientIds.Count, "Hari 2 harus menambah 2 klien (total 4)");
            Assert.AreEqual(12, presenter.AvailableCandidateCount, "Hari 2 harus menambah 4 kandidat (total 12)");
        }

        [Test]
        public void MatchmakingUIPresenter_FinishWorkAndLeaveOffice_AdvancesPhaseAndMovesToDowntown()
        {
            var ecoObj = new GameObject("TestEconomy");
            ecoObj.transform.SetParent(testRoot.transform);
            var eco = ecoObj.AddComponent<GameEconomyManager>();

            var presenterObj = new GameObject("TestPresenter");
            presenterObj.transform.SetParent(testRoot.transform);
            var presenter = presenterObj.AddComponent<MatchmakingUIPresenter>();
            presenter.InitializeCoreSystem();

            Assert.AreEqual(DayPhase.WorkHours, eco.CurrentPhase);
            Assert.AreEqual(LocationType.Office, eco.CurrentLocation);

            presenter.FinishWorkAndLeaveOffice();

            Assert.AreEqual(DayPhase.Evening, eco.CurrentPhase, "Tombol Tutup Kantor harus memajukan fase ke Evening");
            Assert.AreEqual(LocationType.Downtown, eco.CurrentLocation, "Pemain harus berpindah ke Downtown setelah tutup kantor");

            presenter.FinishWorkAndLeaveOffice();

            Assert.AreEqual(DayPhase.Evening, eco.CurrentPhase, "Menekan lagi saat sudah Evening tidak boleh melompat ke Night");
            Assert.AreEqual(LocationType.Downtown, eco.CurrentLocation);
        }

        [Test]
        public void CompletedCasesLogView_DisplaysCasesAndFilters()
        {
            var logObj = new GameObject("CompletedCasesLogView", typeof(RectTransform));
            logObj.transform.SetParent(testRoot.transform);
            var logView = logObj.AddComponent<CompletedCasesLogView>();
            logView.Initialize();

            var cases = new List<CompletedCaseRecord>
            {
                new CompletedCaseRecord
                {
                    outcomeId = "o1",
                    dayResolved = 1,
                    clientId = "C1",
                    clientName = "Zara",
                    clientOrigin = "Aquaris",
                    candidateId = "K1",
                    candidateName = "Lior",
                    category = MatchCategory.PerfectSuccess,
                    hasCompatibilityScore = true,
                    finalScore = 100.0,
                    paymentDelta = 30
                },
                new CompletedCaseRecord
                {
                    outcomeId = "o2",
                    dayResolved = 2,
                    clientId = "C2",
                    clientName = "Kael",
                    clientOrigin = "Pyros",
                    candidateId = "K2",
                    candidateName = "Vex",
                    category = MatchCategory.VeryBadFailure,
                    isSevere = true,
                    hasCompatibilityScore = true,
                    finalScore = 5.0,
                    paymentDelta = -15,
                    dealBreakerReason = "Melanggar deal-breaker utama"
                },
                new CompletedCaseRecord
                {
                    outcomeId = "o3",
                    dayResolved = 3,
                    clientId = "C3",
                    clientName = "Mira",
                    clientOrigin = "Verdant",
                    wasNoRecommendation = true,
                    clientAcceptedOptIn = true,
                    paymentDelta = 0
                }
            };

            Assert.DoesNotThrow(() => logView.SetCases(cases));
            Assert.AreEqual(3, logView.Cases.Count);
            Assert.DoesNotThrow(() => logView.SetFilter(CompletedCasesLogView.LogFilter.SuccessOnly));
            Assert.DoesNotThrow(() => logView.SetFilter(CompletedCasesLogView.LogFilter.FailureOrPenalty));
            Assert.DoesNotThrow(() => logView.SetFilter(CompletedCasesLogView.LogFilter.NoRecommendation));
            Assert.DoesNotThrow(() => logView.SetFilter(CompletedCasesLogView.LogFilter.All));
        }

        [Test]
        public void DemoCompleteModalView_ShowsWeeklySummaryAndFiresActions()
        {
            var demoObj = new GameObject("DemoCompleteModal", typeof(RectTransform));
            demoObj.transform.SetParent(testRoot.transform);
            var demoModal = demoObj.AddComponent<DemoCompleteModalView>();
            demoModal.Initialize();

            var report = new WeeklySummaryReport
            {
                weekNumber = 1,
                startingCredits = 40,
                matchmakingEarnings = 75,
                foodExpenses = 18,
                otherExpenses = 0,
                rentFee = 50,
                finalCreditsBeforeRent = 97,
                netBalanceAfterRent = 47,
                canAffordRent = true,
                clientsServed = 6,
                successfulMatches = 5,
                daysStarved = 0
            };

            var cases = new List<CompletedCaseRecord>
            {
                new CompletedCaseRecord
                {
                    outcomeId = "o1",
                    dayResolved = 1,
                    clientId = "C1",
                    clientName = "Zara",
                    candidateId = "K1",
                    candidateName = "Lior",
                    category = MatchCategory.PerfectSuccess,
                    hasCompatibilityScore = true,
                    finalScore = 100.0,
                    paymentDelta = 30
                }
            };

            Assert.DoesNotThrow(() => demoModal.ShowSummary(report, cases));
            Assert.IsTrue(demoObj.activeSelf);

            bool replayCalled = false;
            bool titleCalled = false;
            demoModal.OnReplayRequested += () => replayCalled = true;
            demoModal.OnReturnToTitleRequested += () => titleCalled = true;

            var replayBtn = demoObj.transform.Find("DemoCompleteCard/ActionRow/ReplayBtn")?.GetComponent<UnityEngine.UI.Button>();
            var titleBtn = demoObj.transform.Find("DemoCompleteCard/ActionRow/ReturnTitleBtn")?.GetComponent<UnityEngine.UI.Button>();
            Assert.IsNotNull(replayBtn);
            Assert.IsNotNull(titleBtn);

            replayBtn.onClick.Invoke();
            Assert.IsTrue(replayCalled);

            demoModal.ShowSummary(report, cases);
            titleBtn.onClick.Invoke();
            Assert.IsTrue(titleCalled);
        }

        [Test]
        public void TitleScreenController_BuildsUIAndTogglesSettings()
        {
            string prevSaveJson = PlayerPrefs.HasKey(GameSaveSystem.DefaultPlayerPrefsKey)
                ? PlayerPrefs.GetString(GameSaveSystem.DefaultPlayerPrefsKey, "")
                : null;
            try
            {
                var titleObj = new GameObject("TitleScreen");
                titleObj.transform.SetParent(testRoot.transform);
                var titleCtrl = titleObj.AddComponent<TitleScreenController>();
                titleCtrl.Initialize();

                Assert.IsFalse(titleCtrl.IsSettingsOpen);
                titleCtrl.OpenSettings();
                Assert.IsTrue(titleCtrl.IsSettingsOpen);
                titleCtrl.CloseSettings();
                Assert.IsFalse(titleCtrl.IsSettingsOpen);

                var sampleSave = new GameSaveData
                {
                    currentDay = 3,
                    credits = 65
                };
                GameSaveSystem.SaveToPlayerPrefs(sampleSave);
                titleCtrl.RefreshSaveAvailability();
                Assert.IsTrue(titleCtrl.IsContinueInteractable);
            }
            finally
            {
                if (prevSaveJson != null)
                {
                    PlayerPrefs.SetString(GameSaveSystem.DefaultPlayerPrefsKey, prevSaveJson);
                    PlayerPrefs.Save();
                }
                else
                {
                    GameSaveSystem.DeletePlayerPrefsSave();
                }
            }
        }

        [Test]
        public void GameSaveSystem_PreservesCompletedCasesLog()
        {
            var data = new GameSaveData();
            data.completedCases.Add(new CompletedCaseRecord
            {
                outcomeId = "o_test",
                dayResolved = 4,
                clientId = "C_04",
                clientName = "Nyx",
                clientOrigin = "Aquaris",
                candidateId = "K_09",
                candidateName = "Orin",
                category = MatchCategory.NormalSuccess,
                hasCompatibilityScore = true,
                finalScore = 82.5,
                paymentDelta = 15
            });

            string json = GameSaveSystem.ToJson(data, false);
            var restored = GameSaveSystem.FromJson(json);

            Assert.IsNotNull(restored);
            Assert.AreEqual(1, restored.completedCases.Count);
            Assert.AreEqual("Nyx", restored.completedCases[0].clientName);
            Assert.AreEqual("Orin", restored.completedCases[0].candidateName);
            Assert.AreEqual(82.5, restored.completedCases[0].finalScore, 0.01);
            Assert.AreEqual(15, restored.completedCases[0].paymentDelta);
        }
    }
}
