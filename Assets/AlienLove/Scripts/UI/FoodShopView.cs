using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class FoodShopView : MonoBehaviour
    {
        private Text creditsBadgeText;
        private Text statusText;
        private Text feedbackText;
        private readonly System.Collections.Generic.List<Button> buyButtons = new System.Collections.Generic.List<Button>();

        public void Initialize()
        {
            var vlg = gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 10, 10);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header
            var headerPanel = UIStyleHelper.CreatePanel(transform, "ShopHeader", UIStyleHelper.ColorCardDark, new RectOffset(18, 18, 14, 14));
            AddOutline(headerPanel, UIStyleHelper.ColorBorder);
            LayoutElement hle = headerPanel.AddComponent<LayoutElement>();
            hle.minHeight = 80;
            hle.preferredHeight = 84;
            hle.flexibleHeight = 0;

            UIStyleHelper.CreateText(headerPanel.transform, "Title", "KAFE & KIOS RANSUM STASIUN GALAKSI", 22, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            UIStyleHelper.CreateText(headerPanel.transform, "Sub", "Kebutuhan Makanan Harian: Pilih menu setiap hari agar stamina dan konsentrasi kerja tetap prima.", 15, UIStyleHelper.ColorTextSecondary);

            // Status Bar (Saldo + Status Makan)
            var statusRow = new GameObject("StatusBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            statusRow.transform.SetParent(transform, false);
            var srHlg = statusRow.GetComponent<HorizontalLayoutGroup>();
            srHlg.spacing = 12;
            srHlg.childControlWidth = true;
            srHlg.childControlHeight = true;
            srHlg.childForceExpandWidth = false;
            srHlg.childForceExpandHeight = true;

            LayoutElement sle = statusRow.AddComponent<LayoutElement>();
            sle.minHeight = 50;
            sle.preferredHeight = 54;
            sle.flexibleHeight = 0;

            var credBox = UIStyleHelper.CreatePanel(statusRow.transform, "CreditsBox", new Color(0.16f, 0.14f, 0.07f, 0.96f), new RectOffset(16, 16, 8, 8));
            AddOutline(credBox, new Color(0.55f, 0.42f, 0.14f, 0.8f));
            var cbLe = credBox.AddComponent<LayoutElement>();
            cbLe.minWidth = 250;
            cbLe.preferredWidth = 270;
            cbLe.flexibleWidth = 0;
            creditsBadgeText = UIStyleHelper.CreateText(credBox.transform, "CreditsTxt", "Saldo Anda: 40 cr", 16, UIStyleHelper.ColorWarning, FontStyle.Bold, TextAnchor.MiddleCenter);

            var statusPanel = UIStyleHelper.CreatePanel(statusRow.transform, "StatusPanel", new Color(0.10f, 0.14f, 0.22f, 0.96f), new RectOffset(16, 16, 8, 8));
            AddOutline(statusPanel, UIStyleHelper.ColorBorder);
            statusPanel.AddComponent<LayoutElement>().flexibleWidth = 1;
            statusText = UIStyleHelper.CreateText(statusPanel.transform, "StatusTxt", "Memuat status makanan...", 16, UIStyleHelper.ColorTextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);

            // 4 Kartu Menu
            var catalog = FoodDefinition.GetCatalog();
            var cardsRow = new GameObject("FoodCardsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cardsRow.transform.SetParent(transform, false);

            var crHlg = cardsRow.GetComponent<HorizontalLayoutGroup>();
            crHlg.padding = new RectOffset(0, 0, 0, 0);
            crHlg.spacing = 14;
            crHlg.childControlWidth = true;
            crHlg.childControlHeight = true;
            crHlg.childForceExpandWidth = true;
            crHlg.childForceExpandHeight = true;

            LayoutElement crLe = cardsRow.AddComponent<LayoutElement>();
            crLe.minHeight = 360;
            crLe.preferredHeight = 390;
            crLe.flexibleHeight = 0;

            buyButtons.Clear();
            foreach (var food in catalog)
            {
                CreateFoodCard(cardsRow.transform, food);
            }

            // Feedback Banner
            var fbPanel = UIStyleHelper.CreatePanel(transform, "FeedbackPanel", new Color(0.08f, 0.11f, 0.17f, 0.95f), new RectOffset(16, 16, 10, 10));
            AddOutline(fbPanel, new Color(0.18f, 0.26f, 0.36f, 0.7f));
            LayoutElement fble = fbPanel.AddComponent<LayoutElement>();
            fble.minHeight = 44;
            fble.preferredHeight = 48;
            fble.flexibleHeight = 0;

            feedbackText = UIStyleHelper.CreateText(fbPanel.transform, "FeedbackTxt", "Pilih menu ransum di atas untuk menyantap makanan hari ini.", 15, UIStyleHelper.ColorSuccess, FontStyle.Normal, TextAnchor.MiddleCenter);

            // Panduan Gizi & Info Kios
            var guideRow = new GameObject("NutritionGuideRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            guideRow.transform.SetParent(transform, false);
            var grHlg = guideRow.GetComponent<HorizontalLayoutGroup>();
            grHlg.spacing = 14;
            grHlg.childControlWidth = true;
            grHlg.childControlHeight = true;
            grHlg.childForceExpandWidth = true;
            grHlg.childForceExpandHeight = true;

            var grLe = guideRow.AddComponent<LayoutElement>();
            grLe.minHeight = 145;
            grLe.preferredHeight = 160;
            grLe.flexibleHeight = 0;

            var guideLeft = UIStyleHelper.CreatePanel(guideRow.transform, "GuideRulesCard", new Color(0.09f, 0.12f, 0.19f, 0.94f), new RectOffset(18, 18, 14, 14));
            AddOutline(guideLeft, UIStyleHelper.ColorBorder);
            guideLeft.AddComponent<LayoutElement>().flexibleWidth = 1.1f;
            UIStyleHelper.CreateText(guideLeft.transform, "GTitle", "PANDUAN KONSUMSI HARIAN", 16, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            var gBody = UIStyleHelper.CreateText(guideLeft.transform, "GBody",
                "• Konsumsi minimal 1 menu utama setiap hari sebelum tidur di Apartemen agar stamina & konsentrasi kerja tetap terjaga.\n" +
                "• Menu Utama (Simple / Standard / Premium) memenuhi kebutuhan makan harian penuh.\n" +
                "• Biskuit Energi (Snack) hanya camilan tambahan, sehingga Anda tetap perlu menu utama jika belum makan hari ini.",
                14, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.UpperLeft);
            gBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;

            var guideRight = UIStyleHelper.CreatePanel(guideRow.transform, "GuideTipsCard", new Color(0.09f, 0.12f, 0.19f, 0.94f), new RectOffset(18, 18, 14, 14));
            AddOutline(guideRight, UIStyleHelper.ColorBorder);
            guideRight.AddComponent<LayoutElement>().flexibleWidth = 0.9f;
            UIStyleHelper.CreateText(guideRight.transform, "TTitle", "TIPS MANAJEMEN ANGGARAN KONSULTAN", 16, UIStyleHelper.ColorWarning, FontStyle.Bold);
            var tBody = UIStyleHelper.CreateText(guideRight.transform, "TBody",
                "• Awal minggu (Hari 1-3): Ransum Sintetis (2 cr) atau Hidroponik (4 cr) membantu mengamankan target sewa 50 cr di Hari ke-7.\n" +
                "• Saat kas longgar: Steak Lumut Bintang (7 cr) memberi dorongan nutrisi mewah & moral agensi maksimal.",
                14, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.UpperLeft);
            tBody.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;

            RefreshStatus();
        }

        private void AddOutline(GameObject obj, Color color)
        {
            var outline = obj.GetComponent<Outline>();
            if (outline == null) outline = obj.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(1.2f, -1.2f);
        }

        private void CreateFoodCard(Transform parent, FoodDefinition food)
        {
            var card = UIStyleHelper.CreatePanel(parent, "Card_" + food.foodId, UIStyleHelper.ColorCardDark, new RectOffset(14, 14, 12, 14));
            AddOutline(card, Color.Lerp(UIStyleHelper.ColorBorder, food.placeholderColor, 0.35f));
            var cvlg = card.GetComponent<VerticalLayoutGroup>();
            cvlg.spacing = 10;

            // Top accent bar
            var accentBar = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            accentBar.transform.SetParent(card.transform, false);
            var abImg = accentBar.GetComponent<Image>();
            abImg.sprite = UIStyleHelper.WhiteSprite;
            abImg.color = food.placeholderColor;
            var abLe = accentBar.AddComponent<LayoutElement>();
            abLe.minHeight = 4;
            abLe.preferredHeight = 4;
            abLe.flexibleHeight = 0;

            // Banner Box
            var iconBox = new GameObject("DummyIconBox", typeof(RectTransform), typeof(Image));
            iconBox.transform.SetParent(card.transform, false);
            Image ibImg = iconBox.GetComponent<Image>();
            ibImg.sprite = UIStyleHelper.WhiteSprite;
            ibImg.color = Color.Lerp(food.placeholderColor, new Color(0.06f, 0.08f, 0.12f), 0.25f);

            LayoutElement ibLe = iconBox.AddComponent<LayoutElement>();
            ibLe.minHeight = 76;
            ibLe.preferredHeight = 84;
            ibLe.flexibleHeight = 0;

            string iconLabel = food.foodId == FoodId.Simple ? "[ RANSUM ]\nEKONOMIS" :
                              food.foodId == FoodId.Standard ? "[ HIDROPONIK ]\nREKOMENDASI" :
                              food.foodId == FoodId.Premium ? "[ PREMIUM ]\nHIDANGAN KOKI" : "[ SNACK ]\nCAMILAN EKSTRA";
            var iconTxt = UIStyleHelper.CreateText(iconBox.transform, "IconLabel", iconLabel, 15, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UIStyleHelper.SetRectFull(iconTxt.rectTransform);

            // Title + Cost Badge
            var titleRow = new GameObject("TitleRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            titleRow.transform.SetParent(card.transform, false);
            var trHlg = titleRow.GetComponent<HorizontalLayoutGroup>();
            trHlg.spacing = 8;
            trHlg.childControlWidth = true;
            trHlg.childControlHeight = true;
            trHlg.childForceExpandWidth = false;
            trHlg.childForceExpandHeight = false;
            var trLe = titleRow.AddComponent<LayoutElement>();
            trLe.minHeight = 34;
            trLe.preferredHeight = 36;
            trLe.flexibleHeight = 0;

            var nameTxt = UIStyleHelper.CreateText(titleRow.transform, "FoodName", food.displayName, 16, UIStyleHelper.ColorTextPrimary, FontStyle.Bold);
            nameTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var badgeObj = UIStyleHelper.CreateBadge(titleRow.transform, food.cost + " cr", new Color(0.25f, 0.20f, 0.08f), UIStyleHelper.ColorWarning);
            var badgeTxt = badgeObj.GetComponentInChildren<Text>();
            if (badgeTxt != null) badgeTxt.fontSize = 14;
            var badgeLe = badgeObj.GetComponent<LayoutElement>();
            if (badgeLe != null)
            {
                badgeLe.minHeight = 28;
                badgeLe.preferredHeight = 30;
            }

            // Subtle divider
            var divider = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            divider.transform.SetParent(card.transform, false);
            var divImg = divider.GetComponent<Image>();
            divImg.sprite = UIStyleHelper.WhiteSprite;
            divImg.color = new Color(0.24f, 0.32f, 0.44f, 0.45f);
            var divLe = divider.AddComponent<LayoutElement>();
            divLe.minHeight = 1;
            divLe.preferredHeight = 1;
            divLe.flexibleHeight = 0;

            // Description
            var descTxt = UIStyleHelper.CreateText(card.transform, "Desc", food.description, 15, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.UpperLeft);
            var dLe = descTxt.gameObject.AddComponent<LayoutElement>();
            dLe.minHeight = 58;
            dLe.flexibleHeight = 1;

            // Effect Pill
            var effectPanel = UIStyleHelper.CreatePanel(card.transform, "EffectBox", new Color(0.07f, 0.14f, 0.13f, 0.92f), new RectOffset(10, 10, 8, 8));
            var epLe = effectPanel.AddComponent<LayoutElement>();
            epLe.minHeight = 48;
            epLe.preferredHeight = 52;
            epLe.flexibleHeight = 0;
            UIStyleHelper.CreateText(effectPanel.transform, "Effect", food.effectDescription, 14, UIStyleHelper.ColorSuccess, FontStyle.Bold, TextAnchor.MiddleLeft);

            // Buy Button
            Button buyBtn = UIStyleHelper.CreateButton(card.transform, "BuyBtn", string.Format("Beli & Santap ({0} cr)", food.cost), UIStyleHelper.ColorPrimary, () =>
            {
                OnBuyClicked(food.foodId);
            });
            var buyTxt = buyBtn.GetComponentInChildren<Text>();
            if (buyTxt != null) buyTxt.fontSize = 15;
            var btnLe = buyBtn.GetComponent<LayoutElement>();
            if (btnLe != null)
            {
                btnLe.minHeight = 42;
                btnLe.preferredHeight = 46;
                btnLe.flexibleHeight = 0;
            }
            buyButtons.Add(buyBtn);
        }

        private void OnBuyClicked(FoodId foodId)
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            string message;
            bool success = eco.TryBuyFood(foodId, out message);

            if (Application.isPlaying)
            {
                if (success) AudioManager.Instance.PlayPurchase();
                else AudioManager.Instance.PlayMatchFailure();
            }

            if (feedbackText != null)
            {
                feedbackText.text = message;
                feedbackText.color = success ? UIStyleHelper.ColorSuccess : UIStyleHelper.ColorDanger;
            }

            RefreshStatus();
        }

        public void RefreshStatus()
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null || statusText == null) return;

            string foodLabel;
            Color foodCol;
            switch (eco.TodayFoodEaten)
            {
                case FoodId.Simple:
                    foodLabel = "Ransum Sintetis Standar (2 cr)";
                    foodCol = UIStyleHelper.ColorWarning;
                    break;
                case FoodId.Standard:
                    foodLabel = "Hidroponik Segar Seimbang (4 cr)";
                    foodCol = UIStyleHelper.ColorSuccess;
                    break;
                case FoodId.Premium:
                    foodLabel = "Steak Lumut Bintang Mewah (7 cr)";
                    foodCol = new Color(0.85f, 0.45f, 0.95f);
                    break;
                case FoodId.Snack:
                    foodLabel = "Biskuit Energi (Snack 2 cr) - Perlu menu utama!";
                    foodCol = UIStyleHelper.ColorWarning;
                    break;
                default:
                    foodLabel = "Belum makan hari ini! (Peringatan lapar saat tidur)";
                    foodCol = UIStyleHelper.ColorDanger;
                    break;
            }

            if (creditsBadgeText != null)
            {
                creditsBadgeText.text = string.Format("Saldo Anda: {0} cr", eco.Credits);
            }

            string hexCol = ColorUtility.ToHtmlStringRGB(foodCol);
            int quota = eco.GetInterviewQuestionQuota();
            string staminaLabel = eco.GetStaminaStatusLabel();
            statusText.text = string.Format("Makanan Hari Ini: <color=#{0}>{1}</color>  |  Stamina: {2} (Kuota Tanya: {3}/sesi)",
                hexCol, foodLabel, staminaLabel, quota);
        }
    }
}
