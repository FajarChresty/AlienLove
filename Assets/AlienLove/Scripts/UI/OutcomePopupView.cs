using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class OutcomePopupView : MonoBehaviour
    {
        private GameObject modalOverlay;
        private Image bannerBg;
        private Text bannerTitleText;

        private Text clientSatisfactionBadgeText;
        private Image clientSatisfactionBadgeBg;
        private Text feedbackQuoteText;

        private Text scoreBreakdownText;
        private Text multiplierText;
        private Text databaseReturnText;

        private Button nextClientButton;
        private Button closeButton;

        private bool isInitialized = false;
        public event Action OnNextClientRequested;

        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;
            BuildUI();
        }

        private void BuildUI()
        {
            modalOverlay = gameObject;
            UIStyleHelper.SetRectFull(modalOverlay.GetComponent<RectTransform>());

            Image overlayImg = modalOverlay.GetComponent<Image>();
            if (overlayImg == null) overlayImg = modalOverlay.AddComponent<Image>();
            overlayImg.sprite = UIStyleHelper.WhiteSprite;
            overlayImg.color = new Color(0, 0, 0, 0.82f);
            overlayImg.raycastTarget = true;

            GameObject dialogBox = new GameObject("ResultDialog", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            dialogBox.transform.SetParent(modalOverlay.transform, false);

            RectTransform drt = dialogBox.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.5f, 0.5f);
            drt.anchorMax = new Vector2(0.5f, 0.5f);
            drt.pivot = new Vector2(0.5f, 0.5f);
            drt.sizeDelta = new Vector2(640, 540);

            Image dbImg = dialogBox.GetComponent<Image>();
            dbImg.sprite = UIStyleHelper.WhiteSprite;
            dbImg.color = new Color(0.10f, 0.13f, 0.19f, 0.98f);
            dbImg.raycastTarget = true;

            VerticalLayoutGroup vlg = dialogBox.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 18, 18);
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject bannerObj = new GameObject("Banner", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            bannerObj.transform.SetParent(dialogBox.transform, false);
            bannerBg = bannerObj.GetComponent<Image>();
            bannerBg.sprite = UIStyleHelper.WhiteSprite;
            bannerBg.color = UIStyleHelper.ColorSuccess;
            bannerBg.raycastTarget = false;

            HorizontalLayoutGroup bHlg = bannerObj.GetComponent<HorizontalLayoutGroup>();
            bHlg.padding = new RectOffset(12, 12, 8, 8);
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;

            LayoutElement ble = bannerObj.AddComponent<LayoutElement>();
            ble.minHeight = 44;
            ble.preferredHeight = 44;
            ble.flexibleHeight = 0;

            bannerTitleText = UIStyleHelper.CreateText(bannerObj.transform, "Title", "HASIL REKOMENDASI", 16, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);

            GameObject satObj = new GameObject("SatisfactionRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(Image));
            satObj.transform.SetParent(dialogBox.transform, false);
            clientSatisfactionBadgeBg = satObj.GetComponent<Image>();
            clientSatisfactionBadgeBg.sprite = UIStyleHelper.WhiteSprite;
            clientSatisfactionBadgeBg.raycastTarget = false;

            HorizontalLayoutGroup sHlg = satObj.GetComponent<HorizontalLayoutGroup>();
            sHlg.padding = new RectOffset(10, 10, 6, 6);
            sHlg.childControlWidth = true;
            sHlg.childControlHeight = true;

            LayoutElement satLe = satObj.AddComponent<LayoutElement>();
            satLe.minHeight = 32;
            satLe.preferredHeight = 32;
            satLe.flexibleHeight = 0;

            clientSatisfactionBadgeText = UIStyleHelper.CreateText(satObj.transform, "SatisfactionBadge",
                "STATUS KEPUASAN KLIEN", 13, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);

            GameObject quoteBox = new GameObject("QuoteBox", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            quoteBox.transform.SetParent(dialogBox.transform, false);
            Image qbImg = quoteBox.GetComponent<Image>();
            qbImg.sprite = UIStyleHelper.WhiteSprite;
            qbImg.color = new Color(0.06f, 0.08f, 0.12f, 0.95f);
            qbImg.raycastTarget = false;

            LayoutElement qbLe = quoteBox.AddComponent<LayoutElement>();
            qbLe.minHeight = 110;
            qbLe.preferredHeight = 115;
            qbLe.flexibleHeight = 0;

            VerticalLayoutGroup qbVlg = quoteBox.GetComponent<VerticalLayoutGroup>();
            qbVlg.padding = new RectOffset(14, 14, 10, 10);
            qbVlg.spacing = 4;
            qbVlg.childControlWidth = true;
            qbVlg.childControlHeight = true;
            qbVlg.childForceExpandWidth = true;
            qbVlg.childForceExpandHeight = false;

            var ql = UIStyleHelper.CreateText(quoteBox.transform, "QuoteLabel", "Ulasan & Komentar Klien:", 11, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            ql.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            feedbackQuoteText = UIStyleHelper.CreateText(quoteBox.transform, "Quote",
                "\"...\"", 12, UIStyleHelper.ColorTextPrimary, FontStyle.Italic);
            feedbackQuoteText.lineSpacing = 1.25f;
            var fqLe = feedbackQuoteText.gameObject.AddComponent<LayoutElement>();
            fqLe.minHeight = 65;
            fqLe.preferredHeight = 75;
            fqLe.flexibleHeight = 1;

            GameObject statsBox = new GameObject("StatsBox", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            statsBox.transform.SetParent(dialogBox.transform, false);
            Image sbImg = statsBox.GetComponent<Image>();
            sbImg.sprite = UIStyleHelper.WhiteSprite;
            sbImg.color = new Color(0.06f, 0.08f, 0.12f, 0.95f);
            sbImg.raycastTarget = false;

            LayoutElement sbLe = statsBox.AddComponent<LayoutElement>();
            sbLe.minHeight = 135;
            sbLe.preferredHeight = 140;
            sbLe.flexibleHeight = 0;

            VerticalLayoutGroup sbVlg = statsBox.GetComponent<VerticalLayoutGroup>();
            sbVlg.padding = new RectOffset(14, 14, 10, 10);
            sbVlg.spacing = 6;
            sbVlg.childControlWidth = true;
            sbVlg.childControlHeight = true;
            sbVlg.childForceExpandWidth = true;
            sbVlg.childForceExpandHeight = false;

            scoreBreakdownText = UIStyleHelper.CreateText(statsBox.transform, "Score", "Skor Kecocokan: -", 12, UIStyleHelper.ColorTextPrimary, FontStyle.Bold);
            scoreBreakdownText.gameObject.AddComponent<LayoutElement>().preferredHeight = 36;

            multiplierText = UIStyleHelper.CreateText(statsBox.transform, "Multiplier", "Pengali Pembayaran: x1.0", 12, UIStyleHelper.ColorSuccess, FontStyle.Normal);
            multiplierText.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            databaseReturnText = UIStyleHelper.CreateText(statsBox.transform, "DbReturn", "Status Kandidat: -", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Normal);
            databaseReturnText.gameObject.AddComponent<LayoutElement>().preferredHeight = 36;

            GameObject btnRow = new GameObject("BtnRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            btnRow.transform.SetParent(dialogBox.transform, false);
            LayoutElement btnLe = btnRow.AddComponent<LayoutElement>();
            btnLe.minHeight = 44;
            btnLe.preferredHeight = 44;
            btnLe.flexibleHeight = 0;

            HorizontalLayoutGroup bRowHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            bRowHlg.spacing = 14;
            bRowHlg.childControlWidth = true;
            bRowHlg.childControlHeight = true;

            nextClientButton = UIStyleHelper.CreateButton(btnRow.transform, "NextClientBtn", "Lanjut ke Klien Berikutnya", UIStyleHelper.ColorPrimary, () =>
            {
                Hide();
                if (OnNextClientRequested != null) OnNextClientRequested();
            });

            closeButton = UIStyleHelper.CreateButton(btnRow.transform, "CloseBtn", "Tutup", new Color(0.25f, 0.3f, 0.4f), () =>
            {
                Hide();
            });

            Hide();
        }

        public void ShowOutcome(MatchOutcome outcome, CharacterRecord client, CharacterRecord candidate, int? processedCreditDelta = null)
        {
            Initialize();
            modalOverlay.SetActive(true);
            modalOverlay.transform.SetAsLastSibling();

            if (outcome == null) return;

            string clientName = client != null ? client.displayName : outcome.clientId;
            string candName = candidate != null ? candidate.displayName : (outcome.candidateId ?? "Tidak ada");

            Color bannerColor;
            string title;
            string satisfactionBadge;
            Color satBadgeColor;
            string quote;

            if (outcome.wasNoRecommendation)
            {
                bannerColor = new Color(0.35f, 0.4f, 0.5f);
                title = "SESI SELESAI (TANPA REKOMENDASI)";

                if (outcome.clientAcceptedOptIn)
                {
                    satisfactionBadge = "KLIEN SETUJU MASUK DATABASE (OPT-IN)";
                    satBadgeColor = UIStyleHelper.ColorPrimary;
                    quote = "Terima kasih telah jujur bahwa belum ada pasangan yang cocok hari ini. Saya bersedia menunggu dan masuk ke database agensi agar dihubungi bila ada kandidat masa depan.";
                }
                else
                {
                    satisfactionBadge = "KLIEN PULANG TANPA HASIL";
                    satBadgeColor = new Color(0.4f, 0.45f, 0.55f);
                    quote = "Sayang sekali belum ada yang cocok hari ini. Terima kasih atas sesi konsultasinya.";
                }
            }
            else
            {
                switch (outcome.category)
                {
                    case MatchCategory.PerfectSuccess:
                        bannerColor = new Color(0.95f, 0.77f, 0.1f);
                        title = "HASIL: KECOCOKAN SEMPURNA!";
                        satisfactionBadge = "KLIEN SANGAT PUAS & BAHAGIA!";
                        satBadgeColor = new Color(0.12f, 0.65f, 0.35f);
                        quote = "Luar biasa! Kami merasa sangat terhubung dan saling melengkapi sejak awal obrolan. Pelayanan agensi ini benar-benar luar biasa!";
                        break;

                    case MatchCategory.NormalSuccess:
                        bannerColor = UIStyleHelper.ColorSuccess;
                        title = "HASIL: PASANGAN BERHASIL!";
                        satisfactionBadge = "KLIEN MERASA PUAS";
                        satBadgeColor = new Color(0.12f, 0.58f, 0.32f);
                        quote = "Kencan kami berjalan cukup lancar dan menyenangkan. Kami sepakat untuk lanjut ke pertemuan berikutnya. Terima kasih atas bantuannya.";
                        break;

                    case MatchCategory.NormalFailure:
                        bannerColor = UIStyleHelper.ColorWarning;
                        title = "HASIL: KECOCOKAN KURANG SESUAI";
                        satisfactionBadge = "KLIEN KECEWA (TIDAK PUAS)";
                        satBadgeColor = new Color(0.85f, 0.45f, 0.15f);
                        quote = "Hmm... sepertinya kepribadian dan gaya hidup kami terlalu berbeda. Kami berdua merasa tidak ada kecocokan.";
                        break;

                    case MatchCategory.VeryBadFailure:
                        bannerColor = UIStyleHelper.ColorDanger;
                        title = outcome.dealBreakerViolated
                            ? "PELANGGARAN DEAL-BREAKER FATAL!"
                            : "HASIL: KEGAGALAN BERAT!";
                        satisfactionBadge = outcome.dealBreakerViolated
                            ? "PENOLAKAN FATAL (DEAL-BREAKER DILANGGAR!)"
                            : "KLIEN SANGAT MARAH & TRAUMA!";
                        satBadgeColor = new Color(0.75f, 0.15f, 0.2f);
                        quote = outcome.dealBreakerViolated && !string.IsNullOrEmpty(outcome.dealBreakerReason)
                            ? outcome.dealBreakerReason + ". Ini batas mutlak yang tidak bisa ditoleransi! Saya menuntut kompensasi!"
                            : "Ini bencana total! Kami langsung bertengkar hebat saat baru bertemu! Agensi Anda benar-benar tidak profesional merekomendasikan pasangan seperti ini!";
                        break;

                    default:
                        bannerColor = Color.gray;
                        title = "HASIL REKOMENDASI";
                        satisfactionBadge = "SELESAI";
                        satBadgeColor = Color.gray;
                        quote = "Sesi selesai.";
                        break;
                }
            }

            bannerBg.color = bannerColor;
            bannerTitleText.text = title;

            clientSatisfactionBadgeBg.color = satBadgeColor;
            clientSatisfactionBadgeText.text = satisfactionBadge;
            feedbackQuoteText.text = "\"" + quote + "\"";

            if (outcome.hasCompatibilityScore)
            {
                scoreBreakdownText.text = string.Format("Klien: {0}  |  Kandidat: {1}\nSkor Akhir: {2:0.00}%  (Trait: {3:0.00}%, Flag: {4:+0.00;-0.00;0}%)",
                    clientName, candName, outcome.finalScore, outcome.traitScore, outcome.flagScore);
            }
            else
            {
                scoreBreakdownText.text = string.Format("Klien: {0}\nKeputusan: Tidak ada rekomendasi yang diberikan.", clientName);
            }

            int baseFee = GameEconomyManager.DefaultBaseMatchmakingFee;
            int creditDelta = processedCreditDelta ?? GameEconomyManager.CalculateOutcomeCreditDelta(
                outcome,
                baseFee,
                GameEconomyManager.DefaultSevereLawsuitPenalty);
            string payoutNote;

            if (outcome.isSevere)
            {
                payoutNote = "(Denda Tuntutan)";
            }
            else if (outcome.wasNoRecommendation || outcome.category == MatchCategory.NormalFailure)
            {
                payoutNote = "(Tidak Ada Bayaran)";
            }
            else
            {
                if (outcome.category == MatchCategory.PerfectSuccess) payoutNote = "(Bonus Sempurna)";
                else if (creditDelta > baseFee) payoutNote = "(Bonus)";
                else if (creditDelta == baseFee) payoutNote = "(Standar)";
                else if (creditDelta > 0) payoutNote = "(Parsial)";
                else if (creditDelta < 0) payoutNote = "(Denda)";
                else payoutNote = "(Tidak Ada Bayaran)";
            }

            string creditLabel = creditDelta < 0 ? "Denda Dikenakan" : "Honor Didapat";
            string creditStr = creditDelta > 0 ? "+" + creditDelta : creditDelta.ToString();
            multiplierText.text = string.Format("{0}: {1} Credits  |  Pengali: x{2:0.00} {3}",
                creditLabel,
                creditStr,
                outcome.paymentMultiplier,
                payoutNote);
            multiplierText.color = creditDelta > 0
                ? UIStyleHelper.ColorSuccess
                : (creditDelta < 0 ? UIStyleHelper.ColorDanger : UIStyleHelper.ColorTextSecondary);

            string returnStatus;
            switch (outcome.candidateReturnDecision)
            {
                case CandidateReturnDecision.Returned: returnStatus = "Kandidat kembali ke database (tersedia untuk sesi berikutnya)."; break;
                case CandidateReturnDecision.Removed: returnStatus = "Kandidat dikeluarkan permanen dari database karena kegagalan berat."; break;
                case CandidateReturnDecision.NotReturned: returnStatus = "Kandidat tidak kembali ke database untuk sementara waktu."; break;
                default: returnStatus = outcome.wasNoRecommendation ? "Tidak melibatkan kandidat." : "Kandidat sudah tidak tersedia."; break;
            }
            databaseReturnText.text = "Status Database: " + returnStatus;
        }

        public void Hide()
        {
            if (modalOverlay != null) modalOverlay.SetActive(false);
        }
    }
}
