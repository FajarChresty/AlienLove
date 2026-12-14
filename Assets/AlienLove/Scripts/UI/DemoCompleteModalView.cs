using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class DemoCompleteModalView : MonoBehaviour
    {
        private Text titleText;
        private Text gradeBadgeText;
        private Image gradeBadgeBg;
        private Text summaryBodyText;
        private Button replayBtn;
        private Button titleBtn;

        private bool isInitialized = false;

        public event Action OnReplayRequested;
        public event Action OnReturnToTitleRequested;

        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;
            BuildUI();
        }

        private void BuildUI()
        {
            var mrt = GetComponent<RectTransform>();
            if (mrt == null) mrt = gameObject.AddComponent<RectTransform>();
            UIStyleHelper.SetRectFull(mrt);

            var bgImg = gameObject.GetComponent<Image>();
            if (bgImg == null) bgImg = gameObject.AddComponent<Image>();
            bgImg.sprite = UIStyleHelper.WhiteSprite;
            bgImg.color = new Color(0.03f, 0.05f, 0.09f, 0.96f);
            bgImg.raycastTarget = true;

            var card = new GameObject("DemoCompleteCard", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            card.transform.SetParent(transform, false);

            var crt = card.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.pivot = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(680, 620);

            var cImg = card.GetComponent<Image>();
            cImg.sprite = UIStyleHelper.WhiteSprite;
            cImg.color = new Color(0.09f, 0.13f, 0.19f, 0.99f);

            var vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(28, 28, 24, 24);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            titleText = UIStyleHelper.CreateText(card.transform, "DemoTitle",
                "DEMO COMPLETE — MINGGU PERTAMA SELESAI!", 21, new Color(0.95f, 0.80f, 0.25f), FontStyle.Bold, TextAnchor.MiddleCenter);
            titleText.gameObject.AddComponent<LayoutElement>().minHeight = 32;

            var subtitle = UIStyleHelper.CreateText(card.transform, "DemoSub",
                "Evaluasi Sewa Hari ke-7 Lunas  •  Biro Jodoh Antargalaksi Nera (5351)", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.MiddleCenter);
            subtitle.gameObject.AddComponent<LayoutElement>().minHeight = 20;

            var gradeBox = new GameObject("GradeBanner", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            gradeBox.transform.SetParent(card.transform, false);
            gradeBadgeBg = gradeBox.GetComponent<Image>();
            gradeBadgeBg.sprite = UIStyleHelper.WhiteSprite;
            gradeBadgeBg.color = UIStyleHelper.ColorSuccess;
            gradeBox.AddComponent<LayoutElement>().minHeight = 38;

            var gHlg = gradeBox.GetComponent<HorizontalLayoutGroup>();
            gHlg.padding = new RectOffset(12, 12, 6, 6);
            gHlg.childControlWidth = true;
            gHlg.childControlHeight = true;

            gradeBadgeText = UIStyleHelper.CreateText(gradeBox.transform, "GradeTxt",
                "PERINGKAT PERFORMA MINGGUAN: A", 14, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);

            var scroll = UIStyleHelper.CreateScrollView(card.transform, "SummaryScroll", out RectTransform contentRect);
            var scLe = scroll.gameObject.AddComponent<LayoutElement>();
            scLe.minHeight = 320;
            scLe.flexibleHeight = 1;

            summaryBodyText = UIStyleHelper.CreateText(contentRect.transform, "SummaryBody",
                "Memuat ringkasan performa 1 minggu...", 13, UIStyleHelper.ColorTextPrimary, FontStyle.Normal, TextAnchor.UpperLeft);
            summaryBodyText.lineSpacing = 1.25f;
            summaryBodyText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var btnRow = new GameObject("ActionRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            btnRow.transform.SetParent(card.transform, false);
            var brHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            brHlg.spacing = 14;
            brHlg.childControlWidth = true;
            brHlg.childControlHeight = true;
            btnRow.AddComponent<LayoutElement>().minHeight = 46;

            replayBtn = UIStyleHelper.CreateButton(btnRow.transform, "ReplayBtn",
                "Main Ulang Demo (Replay)", UIStyleHelper.ColorPrimary, () =>
                {
                    Hide();
                    OnReplayRequested?.Invoke();
                });

            titleBtn = UIStyleHelper.CreateButton(btnRow.transform, "ReturnTitleBtn",
                "Kembali ke Title Screen", new Color(0.24f, 0.30f, 0.42f), () =>
                {
                    Hide();
                    OnReturnToTitleRequested?.Invoke();
                });

            gameObject.SetActive(false);
        }

        public void ShowSummary(WeeklySummaryReport report, IReadOnlyList<CompletedCaseRecord> completedCases = null)
        {
            Initialize();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            if (report == null)
            {
                report = new WeeklySummaryReport();
            }

            int perfectCount = 0;
            int normalSuccessCount = 0;
            int normalFailCount = 0;
            int severeFailCount = 0;
            int optInCount = 0;
            int noRecDeclinedCount = 0;

            if (completedCases != null)
            {
                for (int i = 0; i < completedCases.Count; i++)
                {
                    var c = completedCases[i];
                    if (c.wasNoRecommendation)
                    {
                        if (c.clientAcceptedOptIn) optInCount++;
                        else noRecDeclinedCount++;
                    }
                    else if (c.isSevere || c.category == MatchCategory.VeryBadFailure)
                    {
                        severeFailCount++;
                    }
                    else if (c.category == MatchCategory.PerfectSuccess)
                    {
                        perfectCount++;
                    }
                    else if (c.category == MatchCategory.NormalSuccess)
                    {
                        normalSuccessCount++;
                    }
                    else if (c.category == MatchCategory.NormalFailure)
                    {
                        normalFailCount++;
                    }
                }
            }

            string grade;
            string gradeTitle;
            Color gradeColor;
            EvaluateGrade(report, severeFailCount, out grade, out gradeTitle, out gradeColor);

            if (gradeBadgeBg != null) gradeBadgeBg.color = gradeColor;
            if (gradeBadgeText != null)
            {
                gradeBadgeText.text = string.Format("PERINGKAT PERFORMA 1 MINGGU: {0}  —  {1}", grade, gradeTitle);
            }

            float successRate = report.clientsServed > 0
                ? (report.successfulMatches * 100f) / report.clientsServed
                : 0f;

            var sb = new StringBuilder();
            sb.AppendLine("RINGKASAN EKONOMI (7 HARI):");
            sb.AppendLine(string.Format("• Saldo Awal Minggu             : {0} cr", report.startingCredits));
            sb.AppendLine(string.Format("• Pendapatan Jasa Matchmaking   : +{0} cr", report.matchmakingEarnings));
            sb.AppendLine(string.Format("• Pengeluaran Makanan           : -{0} cr", report.foodExpenses));
            sb.AppendLine(string.Format("• Denda Tuntutan Hukum          : -{0} cr", report.otherExpenses));
            sb.AppendLine(string.Format("• Sewa Apartemen Hari ke-7      : -{0} cr  (LUNAS)", report.rentFee));
            sb.AppendLine(string.Format("• Saldo Bersih Akhir Minggu     : {0} cr", report.netBalanceAfterRent));
            sb.AppendLine("");
            sb.AppendLine("RINGKASAN PERFORMA KONSULTAN:");
            sb.AppendLine(string.Format("• Total Klien Dilayani          : {0} klien", report.clientsServed));
            sb.AppendLine(string.Format("• Match Berhasil                : {0} pasangan ({1:0.0}%)", report.successfulMatches, successRate));
            sb.AppendLine(string.Format("• Hari Tanpa Makan (Kelaparan)  : {0} hari", report.daysStarved));

            if (completedCases != null && completedCases.Count > 0)
            {
                sb.AppendLine("");
                sb.AppendLine("RINCIAN HASIL KASUS SELESAI:");
                sb.AppendLine(string.Format("• Perfect Match                 : {0}", perfectCount));
                sb.AppendLine(string.Format("• Normal / Strong Match         : {0}", normalSuccessCount));
                sb.AppendLine(string.Format("• Normal Failure (0 cr)         : {0}", normalFailCount));
                sb.AppendLine(string.Format("• Severe Failure / Tuntutan     : {0}", severeFailCount));
                sb.AppendLine(string.Format("• Tanpa Rekomendasi (Opt-In)    : {0}  |  Tolak: {1}", optInCount, noRecDeclinedCount));
            }

            sb.AppendLine("");
            sb.AppendLine("Terima kasih telah memainkan Demo Alien Love! Anda telah berhasil bertahan melewati minggu pertama di Planet Nera dan menjaga biro jodoh tetap beroperasi.");

            if (summaryBodyText != null)
            {
                summaryBodyText.text = sb.ToString();
            }
        }

        private static void EvaluateGrade(WeeklySummaryReport report, int severeCount, out string grade, out string title, out Color color)
        {
            if (report.successfulMatches >= 5 && severeCount == 0 && report.daysStarved == 0 && report.netBalanceAfterRent >= 30)
            {
                grade = "S";
                title = "Cupid Antargalaksi Teladan";
                color = new Color(0.80f, 0.62f, 0.10f);
            }
            else if (report.successfulMatches >= 3 && severeCount == 0)
            {
                grade = "A";
                title = "Mak Comblang Andal";
                color = UIStyleHelper.ColorSuccess;
            }
            else if (report.successfulMatches >= 1)
            {
                grade = "B";
                title = "Konsultan Bertahan";
                color = UIStyleHelper.ColorPrimary;
            }
            else
            {
                grade = "C";
                title = "Mak Comblang Pemula";
                color = UIStyleHelper.ColorWarning;
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
