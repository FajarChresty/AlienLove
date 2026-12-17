using NUnit.Framework;
using UnityEngine;
using AlienLove.Matchmaking;
using AlienLove.UI;

namespace AlienLove.Matchmaking.Tests
{
    [TestFixture]
    public class MissingSystemsTests
    {
        private GameObject testRoot;

        [SetUp]
        public void SetUp()
        {
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
            var existingNews = Object.FindFirstObjectByType<NeraNewsManager>();
            if (existingNews != null) Object.DestroyImmediate(existingNews.gameObject);
            var existingSocial = Object.FindFirstObjectByType<SocialInteractionManager>();
            if (existingSocial != null) Object.DestroyImmediate(existingSocial.gameObject);
            testRoot = new GameObject("MissingSystems_TestRoot");
        }

        [TearDown]
        public void TearDown()
        {
            if (testRoot != null) Object.DestroyImmediate(testRoot);
            if (GameEconomyManager.HasInstance) Object.DestroyImmediate(GameEconomyManager.Instance.gameObject);
            if (CalendarManager.HasInstance) Object.DestroyImmediate(CalendarManager.Instance.gameObject);
            var existingNews = Object.FindFirstObjectByType<NeraNewsManager>();
            if (existingNews != null) Object.DestroyImmediate(existingNews.gameObject);
            var existingSocial = Object.FindFirstObjectByType<SocialInteractionManager>();
            if (existingSocial != null) Object.DestroyImmediate(existingSocial.gameObject);
        }

        [Test]
        public void DealBreaker_ViolationForcesFatalFailureAndLawsuit()
        {
            var cfg = MatchmakingConfig.CreateDefault();
            var eval = new CompatibilityEvaluator(cfg);

            var a = TestHelpers.Make("A", 2, 2, new[] { "loves_kids" }, new[] { "good_cook" }, null);
            a.dealBreakerId = "smokes";

            var b = TestHelpers.Make("B", 2, 2, new[] { "good_cook", "smokes" }, new[] { "loves_kids" }, null);
            b.dealBreakerId = "messy";

            var res = eval.Evaluate(a, b);
            Assert.IsTrue(res.isValid);
            Assert.IsTrue(res.dealBreakerViolated);
            Assert.IsTrue(res.aDealBreakerViolated);
            Assert.IsFalse(res.bDealBreakerViolated);
            Assert.AreEqual(0.0, res.finalScore, 0.0001);
            Assert.AreEqual(MatchCategory.VeryBadFailure, res.category);
            Assert.AreEqual(-1.0, res.multiplier, 0.0001);
            Assert.IsNotEmpty(res.dealBreakerReason);

            var h = new Harness(0.0, new SevereFailureRule());
            h.AddClient(a);
            h.AddRegularCandidate(b);
            h.PrepareToRecommend("A", "B");
            var op = h.controller.Recommend("B");
            Assert.IsTrue(op.Success);
            Assert.IsTrue(h.controller.LastOutcome.dealBreakerViolated);
            Assert.IsTrue(h.controller.LastOutcome.isSevere);
            Assert.AreEqual(AvailabilityStatus.Removed, b.availability);
        }

        [Test]
        public void DealBreaker_NegatedTagTriggersWhenPartnerLacksTag()
        {
            var cfg = MatchmakingConfig.CreateDefault();
            var eval = new CompatibilityEvaluator(cfg);

            var a = TestHelpers.Make("A", 2, 2);
            a.dealBreakerId = "!loves_kids";

            var b = TestHelpers.Make("B", 2, 2, new[] { "gamer" });
            var res = eval.Evaluate(a, b);
            Assert.IsTrue(res.dealBreakerViolated);
            Assert.AreEqual(0.0, res.finalScore, 0.0001);
        }

