using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class CompletedCasesLogView : MonoBehaviour
    {
        public enum LogFilter
        {
            All,
            SuccessOnly,
            FailureOrPenalty,
            NoRecommendation
        }

        private Text summaryStatsText;
        private RectTransform listContentRect;
        private Button filterAllBtn;
        private Button filterSuccessBtn;
        private Button filterFailBtn;
        private Button filterNoRecBtn;

        private readonly List<CompletedCaseRecord> allCases = new List<CompletedCaseRecord>();
        private LogFilter currentFilter = LogFilter.All;
        private bool isInitialized = false;

        public IReadOnlyList<CompletedCaseRecord> Cases => allCases;

        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;
            BuildUI();
        }

        private void BuildUI()
        {
            var rootRt = GetComponent<RectTransform>();
            if (rootRt == null) rootRt = gameObject.AddComponent<RectTransform>();
            UIStyleHelper.SetRectFull(rootRt);

            var bgImg = gameObject.GetComponent<Image>();
            if (bgImg == null) bgImg = gameObject.AddComponent<Image>();
            bgImg.sprite = UIStyleHelper.WhiteSprite;
            bgImg.color = UIStyleHelper.ColorCardDark;
            bgImg.raycastTarget = false;

            var vlg = gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 14, 14);
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var headerBar = UIStyleHelper.CreatePanel(transform, "LogHeaderBar", new Color(0.08f, 0.11f, 0.16f, 0.98f), new RectOffset(14, 14, 10, 10));
            var hLe = headerBar.AddComponent<LayoutElement>();
            hLe.minHeight = 58;
            hLe.preferredHeight = 62;

            var title = UIStyleHelper.CreateText(headerBar.transform, "LogTitle", "LOG RIWAYAT KASUS SELESAI (COMPLETED CASES LOG)", 16, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            summaryStatsText = UIStyleHelper.CreateText(headerBar.transform, "LogSummaryStats",
                "Total Kasus: 0  |  Sukses: 0  |  Gagal/Denda: 0  |  Total Bersih: 0 cr",
                12, UIStyleHelper.ColorTextSecondary, FontStyle.Normal);
            summaryStatsText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            var filterRow = new GameObject("FilterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            filterRow.transform.SetParent(transform, false);
            var fHlg = filterRow.GetComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 8;
            fHlg.childControlWidth = true;
            fHlg.childControlHeight = true;
            fHlg.childForceExpandWidth = false;
            var fLe = filterRow.AddComponent<LayoutElement>();
            fLe.minHeight = 32;
            fLe.preferredHeight = 34;

            filterAllBtn = CreateFilterButton(filterRow.transform, "FilterAll", "Semua Kasus", 130, () => SetFilter(LogFilter.All));
            filterSuccessBtn = CreateFilterButton(filterRow.transform, "FilterSuccess", "Match Sukses", 130, () => SetFilter(LogFilter.SuccessOnly));
            filterFailBtn = CreateFilterButton(filterRow.transform, "FilterFail", "Gagal & Denda", 135, () => SetFilter(LogFilter.FailureOrPenalty));
            filterNoRecBtn = CreateFilterButton(filterRow.transform, "FilterNoRec", "Tanpa Rekomendasi", 160, () => SetFilter(LogFilter.NoRecommendation));

            var scroll = UIStyleHelper.CreateScrollView(transform, "CasesScroll", out listContentRect);
            var sLe = scroll.gameObject.AddComponent<LayoutElement>();
            sLe.flexibleHeight = 1;
            sLe.flexibleWidth = 1;

            UpdateFilterButtonColors();
            RefreshList();
        }

        private Button CreateFilterButton(Transform parent, string name, string label, float width, Action onClick)
        {
            var btn = UIStyleHelper.CreateButton(parent, name, label, new Color(0.16f, 0.20f, 0.28f), onClick);
            var le = btn.GetComponent<LayoutElement>();
            le.minWidth = width - 10;
            le.preferredWidth = width;
            le.minHeight = 30;
            le.preferredHeight = 32;
            var txt = btn.GetComponentInChildren<Text>();
            if (txt != null) txt.fontSize = 12;
            return btn;
        }

        public void SetFilter(LogFilter filter)
        {
            currentFilter = filter;
            UpdateFilterButtonColors();
            RefreshList();
        }

        public void SetCases(IEnumerable<CompletedCaseRecord> cases)
        {
            Initialize();
            allCases.Clear();
            if (cases != null)
            {
                allCases.AddRange(cases);
            }
            RefreshList();
        }

        public void AddCase(CompletedCaseRecord record)
        {
            if (record == null) return;
            Initialize();
            allCases.Add(record);
            RefreshList();
        }

        private void UpdateFilterButtonColors()
        {
            SetBtnColor(filterAllBtn, currentFilter == LogFilter.All ? UIStyleHelper.ColorPrimary : new Color(0.16f, 0.20f, 0.28f));
            SetBtnColor(filterSuccessBtn, currentFilter == LogFilter.SuccessOnly ? UIStyleHelper.ColorSuccess : new Color(0.16f, 0.20f, 0.28f));
            SetBtnColor(filterFailBtn, currentFilter == LogFilter.FailureOrPenalty ? UIStyleHelper.ColorDanger : new Color(0.16f, 0.20f, 0.28f));
            SetBtnColor(filterNoRecBtn, currentFilter == LogFilter.NoRecommendation ? new Color(0.35f, 0.42f, 0.55f) : new Color(0.16f, 0.20f, 0.28f));
        }

        private void SetBtnColor(Button btn, Color c)
        {
            if (btn == null) return;
            var img = btn.GetComponent<Image>();
            if (img != null) img.color = c;
        }

        public void RefreshList()
        {
            if (listContentRect == null) return;

            for (int i = listContentRect.childCount - 1; i >= 0; i--)
            {
                var child = listContentRect.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }

            int total = allCases.Count;
            int successCount = 0;
            int failOrPenaltyCount = 0;
            int netCredits = 0;

            for (int i = 0; i < allCases.Count; i++)
            {
                var c = allCases[i];
                netCredits += c.paymentDelta;
                if (!c.wasNoRecommendation && (c.category == MatchCategory.PerfectSuccess || c.category == MatchCategory.NormalSuccess))
                    successCount++;
                else if (!c.wasNoRecommendation && (c.isSevere || c.category == MatchCategory.NormalFailure || c.category == MatchCategory.VeryBadFailure))
                    failOrPenaltyCount++;
            }

            if (summaryStatsText != null)
            {
                string netStr = netCredits >= 0 ? "+" + netCredits : netCredits.ToString();
                summaryStatsText.text = string.Format(
                    "Total Kasus: {0}  |  Sukses: {1}  |  Gagal/Denda: {2}  |  Total Bersih: {3} cr",
                    total, successCount, failOrPenaltyCount, netStr);
            }

            int shown = 0;
            for (int i = allCases.Count - 1; i >= 0; i--)
            {
                var c = allCases[i];
                if (!MatchesFilter(c)) continue;
                CreateCaseRow(c, i + 1);
                shown++;
            }

            if (shown == 0)
            {
                var emptyPanel = UIStyleHelper.CreatePanel(listContentRect, "EmptyState", new Color(0.08f, 0.10f, 0.14f, 0.85f), new RectOffset(16, 16, 20, 20));
                emptyPanel.AddComponent<LayoutElement>().minHeight = 72;
                string emptyMsg = total == 0
                    ? "Belum ada kasus yang diselesaikan. Selesaikan konsultasi klien di tab Pemilihan Kandidat untuk mencatat riwayat di sini."
                    : "Tidak ada kasus yang cocok dengan filter yang dipilih.";
                var emptyTxt = UIStyleHelper.CreateText(emptyPanel.transform, "EmptyTxt", emptyMsg, 13, UIStyleHelper.ColorTextSecondary, FontStyle.Italic, TextAnchor.MiddleCenter);
                emptyTxt.gameObject.AddComponent<LayoutElement>().minHeight = 32;
            }
        }

        private bool MatchesFilter(CompletedCaseRecord c)
        {
            switch (currentFilter)
            {
                case LogFilter.SuccessOnly:
                    return !c.wasNoRecommendation && (c.category == MatchCategory.PerfectSuccess || c.category == MatchCategory.NormalSuccess);
                case LogFilter.FailureOrPenalty:
                    return !c.wasNoRecommendation && (c.isSevere || c.category == MatchCategory.NormalFailure || c.category == MatchCategory.VeryBadFailure);
                case LogFilter.NoRecommendation:
                    return c.wasNoRecommendation;
                default:
                    return true;
            }
        }

        private void CreateCaseRow(CompletedCaseRecord c, int caseNumber)
        {
            var card = UIStyleHelper.CreatePanel(listContentRect, "CaseRow_" + caseNumber, new Color(0.08f, 0.11f, 0.16f, 0.98f), new RectOffset(14, 14, 10, 10));
            var cardVlg = card.GetComponent<VerticalLayoutGroup>();
            cardVlg.spacing = 6;
            var cardLe = card.AddComponent<LayoutElement>();
            cardLe.minHeight = string.IsNullOrEmpty(c.dealBreakerReason) ? 74 : 92;

            var topRow = new GameObject("TopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            topRow.transform.SetParent(card.transform, false);
            var trHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            trHlg.spacing = 10;
            trHlg.childControlWidth = true;
            trHlg.childControlHeight = true;
            trHlg.childForceExpandWidth = false;
            topRow.AddComponent<LayoutElement>().minHeight = 24;

            string clientLabel = string.Format("#{0} [Hari {1}] {2}{3}",
                caseNumber,
                Mathf.Max(1, c.dayResolved),
                string.IsNullOrEmpty(c.clientName) ? c.clientId : c.clientName,
                string.IsNullOrEmpty(c.clientOrigin) ? "" : " (" + c.clientOrigin + ")");
            var clientTxt = UIStyleHelper.CreateText(topRow.transform, "ClientTxt", clientLabel, 13, Color.white, FontStyle.Bold);
            clientTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            string categoryLabel;
            Color categoryColor;
            ResolveCategoryDisplay(c, out categoryLabel, out categoryColor);

            var badge = UIStyleHelper.CreateBadge(topRow.transform, categoryLabel, categoryColor, Color.white);
            badge.GetComponent<LayoutElement>().minWidth = 130;

            string paymentStr;
            Color paymentColor;
            if (c.paymentDelta > 0)
            {
                paymentStr = string.Format("+{0} cr", c.paymentDelta);
                paymentColor = UIStyleHelper.ColorSuccess;
            }
            else if (c.paymentDelta < 0)
            {
                paymentStr = string.Format("{0} cr (Denda)", c.paymentDelta);
                paymentColor = UIStyleHelper.ColorDanger;
            }
            else
            {
                paymentStr = "0 cr";
                paymentColor = UIStyleHelper.ColorTextSecondary;
            }

            var payTxt = UIStyleHelper.CreateText(topRow.transform, "PaymentTxt", paymentStr, 13, paymentColor, FontStyle.Bold, TextAnchor.MiddleRight);
            var payLe = payTxt.gameObject.AddComponent<LayoutElement>();
            payLe.minWidth = 115;
            payLe.preferredWidth = 125;

            var detailRow = new GameObject("DetailRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            detailRow.transform.SetParent(card.transform, false);
            var drHlg = detailRow.GetComponent<HorizontalLayoutGroup>();
            drHlg.spacing = 12;
            drHlg.childControlWidth = true;
            drHlg.childControlHeight = true;
            drHlg.childForceExpandWidth = false;
            detailRow.AddComponent<LayoutElement>().minHeight = 20;

            string candStr;
            if (c.wasNoRecommendation)
            {
                candStr = c.clientAcceptedOptIn
                    ? "Keputusan: Tanpa Rekomendasi -> Klien Masuk Database (Opt-In)"
                    : "Keputusan: Tanpa Rekomendasi -> Klien Pulang (Menolak Opt-In)";
            }
            else
            {
                candStr = "Kandidat Terpilih: " + (string.IsNullOrEmpty(c.candidateName) ? c.candidateId : c.candidateName);
            }

            var candTxt = UIStyleHelper.CreateText(detailRow.transform, "CandTxt", candStr, 12, UIStyleHelper.ColorTextSecondary);
            candTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            string scoreStr = c.hasCompatibilityScore
                ? string.Format("Skor Akhir: {0:0.00}%", c.finalScore)
                : "Skor Akhir: -";
            var scoreTxt = UIStyleHelper.CreateText(detailRow.transform, "ScoreTxt", scoreStr, 12, UIStyleHelper.ColorTextPrimary, FontStyle.Bold, TextAnchor.MiddleRight);
            var scoreLe = scoreTxt.gameObject.AddComponent<LayoutElement>();
            scoreLe.minWidth = 140;
            scoreLe.preferredWidth = 150;

            if (!string.IsNullOrEmpty(c.dealBreakerReason))
            {
                var dbTxt = UIStyleHelper.CreateText(card.transform, "DealBreakerTxt",
                    "Catatan Pelanggaran: " + c.dealBreakerReason, 11, new Color(1f, 0.55f, 0.55f), FontStyle.Italic);
                dbTxt.gameObject.AddComponent<LayoutElement>().minHeight = 16;
            }
        }

        private static void ResolveCategoryDisplay(CompletedCaseRecord c, out string label, out Color color)
        {
            if (c.wasNoRecommendation)
            {
                if (c.clientAcceptedOptIn)
                {
                    label = "Opt-In Database";
                    color = UIStyleHelper.ColorPrimary;
                }
                else
                {
                    label = "Tanpa Hasil";
                    color = new Color(0.35f, 0.40f, 0.48f);
                }
                return;
            }

            if (c.isSevere || c.category == MatchCategory.VeryBadFailure)
            {
                label = "Severe Failure";
                color = UIStyleHelper.ColorDanger;
                return;
            }

            switch (c.category)
            {
                case MatchCategory.PerfectSuccess:
                    label = "Perfect Match";
                    color = new Color(0.75f, 0.58f, 0.10f);
                    break;
                case MatchCategory.NormalSuccess:
                    label = "Match Sukses";
                    color = UIStyleHelper.ColorSuccess;
                    break;
                case MatchCategory.NormalFailure:
                    label = "Normal Failure";
                    color = UIStyleHelper.ColorWarning;
                    break;
                default:
                    label = "Selesai";
                    color = Color.gray;
                    break;
            }
        }
    }
}
