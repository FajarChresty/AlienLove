using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlienLove.Matchmaking;
using AlienLove.Matchmaking.Dummy;

namespace AlienLove.UI
{
    public class MatchmakingUIPresenter : MonoBehaviour
    {
        [Header("Konfigurasi Data Karakter")]
        public MatchmakingConfigAsset configAsset;
        public CharacterCatalogAsset characterCatalog;
        public int seed = 1234;

        [Header("State Sesi")]
        [SerializeField] private int currentClientIndex = 0;

        private CharacterRepository repo;
        private CandidateDatabase db;
        private InterviewContent content;
        private CompatibilityEvaluator evaluator;
        private MatchmakingController controller;
        private ProgressionScheduler progressionScheduler;
        private GameEconomyManager boundEconomy;

        private readonly List<string> clientIds = new List<string>();
        private readonly HashSet<string> completedClientIds = new HashSet<string>();
        private readonly List<CompletedCaseRecord> completedCaseRecords = new List<CompletedCaseRecord>();

        public ProgressionScheduler Scheduler => progressionScheduler;
        public IReadOnlyList<string> UnlockedClientIds => clientIds;
        public IReadOnlyCollection<string> CompletedClientIds => completedClientIds;
        public IReadOnlyList<CompletedCaseRecord> CompletedCaseRecords => completedCaseRecords;
        public int AvailableCandidateCount => db != null ? db.GetAvailableCandidates().Count : 0;

        private Canvas rootCanvas;
        private Text sessionStatusText;
        private Text clientSelectorText;

        private Button tabCvBtn;
        private Button tabInterviewBtn;
        private Button tabCandidatesBtn;
        private Button tabCasesLogBtn;
        private Button finishWorkBtn;
        private Text finishWorkBtnText;

        private GameObject cvPanelObj;
        private GameObject interviewPanelObj;
        private GameObject candidatePanelObj;
        private GameObject casesLogPanelObj;

        private ProfileCardView clientProfileView;
        private InterviewView interviewView;
        private CandidateSelectionView candidateSelectionView;
        private CompletedCasesLogView completedCasesLogView;
        private OutcomePopupView outcomePopupView;
        private MenuModalView menuModalView;

        private MainHUDView mainHUDView;
        private LocationNavigationManager locationNavManager;
        private WeeklySummaryModalView weeklySummaryModalView;
        private EvictionGameOverModalView evictionGameOverModalView;
        private DemoCompleteModalView demoCompleteModalView;

        public enum TabState { ClientCv, Interview, CandidateSelection, CompletedCasesLog }
        private TabState currentTab = TabState.ClientCv;

        private void Awake()
        {
            EnsureUIHierarchy();
        }

        private void Start()
        {
            if (Application.isPlaying && !GameLaunchContext.HasEnteredFromTitleScreen &&
                Application.CanStreamedLevelBeLoaded("TitleScreen"))
            {
                SceneManager.LoadScene("TitleScreen");
                return;
            }

            if (GameLaunchContext.ShouldLoadSavedGame)
            {
                GameLaunchContext.ShouldLoadSavedGame = false;
                if (!LoadSession())
                {
                    InitializeCoreSystem();
                    StartClientSession(currentClientIndex);
                }
            }
            else
            {
                InitializeCoreSystem();
                StartClientSession(currentClientIndex);
            }
            StartCoroutine(RefreshCanvasSharpnessAfterLayout());
        }

        private System.Collections.IEnumerator RefreshCanvasSharpnessAfterLayout()
        {
            yield return null;
            if (rootCanvas == null) yield break;

            rootCanvas.pixelPerfect = true;
            Canvas.ForceUpdateCanvases();

            var rootRt = rootCanvas.GetComponent<RectTransform>();
            if (rootRt != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRt);
            }

            var allTexts = rootCanvas.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < allTexts.Length; i++)
            {
                if (allTexts[i] != null)
                {
                    allTexts[i].FontTextureChanged();
                    allTexts[i].SetAllDirty();
                }
            }