        [Test]
        public void NeraNews_Has7DaysAndEscalatingThreat()
        {
            var entries = NeraNewsCatalog.GetAllDemoEntries();
            Assert.AreEqual(7, entries.Count);
            Assert.Less(entries[0].threatLevelPercent, entries[6].threatLevelPercent);

            var newsMgr = testRoot.AddComponent<NeraNewsManager>();
            Assert.IsTrue(newsMgr.HasUnreadNewsToday());
            newsMgr.MarkDayAsRead(1);
            Assert.IsFalse(newsMgr.HasUnreadNewsToday());

            var newsObj = new GameObject("NeraNewsView", typeof(RectTransform));
            newsObj.transform.SetParent(testRoot.transform);
            var view = newsObj.AddComponent<NeraNewsView>();
            Assert.DoesNotThrow(() => view.Initialize());
            Assert.DoesNotThrow(() => view.RefreshView());
        }

        [Test]
        public void SocialSystem_Has5PersonalCharactersAndHandlesPaidActivities()
        {
            var all = PersonalCharacterCatalog.GetAll();
            Assert.AreEqual(5, all.Count, "Demo harus memiliki tepat 5 karakter personal penting.");

            int romanceCount = 0;
            foreach (var c in all)
            {
                if (c.isRomanceInterest) romanceCount++;
                Assert.AreEqual(3, c.simpleActivityCost, "Simple social activity harus 3 credits (GDD Bab 8.5).");
                Assert.IsTrue(c.specialActivityCost >= 6 && c.specialActivityCost <= 10,
                    "Special character activity harus 6-10 credits (GDD Bab 8.5).");
            }
            Assert.GreaterOrEqual(romanceCount, 2, "Minimal 2 calon kenalan/potensi romance.");

            var eco = testRoot.AddComponent<GameEconomyManager>();
            var socialMgr = testRoot.AddComponent<SocialInteractionManager>();

            string dlg;
            Assert.IsTrue(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.FreeChat, out dlg));
            Assert.AreEqual(40, eco.Credits);
            Assert.AreEqual(3, socialMgr.GetState("NPC_LYRA").bondPoints);

            Assert.IsTrue(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.SimpleSocial, out dlg));
            Assert.AreEqual(37, eco.Credits);
            Assert.AreEqual(15, socialMgr.GetState("NPC_LYRA").bondPoints);

