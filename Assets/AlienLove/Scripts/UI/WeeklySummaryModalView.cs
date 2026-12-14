using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class WeeklySummaryModalView : MonoBehaviour
    {
        private Text weekTitleText;
        private Text receiptDetailsText;
        private Text finalStatusText;
        private Button proceedBtn;
        private Text proceedBtnLabel;

        private WeeklySummaryReport currentReport;

        public WeeklySummaryReport CurrentReport => currentReport;
        public event Action OnWeekAdvanceSuccess;
        public event Action<string> OnEvictionRequested;

        public void Initialize()
        {
            var mrt = GetComponent<RectTransform>();
            UIStyleHelper.SetRectFull(mrt);

            var backdropImg = gameObject.GetComponent<Image>();
            if (backdropImg == null) backdropImg = gameObject.AddComponent<Image>();
            backdropImg.sprite = UIStyleHelper.WhiteSprite;
            backdropImg.color = new Color(0.03f, 0.04f, 0.08f, 0.88f);
            backdropImg.raycastTarget = true;

            var receiptPanel = new GameObject("ReceiptPanel", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            receiptPanel.transform.SetParent(transform, false);

            var rrt = receiptPanel.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.5f, 0.5f);
            rrt.anchorMax = new Vector2(0.5f, 0.5f);
            rrt.pivot = new Vector2(0.5f, 0.5f);
            rrt.sizeDelta = new Vector2(560, 580);

            var rpImg = receiptPanel.GetComponent<Image>();
            rpImg.sprite = UIStyleHelper.WhiteSprite;
            rpImg.color = new Color(0.10f, 0.13f, 0.18f, 0.98f);

            var vlg = receiptPanel.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(28, 28, 24, 24);
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            weekTitleText = UIStyleHelper.CreateText(receiptPanel.transform, "WeekTitle", "FAKTUR EVALUASI MINGGU KE-1", 18, UIStyleHelper.ColorPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);
            UIStyleHelper.CreateText(receiptPanel.transform, "Sub", "BADAN MANAJEMEN DISTRIK & OTORITAS HUNIAN STASIUN", 11, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.MiddleCenter);

            var divider1 = UIStyleHelper.CreateText(receiptPanel.transform, "Div1", "==================================================", 11, UIStyleHelper.ColorBorder, FontStyle.Normal, TextAnchor.MiddleCenter);
            divider1.gameObject.AddComponent<LayoutElement>().minHeight = 16;

            var scrollRect = UIStyleHelper.CreateScrollView(receiptPanel.transform, "ReceiptScroll", out RectTransform contentRect);
            var scle = scrollRect.gameObject.AddComponent<LayoutElement>();
            scle.minHeight = 240;
            scle.flexibleHeight = 1;

            receiptDetailsText = UIStyleHelper.CreateText(contentRect.transform, "DetailsTxt", "Memuat data struk...", 13, UIStyleHelper.ColorTextPrimary, FontStyle.Normal, TextAnchor.UpperLeft);
            receiptDetailsText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var divider2 = UIStyleHelper.CreateText(receiptPanel.transform, "Div2", "==================================================", 11, UIStyleHelper.ColorBorder, FontStyle.Normal, TextAnchor.MiddleCenter);
            divider2.gameObject.AddComponent<LayoutElement>().minHeight = 16;

            finalStatusText = UIStyleHelper.CreateText(receiptPanel.transform, "StatusTxt", "STATUS: MEMVERIFIKASI...", 14, UIStyleHelper.ColorSuccess, FontStyle.Bold, TextAnchor.MiddleCenter);
            finalStatusText.gameObject.AddComponent<LayoutElement>().minHeight = 28;

            proceedBtn = UIStyleHelper.CreateButton(receiptPanel.transform, "ProceedBtn", "Bayar Sewa & Lanjut Minggu Baru", UIStyleHelper.ColorSuccess, () =>
            {
                OnProceedClicked();
            });
            proceedBtn.gameObject.AddComponent<LayoutElement>().minHeight = 44;
            proceedBtnLabel = proceedBtn.GetComponentInChildren<Text>();

            gameObject.SetActive(false);
        }

        public void ShowReport(WeeklySummaryReport report)
        {
            currentReport = report;
            gameObject.SetActive(true);

            if (weekTitleText != null)
            {
                weekTitleText.text = string.Format("FAKTUR EVALUASI MINGGU KE-{0}", report.weekNumber);
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("RINGKASAN AKUNTANSI 7 HARI:");
            sb.AppendLine(string.Format("• Saldo Awal Minggu           : +{0} cr", report.startingCredits));
            sb.AppendLine(string.Format("• Total Pendapatan Jasa Match : +{0} cr  ({1} match)", report.matchmakingEarnings, report.successfulMatches));
            sb.AppendLine(string.Format("• Total Pengeluaran Makanan   : -{0} cr", report.foodExpenses));
            if (report.daysStarved > 0)
            {
                sb.AppendLine(string.Format("  (Peringatan: Pemain berpuasa {0} hari karena kelaparan!)", report.daysStarved));
            }
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine(string.Format("• Saldo Kas Sebelum Sewa      : {0} cr", report.finalCreditsBeforeRent));
            sb.AppendLine(string.Format("• TAGIHAN SEWA APARTEMEN      : -{0} cr  (Wajib)", report.rentFee));
            sb.AppendLine("==================================================");

            if (report.canAffordRent)
            {
                sb.AppendLine(string.Format("• Sisa Laba Bersih Simpanan   : +{0} cr", report.netBalanceAfterRent));
                sb.AppendLine("\nCatatan Otoritas Hunian:");
                sb.AppendLine("[OK] Pembayaran sewa diterima tepat waktu.");
                sb.AppendLine("[OK] Izin operasional agensi diperpanjang untuk 1 minggu ke depan.");

                if (finalStatusText != null)
                {
                    finalStatusText.text = "STATUS: LUNAS & LOLOS EVALUASI!";
                    finalStatusText.color = UIStyleHelper.ColorSuccess;
                }

                if (proceedBtnLabel != null)
                {
                    proceedBtnLabel.text = string.Format("Bayar Sewa ({0} cr) & Lanjut ke Minggu {1}", report.rentFee, report.weekNumber + 1);
                }
                SetButtonColor(proceedBtn, UIStyleHelper.ColorSuccess);
            }
            else
            {
                sb.AppendLine(string.Format("• DEFISIT / KEKURANGAN SEWA   : {0} cr", report.netBalanceAfterRent));
                sb.AppendLine("\nCatatan Otoritas Hunian:");
                sb.AppendLine("[GAGAL] Saldo kredit Anda tidak mencukupi untuk melunasi sewa 50 cr.");
                sb.AppendLine("[GAGAL] Surat perintah pengosongan tempat (Eviction Notice) diterbitkan.");

                if (finalStatusText != null)
                {
                    finalStatusText.text = "STATUS: GAGAL BAYAR - PENGUSIRAN DITERBITKAN!";
                    finalStatusText.color = UIStyleHelper.ColorDanger;
                }

                if (proceedBtnLabel != null)
                {
                    proceedBtnLabel.text = "Hadapi Otoritas Distrik (Pengusiran)...";
                }
                SetButtonColor(proceedBtn, UIStyleHelper.ColorDanger);
            }

            if (receiptDetailsText != null)
            {
                receiptDetailsText.text = sb.ToString();
            }
        }

        private void OnProceedClicked()
        {
            if (currentReport == null) return;

            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            if (currentReport.canAffordRent)
            {
                string msg;
                eco.PayRentAndStartNextWeek(out msg);
                gameObject.SetActive(false);
                OnWeekAdvanceSuccess?.Invoke();
            }
            else
            {
                gameObject.SetActive(false);
                string failMsg = string.Format("Gagal membayar sewa apartemen {0} cr pada Hari ke-7 (Saldo kas hanya {1} cr).",
                    currentReport.rentFee, currentReport.finalCreditsBeforeRent);
                eco.TriggerEviction(failMsg);
                OnEvictionRequested?.Invoke(failMsg);
            }
        }

        private void SetButtonColor(Button btn, Color c)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = c;
        }
    }
}