            Canvas.ForceUpdateCanvases();
        }

        public void InitializeCoreSystem()
        {
            var cfg = configAsset != null ? configAsset.config : MatchmakingConfig.CreateDefault();

            repo = new CharacterRepository();
            db = new CandidateDatabase(repo, cfg);
            content = new InterviewContent();
            progressionScheduler = new ProgressionScheduler();
            completedClientIds.Clear();
            completedCaseRecords.Clear();
            if (completedCasesLogView != null) completedCasesLogView.SetCases(completedCaseRecords);
            CharacterLoadReport loadReport;
            bool loadedFromAssetOrJson = characterCatalog != null
                ? CharacterDataLoader.LoadFromCatalogAsset(characterCatalog, repo, db, content, progressionScheduler, out loadReport)
                : CharacterDataLoader.LoadDefaultDataset(repo, db, content, progressionScheduler, out loadReport);

            if (!loadedFromAssetOrJson)
            {
                Debug.LogWarning("[MatchmakingUI] Fallback ke DummyDataFactory karena loader gagal: " +
                    (loadReport != null ? string.Join("; ", loadReport.errors) : "unknown"));
                DummyDataFactory.PopulateWithScheduler(repo, db, content, progressionScheduler, seed);
            }

            var eco = GameEconomyManager.Instance;
            if (eco != null)
            {
                var cal = CalendarManager.Instance;
                if (cal != null)
                {
                    cal.SyncFromEconomy(eco.CurrentDay, eco.CurrentWeek, eco.CurrentPhase);
                }
                if (eco.CurrentPhase == DayPhase.WorkHours && eco.CurrentLocation != LocationType.Office)
                {
                    eco.SetLocation(LocationType.Office);
                }
                if (eco.CurrentDay > 1)
                {
                    progressionScheduler.UnlockDay(eco.CurrentDay, db);
                }
            }

            evaluator = new CompatibilityEvaluator(cfg);
            int initialQuota = eco != null ? eco.GetInterviewQuestionQuota() : -1;
            controller = new MatchmakingController(
                repo, db, evaluator, cfg, new SeededRandomSource(seed),
                new SevereFailureRule(), new InterviewManager(content, initialQuota));

            controller.OutcomeResolved += OnOutcomeResolved;

            RefreshUnlockedClientList();
            BindEconomyEvents();
        }

        private void BindEconomyEvents()
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null || boundEconomy == eco) return;

            if (boundEconomy != null)
            {
                boundEconomy.OnDayOrPhaseChanged -= HandleDayOrPhaseChanged;
                boundEconomy.OnStaminaChanged -= HandleStaminaChanged;
            }

            boundEconomy = eco;
            boundEconomy.OnDayOrPhaseChanged += HandleDayOrPhaseChanged;
            boundEconomy.OnStaminaChanged += HandleStaminaChanged;
            UpdateFinishWorkButtonState(boundEconomy.CurrentPhase);
        }

        private void HandleStaminaChanged()
        {
            if (controller != null && boundEconomy != null)
            {
                controller.SetInterviewQuestionQuota(boundEconomy.GetInterviewQuestionQuota());
            }
            if (interviewView != null)
            {
                interviewView.RefreshTopics();
            }
        }

        private void OnDestroy()
        {
            if (boundEconomy != null)
            {
                boundEconomy.OnDayOrPhaseChanged -= HandleDayOrPhaseChanged;
                boundEconomy.OnStaminaChanged -= HandleStaminaChanged;
                boundEconomy = null;
            }
        }

        private void RefreshUnlockedClientList()
        {
            clientIds.Clear();
            if (progressionScheduler == null) return;

            int activeDay = boundEconomy != null
                ? boundEconomy.CurrentDay
                : (GameEconomyManager.HasInstance ? GameEconomyManager.Instance.CurrentDay : progressionScheduler.CurrentUnlockedDay);
            if (activeDay < 1) activeDay = progressionScheduler.CurrentUnlockedDay;

            for (int day = 1; day <= activeDay; day++)
            {
                var dayClients = progressionScheduler.GetClientsScheduledForDay(day);
                for (int i = 0; i < dayClients.Count; i++)
                {
                    string cId = dayClients[i];
                    if (!clientIds.Contains(cId))
                    {
                        clientIds.Add(cId);
                    }
                }
            }
        }

        private int CountRemainingActiveClients()
        {
            int count = 0;
            for (int i = 0; i < clientIds.Count; i++)
            {
                if (!completedClientIds.Contains(clientIds[i])) count++;
            }
            return count;
        }

        private int FindNextActiveClientIndex(int startIndex, int step)
        {
            if (clientIds.Count == 0) return -1;
            for (int offset = 1; offset <= clientIds.Count; offset++)
            {
                int idx = ((startIndex + offset * step) % clientIds.Count + clientIds.Count) % clientIds.Count;
                if (!completedClientIds.Contains(clientIds[idx]))
                {
                    return idx;
                }
            }
            return -1;
        }

        private void StartFirstActiveClient()
        {
            if (clientIds.Count == 0)
            {
                if (clientSelectorText != null)
                    clientSelectorText.text = "Tidak ada klien terjadwal hari ini.";
                return;
            }

            int firstActive = -1;
            for (int i = 0; i < clientIds.Count; i++)
            {
                if (!completedClientIds.Contains(clientIds[i]))
                {
                    firstActive = i;
                    break;
                }
            }

            if (firstActive >= 0)
            {
                StartClientSession(firstActive);
            }
            else
            {
                UpdateAllClientsCompletedLabel();
            }
        }

        private void UpdateAllClientsCompletedLabel()
        {
            if (clientSelectorText == null) return;
            int day = boundEconomy != null ? boundEconomy.CurrentDay : 1;
            clientSelectorText.text = string.Format("Semua klien Hari {0} selesai dilayani! (Tutup Kantor)", day);
        }

        private void HandleDayOrPhaseChanged(int day, DayPhase phase)
        {
            UpdateFinishWorkButtonState(phase);

            if (phase != DayPhase.WorkHours || progressionScheduler == null || db == null) return;

            if (day <= 1 && progressionScheduler.CurrentUnlockedDay > 1)
            {
                InitializeCoreSystem();
                StartFirstActiveClient();
                return;
            }

            progressionScheduler.UnlockDay(day, db);
            RefreshUnlockedClientList();
            StartFirstActiveClient();

            if (candidateSelectionView != null)
            {
                candidateSelectionView.RefreshCandidateList();
            }
        }

        public void FinishWorkAndLeaveOffice()
        {
            var eco = GameEconomyManager.Instance;
            if (eco != null)
            {
                if (eco.CurrentPhase == DayPhase.WorkHours)
                {
                    eco.AdvancePhase();
                }
                eco.SetLocation(LocationType.Downtown);
            }
            else if (locationNavManager != null)
            {
                locationNavManager.SwitchLocation(LocationType.Downtown);
            }
        }

        private void UpdateFinishWorkButtonState(DayPhase phase)
        {
            if (finishWorkBtnText == null) return;
            finishWorkBtnText.text = phase == DayPhase.WorkHours
                ? "Tutup Kantor / Selesai Kerja"
                : "Ke Pusat Kota (Kantor Tutup)";
        }

        private void OnOutcomeResolved(MatchOutcome outcome)
        {
            var client = repo.Get(outcome.clientId);
            var cand = !string.IsNullOrEmpty(outcome.candidateId) ? repo.Get(outcome.candidateId) : null;

            if (!string.IsNullOrEmpty(outcome.clientId))
            {
                completedClientIds.Add(outcome.clientId);
            }

            var eco = GameEconomyManager.Instance;
            int paymentDelta = 0;
            if (eco != null)
            {
                paymentDelta = eco.ProcessMatchOutcome(outcome, baseFee: 15);
            }
            else if (outcome.isSevere)
            {
                paymentDelta = -GameEconomyManager.DefaultSevereLawsuitPenalty;
            }
            else if (!outcome.wasNoRecommendation && outcome.category != MatchCategory.NormalFailure)
            {
                paymentDelta = Mathf.RoundToInt((float)(GameEconomyManager.DefaultBaseMatchmakingFee * outcome.paymentMultiplier));
            }

            var caseRecord = new CompletedCaseRecord
            {
                outcomeId = outcome.outcomeId,
                dayResolved = eco != null ? eco.CurrentDay : 1,
                clientId = outcome.clientId,
                clientName = client != null ? client.displayName : outcome.clientId,
                clientOrigin = client != null ? client.originId : "",
                candidateId = outcome.candidateId,
                candidateName = cand != null ? cand.displayName : "",
                wasNoRecommendation = outcome.wasNoRecommendation,
                clientAcceptedOptIn = outcome.clientAcceptedOptIn,
                category = outcome.category,
                isSevere = outcome.isSevere,
                hasCompatibilityScore = outcome.hasCompatibilityScore,
                finalScore = outcome.finalScore,
                paymentDelta = paymentDelta,
                dealBreakerReason = outcome.dealBreakerReason
            };
            completedCaseRecords.Add(caseRecord);
            if (completedCasesLogView != null)
            {
                completedCasesLogView.SetCases(completedCaseRecords);
            }

            if (Application.isPlaying)
            {
                if (outcome.isSevere) AudioManager.Instance.PlayLawsuitPenalty();
                else if (outcome.category == MatchCategory.PerfectSuccess) AudioManager.Instance.PlayMatchPerfect();
                else if (outcome.category == MatchCategory.NormalSuccess) AudioManager.Instance.PlayMatchSuccess();
                else AudioManager.Instance.PlayMatchFailure();
            }

            if (outcomePopupView != null)
            {
                outcomePopupView.ShowOutcome(outcome, client, cand);
            }

            if (CountRemainingActiveClients() == 0)
            {
                UpdateAllClientsCompletedLabel();
            }

            UpdateSessionStatus();
        }

        public void StartClientSession(int clientIndex)
        {
            if (clientIds.Count == 0) return;

            currentClientIndex = Mathf.Clamp(clientIndex, 0, clientIds.Count - 1);
            string clientId = clientIds[currentClientIndex];

            var cfg = configAsset != null ? configAsset.config : MatchmakingConfig.CreateDefault();
            int quota = GameEconomyManager.HasInstance && GameEconomyManager.Instance != null
                ? GameEconomyManager.Instance.GetInterviewQuestionQuota()
                : -1;
            controller = new MatchmakingController(
                repo, db, evaluator, cfg, new SeededRandomSource(seed + currentClientIndex),
                new SevereFailureRule(), new InterviewManager(content, quota));
            controller.OutcomeResolved += OnOutcomeResolved;

            var op = controller.StartSession(clientId);
            if (!op.Success)
            {
                Debug.LogWarning("[MatchmakingUI] Mulai sesi: " + op.Error);
            }

            var clientRecord = repo.Get(clientId);

            if (clientProfileView != null) clientProfileView.SetCharacter(clientRecord, showAsCv: true);
            if (interviewView != null) interviewView.Bind(controller, clientId, clientRecord);
            if (candidateSelectionView != null) candidateSelectionView.Bind(controller, repo, clientId, clientRecord);

            if (clientSelectorText != null && clientRecord != null)
            {
                var avatarService = AlienAvatarService.Instance;
                var race = avatarService.GetRace(clientRecord.originId, clientRecord.characterId);
                int remaining = CountRemainingActiveClients();
                bool isDone = completedClientIds.Contains(clientId);
                clientSelectorText.text = string.Format("Klien [{0}/{1}] (Sisa: {2}){3}: {4} ({5})",
                    currentClientIndex + 1, clientIds.Count, remaining, isDone ? " [SELESAI]" : "",
                    clientRecord.displayName, avatarService.GetRaceLabel(race));
            }

            SwitchTab(TabState.ClientCv);
            UpdateSessionStatus();
        }

        public void NextClient()
        {
            if (clientIds.Count == 0) return;
            int next = FindNextActiveClientIndex(currentClientIndex, +1);
            if (next < 0)
            {
                UpdateAllClientsCompletedLabel();
                return;
            }
            StartClientSession(next);
        }

        public void PrevClient()
        {
            if (clientIds.Count == 0) return;
            int prev = FindNextActiveClientIndex(currentClientIndex, -1);
            if (prev < 0)
            {
                UpdateAllClientsCompletedLabel();
                return;
            }
            StartClientSession(prev);
        }

        public void SwitchTab(TabState tab)
        {
            currentTab = tab;

            if (controller != null && controller.CurrentSession != null)
            {
                if (tab == TabState.Interview)
                {
                    controller.BeginInterview();
                }
                else if (tab == TabState.CandidateSelection)
                {
                    if (controller.CurrentSession.state == SessionState.ClientReview ||
                        controller.CurrentSession.state == SessionState.Interviewing)
                    {
                        controller.CurrentSession.TryTransition(SessionState.CandidateSelection);
                    }
                }
            }

            if (cvPanelObj != null) cvPanelObj.SetActive(tab == TabState.ClientCv);
            if (interviewPanelObj != null) interviewPanelObj.SetActive(tab == TabState.Interview);
            if (candidatePanelObj != null) candidatePanelObj.SetActive(tab == TabState.CandidateSelection);
            if (casesLogPanelObj != null) casesLogPanelObj.SetActive(tab == TabState.CompletedCasesLog);
            if (tab == TabState.CompletedCasesLog && completedCasesLogView != null)
            {
                completedCasesLogView.SetCases(completedCaseRecords);
            }

            UpdateTabButtonStyles();
            UpdateSessionStatus();
        }

        private void UpdateTabButtonStyles()
        {
            Color activeCol = UIStyleHelper.ColorPrimary;
            Color inactiveCol = new Color(0.16f, 0.20f, 0.28f);

            SetButtonColor(tabCvBtn, currentTab == TabState.ClientCv ? activeCol : inactiveCol);
            SetButtonColor(tabInterviewBtn, currentTab == TabState.Interview ? activeCol : inactiveCol);
            SetButtonColor(tabCandidatesBtn, currentTab == TabState.CandidateSelection ? activeCol : inactiveCol);
            SetButtonColor(tabCasesLogBtn, currentTab == TabState.CompletedCasesLog ? activeCol : inactiveCol);
        }

        private void SetButtonColor(Button btn, Color c)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = c;
        }

        private void ConfigureTabButton(Button btn, float width)
        {
            if (btn == null) return;
            LayoutElement le = btn.GetComponent<LayoutElement>();
            if (le != null)
            {
                le.minWidth = width - 20;
                le.preferredWidth = width;
                le.flexibleWidth = 0;
                le.minHeight = 32;
                le.preferredHeight = 36;
                le.flexibleHeight = 0;
            }
            Text t = btn.GetComponentInChildren<Text>();
            if (t != null)
            {
                t.fontSize = 13;
                t.fontStyle = FontStyle.Bold;
            }
        }

        private void UpdateSessionStatus()
        {
            if (sessionStatusText == null || controller == null || controller.CurrentSession == null) return;
            string stateStr = controller.CurrentSession.state.ToString();
            sessionStatusText.text = "Status Sesi: " + stateStr;
        }

        [ContextMenu("Bangun Canvas UI")]
        public void EnsureUIHierarchy()
        {
            if (clientProfileView != null && interviewView != null && candidateSelectionView != null && locationNavManager != null) return;

            rootCanvas = FindFirstObjectByType<Canvas>();
            if (rootCanvas == null)
            {
                GameObject canvasObj = new GameObject("AlienLove_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                rootCanvas = canvasObj.GetComponent<Canvas>();
                rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            rootCanvas.pixelPerfect = true;

            CanvasScaler cs = rootCanvas.GetComponent<CanvasScaler>();
            if (cs == null) cs = rootCanvas.gameObject.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;
            cs.dynamicPixelsPerUnit = 2.5f;

            string[] oldNames = { "AlienLove_RootContainer", "MainMatchmakingUI", "OutcomePopup", "MenuModal", "WeeklySummaryModal", "EvictionModal", "DemoCompleteModal" };
            foreach (var n in oldNames)
            {
                var oldObj = rootCanvas.transform.Find(n);
                if (oldObj != null)
                {
                    if (Application.isPlaying) Destroy(oldObj.gameObject);
                    else DestroyImmediate(oldObj.gameObject);
                }
            }

            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject esObj = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
                Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
                if (inputSystemModule != null)
                {
                    esObj.AddComponent(inputSystemModule);
                }
                else
                {
                    esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                }
            }

            BuildScreenLayout(rootCanvas.transform);
        }

        private void BuildScreenLayout(Transform canvasTransform)
        {
            var eco = GameEconomyManager.Instance;

            GameObject appRoot = new GameObject("AlienLove_RootContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            appRoot.transform.SetParent(canvasTransform, false);
            UIStyleHelper.SetRectFull(appRoot.GetComponent<RectTransform>());

            var rootVlg = appRoot.GetComponent<VerticalLayoutGroup>();
            rootVlg.padding = new RectOffset(0, 0, 0, 0);
            rootVlg.spacing = 0;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            GameObject hudObj = new GameObject("MainHUD", typeof(RectTransform));
            hudObj.transform.SetParent(appRoot.transform, false);
            mainHUDView = hudObj.AddComponent<MainHUDView>();
            mainHUDView.Initialize();

            GameObject locationArea = new GameObject("LocationArea", typeof(RectTransform));
            locationArea.transform.SetParent(appRoot.transform, false);
            var lale = locationArea.AddComponent<LayoutElement>();
            lale.flexibleHeight = 1;
            lale.flexibleWidth = 1;
            UIStyleHelper.SetRectFull(locationArea.GetComponent<RectTransform>());

            GameObject officePanel = UIStyleHelper.CreatePanel(locationArea.transform, "MainMatchmakingUI", UIStyleHelper.ColorBgDark, new RectOffset(20, 20, 14, 14));
            RectTransform mrt = officePanel.GetComponent<RectTransform>();
            UIStyleHelper.SetRectFull(mrt);

            VerticalLayoutGroup mvlg = officePanel.GetComponent<VerticalLayoutGroup>();
            if (mvlg == null) mvlg = officePanel.AddComponent<VerticalLayoutGroup>();
            mvlg.padding = new RectOffset(20, 20, 14, 14);
            mvlg.spacing = 10;
            mvlg.childControlWidth = true;
            mvlg.childControlHeight = true;
            mvlg.childForceExpandWidth = true;
            mvlg.childForceExpandHeight = false;

            GameObject topBar = new GameObject("TopBar", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(Image));
            topBar.transform.SetParent(officePanel.transform, false);
            Image tbImg = topBar.GetComponent<Image>();
            tbImg.sprite = UIStyleHelper.WhiteSprite;
            tbImg.color = UIStyleHelper.ColorCardDark;
            tbImg.raycastTarget = false;

            HorizontalLayoutGroup tbHlg = topBar.GetComponent<HorizontalLayoutGroup>();
            tbHlg.padding = new RectOffset(16, 16, 8, 8);
            tbHlg.spacing = 14;
            tbHlg.childControlWidth = true;
            tbHlg.childControlHeight = true;
            tbHlg.childForceExpandWidth = false;
            tbHlg.childForceExpandHeight = false;

            LayoutElement tbLe = topBar.AddComponent<LayoutElement>();
            tbLe.minHeight = 52;
            tbLe.preferredHeight = 54;

            var titleText = UIStyleHelper.CreateText(topBar.transform, "Title", "MEJA KERJA KONSULTAN", 16, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            LayoutElement tLe = titleText.gameObject.AddComponent<LayoutElement>();
            tLe.minWidth = 210;
            tLe.preferredWidth = 220;

            Button prevBtn = UIStyleHelper.CreateButton(topBar.transform, "PrevClientBtn", "< Klien Sebelumnya", new Color(0.2f, 0.25f, 0.35f), () =>
            {
                PrevClient();
            });
            LayoutElement pbLe = prevBtn.GetComponent<LayoutElement>();
            pbLe.minWidth = 135;
            pbLe.preferredWidth = 145;

            clientSelectorText = UIStyleHelper.CreateText(topBar.transform, "ClientLabel", "Klien [1/6]: ...", 13, UIStyleHelper.ColorTextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);
            LayoutElement csLe = clientSelectorText.gameObject.AddComponent<LayoutElement>();
            csLe.flexibleWidth = 1;
            csLe.minWidth = 220;

            Button nextBtn = UIStyleHelper.CreateButton(topBar.transform, "NextClientBtn", "Klien Berikutnya >", new Color(0.2f, 0.25f, 0.35f), () =>
            {
                NextClient();
            });
            LayoutElement nbLe = nextBtn.GetComponent<LayoutElement>();
            nbLe.minWidth = 135;
            nbLe.preferredWidth = 145;

            sessionStatusText = UIStyleHelper.CreateText(topBar.transform, "SessionStatus", "Status: Review", 12, UIStyleHelper.ColorSuccess, FontStyle.Bold, TextAnchor.MiddleRight);
            LayoutElement ssLe = sessionStatusText.gameObject.AddComponent<LayoutElement>();
            ssLe.minWidth = 140;
            ssLe.preferredWidth = 150;

            finishWorkBtn = UIStyleHelper.CreateButton(topBar.transform, "FinishWorkBtn", "Tutup Kantor / Selesai Kerja", new Color(0.75f, 0.42f, 0.14f), () =>
            {
                FinishWorkAndLeaveOffice();
            });
            LayoutElement fwLe = finishWorkBtn.GetComponent<LayoutElement>();
            fwLe.minWidth = 195;
            fwLe.preferredWidth = 215;
            finishWorkBtnText = finishWorkBtn.GetComponentInChildren<Text>();
            if (finishWorkBtnText != null)
            {
                finishWorkBtnText.fontSize = 12;
                finishWorkBtnText.fontStyle = FontStyle.Bold;
            }
            UpdateFinishWorkButtonState(eco != null ? eco.CurrentPhase : DayPhase.WorkHours);

            Button menuBtn = UIStyleHelper.CreateButton(topBar.transform, "MenuBtn", "Menu", new Color(0.24f, 0.32f, 0.44f), () =>
            {
                if (menuModalView != null)
                {
                    string cName = (repo != null && clientIds.Count > currentClientIndex) ? repo.Get(clientIds[currentClientIndex])?.displayName : "";
                    menuModalView.Show(cName);
                }
            });
            LayoutElement mble = menuBtn.GetComponent<LayoutElement>();
            mble.minWidth = 85;
            mble.preferredWidth = 90;

            GameObject tabRow = new GameObject("TabRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            tabRow.transform.SetParent(officePanel.transform, false);
            HorizontalLayoutGroup trHlg = tabRow.GetComponent<HorizontalLayoutGroup>();
            trHlg.spacing = 8;
            trHlg.childControlWidth = true;
            trHlg.childControlHeight = true;
            trHlg.childForceExpandWidth = false;
            trHlg.childForceExpandHeight = false;

            LayoutElement trLe = tabRow.AddComponent<LayoutElement>();
            trLe.minHeight = 32;
            trLe.preferredHeight = 34;

            tabCvBtn = UIStyleHelper.CreateButton(tabRow.transform, "TabCv", "1. Formulir CV & Profil", UIStyleHelper.ColorPrimary, () =>
            {
                SwitchTab(TabState.ClientCv);
            });
            ConfigureTabButton(tabCvBtn, 220);

            tabInterviewBtn = UIStyleHelper.CreateButton(tabRow.transform, "TabInterview", "2. Jendela Wawancara", UIStyleHelper.ColorPrimary, () =>
            {
                SwitchTab(TabState.Interview);
            });
            ConfigureTabButton(tabInterviewBtn, 210);

            tabCandidatesBtn = UIStyleHelper.CreateButton(tabRow.transform, "TabCandidates", "3. Pemilihan Kandidat", UIStyleHelper.ColorPrimary, () =>
            {
                SwitchTab(TabState.CandidateSelection);
            });
            ConfigureTabButton(tabCandidatesBtn, 210);

            tabCasesLogBtn = UIStyleHelper.CreateButton(tabRow.transform, "TabCasesLog", "4. Log Kasus Selesai", UIStyleHelper.ColorPrimary, () =>
            {
                SwitchTab(TabState.CompletedCasesLog);
            });
            ConfigureTabButton(tabCasesLogBtn, 200);

            GameObject viewsContainer = new GameObject("ViewsContainer", typeof(RectTransform));
            viewsContainer.transform.SetParent(officePanel.transform, false);
            LayoutElement vcLe = viewsContainer.AddComponent<LayoutElement>();
            vcLe.flexibleHeight = 1;
            vcLe.flexibleWidth = 1;

            cvPanelObj = new GameObject("ClientProfileView", typeof(RectTransform));
            cvPanelObj.transform.SetParent(viewsContainer.transform, false);
            UIStyleHelper.SetRectFull(cvPanelObj.GetComponent<RectTransform>());
            clientProfileView = cvPanelObj.AddComponent<ProfileCardView>();
            clientProfileView.Initialize();

            interviewPanelObj = new GameObject("InterviewView", typeof(RectTransform));
            interviewPanelObj.transform.SetParent(viewsContainer.transform, false);
            UIStyleHelper.SetRectFull(interviewPanelObj.GetComponent<RectTransform>());
            interviewView = interviewPanelObj.AddComponent<InterviewView>();
            interviewView.Initialize();

            candidatePanelObj = new GameObject("CandidateSelectionView", typeof(RectTransform));
            candidatePanelObj.transform.SetParent(viewsContainer.transform, false);
            UIStyleHelper.SetRectFull(candidatePanelObj.GetComponent<RectTransform>());
            candidateSelectionView = candidatePanelObj.AddComponent<CandidateSelectionView>();
            candidateSelectionView.Initialize();

            casesLogPanelObj = new GameObject("CompletedCasesLogView", typeof(RectTransform));
            casesLogPanelObj.transform.SetParent(viewsContainer.transform, false);
            UIStyleHelper.SetRectFull(casesLogPanelObj.GetComponent<RectTransform>());
            completedCasesLogView = casesLogPanelObj.AddComponent<CompletedCasesLogView>();
            completedCasesLogView.Initialize();
            completedCasesLogView.SetCases(completedCaseRecords);

            candidateSelectionView.OnRecommended += (candId) =>
            {
                Debug.Log("[MatchmakingUI] Rekomendasi dikirim untuk kandidat: " + candId);
            };

            candidateSelectionView.OnDeclined += (optIn) =>
            {
                Debug.Log("[MatchmakingUI] Klien ditolak (Opt-In: " + optIn + ")");
            };

            locationNavManager = locationArea.AddComponent<LocationNavigationManager>();
            locationNavManager.Initialize(locationArea.transform, officePanel);

            mainHUDView.OnLocationRequested += (loc) =>
            {
                if (eco != null)
                {
                    string reason;
                    if (!DailyScheduleService.IsLocationAvailable(loc, eco.CurrentDay, eco.CurrentPhase, out reason))
                    {
                        if (loc == LocationType.Office)
                        {
                            eco.SetLocation(LocationType.Office);
                            SwitchTab(TabState.CompletedCasesLog);
                            if (sessionStatusText != null) sessionStatusText.text = "Kantor Tutup (Log Kasus)";
                            return;
                        }
                        Debug.LogWarning("[Schedule] " + reason);
                        return;
                    }
                    eco.SetLocation(loc);
                }
                else
                {
                    locationNavManager.SwitchLocation(loc);
                }
            };

            GameObject popupObj = new GameObject("OutcomePopup", typeof(RectTransform));
            popupObj.transform.SetParent(canvasTransform, false);
            UIStyleHelper.SetRectFull(popupObj.GetComponent<RectTransform>());
            outcomePopupView = popupObj.AddComponent<OutcomePopupView>();
            outcomePopupView.Initialize();
            outcomePopupView.OnNextClientRequested += NextClient;

            GameObject menuObj = new GameObject("MenuModal", typeof(RectTransform));
            menuObj.transform.SetParent(canvasTransform, false);
            UIStyleHelper.SetRectFull(menuObj.GetComponent<RectTransform>());
            menuModalView = menuObj.AddComponent<MenuModalView>();
            menuModalView.Initialize();
            menuModalView.OnSaveRequested += HandleSaveSession;
            menuModalView.OnLoadRequested += HandleLoadSession;
            menuModalView.OnTitleRequested += ReturnToTitleScreen;

            GameObject weeklyObj = new GameObject("WeeklySummaryModal", typeof(RectTransform));
            weeklyObj.transform.SetParent(canvasTransform, false);
            UIStyleHelper.SetRectFull(weeklyObj.GetComponent<RectTransform>());
            weeklySummaryModalView = weeklyObj.AddComponent<WeeklySummaryModalView>();
            weeklySummaryModalView.Initialize();

            GameObject evictionObj = new GameObject("EvictionModal", typeof(RectTransform));
            evictionObj.transform.SetParent(canvasTransform, false);
            UIStyleHelper.SetRectFull(evictionObj.GetComponent<RectTransform>());
            evictionGameOverModalView = evictionObj.AddComponent<EvictionGameOverModalView>();
            evictionGameOverModalView.Initialize();

            GameObject demoCompleteObj = new GameObject("DemoCompleteModal", typeof(RectTransform));
            demoCompleteObj.transform.SetParent(canvasTransform, false);
            UIStyleHelper.SetRectFull(demoCompleteObj.GetComponent<RectTransform>());
            demoCompleteModalView = demoCompleteObj.AddComponent<DemoCompleteModalView>();
            demoCompleteModalView.Initialize();

            if (weeklySummaryModalView != null)
            {
                weeklySummaryModalView.OnWeekAdvanceSuccess += () =>
                {
                    if (demoCompleteModalView != null)
                    {
                        demoCompleteModalView.ShowSummary(weeklySummaryModalView.CurrentReport, completedCaseRecords);
                    }
                };
            }

            if (demoCompleteModalView != null)
            {
                demoCompleteModalView.OnReplayRequested += () =>
                {
                    var activeEco = GameEconomyManager.Instance;
                    if (activeEco != null) activeEco.RestartGame();
                    InitializeCoreSystem();
                    StartClientSession(0);
                    SwitchTab(TabState.ClientCv);
                    if (locationNavManager != null) locationNavManager.SwitchLocation(LocationType.Office);
                };

                demoCompleteModalView.OnReturnToTitleRequested += ReturnToTitleScreen;
            }

            if (eco != null)
            {
                eco.OnWeeklyEvaluationTriggered += (report) =>
                {
                    if (Application.isPlaying) AudioManager.Instance.PlayRentPaid();
                    if (weeklySummaryModalView != null) weeklySummaryModalView.ShowReport(report);
                };

                eco.OnGameOverEviction += (reason) =>
                {
                    if (Application.isPlaying) AudioManager.Instance.PlayLawsuitPenalty();
                    if (evictionGameOverModalView != null) evictionGameOverModalView.ShowGameOver(reason);
                };
            }

            if (evictionGameOverModalView != null)
            {
                evictionGameOverModalView.OnRestartRequested += () =>
                {
                    InitializeCoreSystem();
                    StartClientSession(0);
                    SwitchTab(TabState.ClientCv);
                    if (locationNavManager != null) locationNavManager.SwitchLocation(LocationType.Office);
                };
            }

            SwitchTab(TabState.ClientCv);
        }

        public bool SaveSession()
        {
            var eco = GameEconomyManager.Instance;
            var cal = CalendarManager.HasInstance ? CalendarManager.Instance : null;
            var data = GameSaveSystem.CaptureGameState(eco, cal, db, progressionScheduler, completedClientIds, completedCaseRecords);
            bool savedFile = GameSaveSystem.SaveToFile(data);
            GameSaveSystem.SaveToPlayerPrefs(data);
            return savedFile;
        }

        public bool LoadSession()
        {
            GameSaveData data = GameSaveSystem.LoadFromFile() ?? GameSaveSystem.LoadFromPlayerPrefs();
            if (data == null) return false;

            InitializeCoreSystem();
            var eco = GameEconomyManager.Instance;
            var cal = CalendarManager.HasInstance ? CalendarManager.Instance : null;
            bool applied = GameSaveSystem.ApplyGameState(data, eco, cal, db, progressionScheduler);
            if (!applied) return false;

            completedClientIds.Clear();
            if (data.completedClientIds != null)
            {
                for (int i = 0; i < data.completedClientIds.Count; i++)
                {
                    if (!string.IsNullOrEmpty(data.completedClientIds[i]))
                        completedClientIds.Add(data.completedClientIds[i]);
                }
            }

            completedCaseRecords.Clear();
            if (data.completedCases != null)
            {
                completedCaseRecords.AddRange(data.completedCases);
            }
            if (completedCasesLogView != null) completedCasesLogView.SetCases(completedCaseRecords);

            RefreshUnlockedClientList();
            StartFirstActiveClient();

            if (mainHUDView != null) mainHUDView.RefreshHUD();
            if (candidateSelectionView != null) candidateSelectionView.RefreshCandidateList();
            if (locationNavManager != null && eco != null) locationNavManager.SwitchLocation(eco.CurrentLocation);
            return true;
        }

        public void ReturnToTitleScreen()
        {
            GameLaunchContext.ShouldLoadSavedGame = false;
            GameLaunchContext.HasEnteredFromTitleScreen = false;
            if (Application.CanStreamedLevelBeLoaded("TitleScreen"))
            {
                SceneManager.LoadScene("TitleScreen");
            }
            else
            {
                Debug.LogWarning("[MatchmakingUI] Scene 'TitleScreen' belum terdaftar di Build Settings.");
            }
        }

        private void HandleSaveSession()
        {
            bool ok = SaveSession();
            if (menuModalView != null)
            {
                menuModalView.ShowFeedback(
                    ok ? "Data sesi berhasil disimpan!" : "Tersimpan ke memori lokal (file gagal ditulis).",
                    ok);
            }
        }

        private void HandleLoadSession()
        {
            bool ok = LoadSession();
            if (menuModalView != null)
            {
                menuModalView.ShowFeedback(
                    ok ? "Data sesi berhasil dimuat kembali!" : "Belum ada data simpanan yang tersedia.",
                    ok);
            }
        }
    }
}