            Assert.IsFalse(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.SpecialCharacter, out dlg),
                "Tidak boleh melakukan 2 kegiatan berbayar di hari yang sama untuk NPC yang sama.");

            Assert.IsTrue(socialMgr.TryInteract("NPC_SERA", SocialActivityType.SpecialCharacter, out dlg));
            Assert.AreEqual(29, eco.Credits);
            Assert.AreEqual(25, socialMgr.GetState("NPC_SERA").bondPoints);

            var viewObj = new GameObject("SocialDistrictView", typeof(RectTransform));
            viewObj.transform.SetParent(testRoot.transform);
            var view = viewObj.AddComponent<SocialDistrictView>();
            Assert.DoesNotThrow(() => view.Initialize());
            Assert.DoesNotThrow(() => view.SelectNpc("NPC_BRAM"));
        }

        [Test]
        public void AudioManager_InitializesVolumeAndClips()
        {
            var audioObj = new GameObject("AudioMgrTest");
            audioObj.transform.SetParent(testRoot.transform);
            var audio = audioObj.AddComponent<AudioManager>();

            audio.SetMasterVolume(0.7f);
            audio.SetBgmVolume(0.5f);
            audio.SetSfxVolume(0.9f);
            audio.SetMuted(true);

            Assert.AreEqual(0.7f, audio.MasterVolume, 0.001f);
            Assert.AreEqual(0.5f, audio.BgmVolume, 0.001f);
            Assert.AreEqual(0.9f, audio.SfxVolume, 0.001f);
            Assert.IsTrue(audio.IsMuted);

            audio.SetMuted(false);
            Assert.DoesNotThrow(() => audio.StartBgmForLocation(LocationType.Downtown));
            Assert.DoesNotThrow(() => audio.PlayButtonClick());
            Assert.DoesNotThrow(() => audio.PlayMatchPerfect());
            Assert.DoesNotThrow(() => audio.PlayLawsuitPenalty());
        }

        [Test]
        public void CalendarAndEconomy_StaySynchronized()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            var cal = testRoot.AddComponent<CalendarManager>();

            string msg;
            Assert.IsTrue(cal.StartWorkDay(out msg));
            Assert.IsTrue(cal.FinishWorkDay(out msg));
            Assert.AreEqual(DayPhase.Evening, eco.CurrentPhase);

            Assert.IsTrue(cal.StartFreeTime(out msg));
            Assert.IsTrue(cal.GoToSleep(out msg));
            Assert.AreEqual(DayPhase.Night, eco.CurrentPhase);

            Assert.IsTrue(cal.WakeUpNextDay(out msg));
            Assert.AreEqual(2, cal.CurrentDay);
            Assert.AreEqual(2, eco.CurrentDay);
            Assert.AreEqual(DayPhase.WorkHours, eco.CurrentPhase);
        }

        [Test]
        public void NeraNewsManager_SaveAndLoad_PreservesReadDaysAndLastReadDay()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            var newsMgr = testRoot.AddComponent<NeraNewsManager>();

            newsMgr.MarkDayAsRead(1);
            newsMgr.MarkDayAsRead(3);
            Assert.AreEqual(3, newsMgr.LastReadDay);
            Assert.IsFalse(newsMgr.HasUnreadNewsToday());

            var saveData = GameSaveSystem.CaptureGameState(eco, null, null);
            string json = GameSaveSystem.ToJson(saveData, false);
            var loadedData = GameSaveSystem.FromJson(json);

            newsMgr.ResetState();
            Assert.AreEqual(0, newsMgr.LastReadDay);
            Assert.AreEqual(0, newsMgr.GetReadDaysSnapshot().Count);
            Assert.IsTrue(newsMgr.HasUnreadNewsToday());

            Assert.IsTrue(GameSaveSystem.ApplyGameState(loadedData, eco, null, null));

            Assert.AreEqual(3, newsMgr.LastReadDay);
            var restoredDays = newsMgr.GetReadDaysSnapshot();
            Assert.Contains(1, restoredDays);
            Assert.Contains(3, restoredDays);
            Assert.IsFalse(restoredDays.Contains(2));
            Assert.IsFalse(newsMgr.HasUnreadNewsToday());
        }

        [Test]
        public void SocialInteractionManager_SaveAndLoad_PreservesRelationshipsAndDailyFlags()
        {
            var eco = testRoot.AddComponent<GameEconomyManager>();
            var socialMgr = testRoot.AddComponent<SocialInteractionManager>();

            string dlg;
            Assert.IsTrue(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.FreeChat, out dlg));
            Assert.IsTrue(socialMgr.TryInteract("NPC_LYRA", SocialActivityType.SimpleSocial, out dlg));
            Assert.IsTrue(socialMgr.TryInteract("NPC_SERA", SocialActivityType.SpecialCharacter, out dlg));

            var saveData = GameSaveSystem.CaptureGameState(eco, null, null);
            string json = GameSaveSystem.ToJson(saveData, false);
            var loadedData = GameSaveSystem.FromJson(json);

            Object.DestroyImmediate(socialMgr);
            var freshSocialMgr = testRoot.AddComponent<SocialInteractionManager>();
            Assert.AreEqual(0, freshSocialMgr.GetState("NPC_LYRA").bondPoints);
            Assert.IsFalse(freshSocialMgr.GetState("NPC_LYRA").didActivityToday);

            Assert.IsTrue(GameSaveSystem.ApplyGameState(loadedData, eco, null, null));

            var lyra = freshSocialMgr.GetState("NPC_LYRA");
            Assert.AreEqual(15, lyra.bondPoints);
            Assert.IsTrue(lyra.talkedToday);
            Assert.IsTrue(lyra.didActivityToday);
            Assert.AreEqual(2, lyra.totalInteractions);

            var sera = freshSocialMgr.GetState("NPC_SERA");
            Assert.AreEqual(25, sera.bondPoints);
            Assert.IsFalse(sera.talkedToday);
            Assert.IsTrue(sera.didActivityToday);
            Assert.AreEqual(1, sera.totalInteractions);

            Assert.IsFalse(freshSocialMgr.TryInteract("NPC_LYRA", SocialActivityType.SimpleSocial, out dlg),
                "Status didActivityToday harus tetap aktif setelah load.");
        }
    }
}
