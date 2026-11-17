using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class FoodShopView : MonoBehaviour
    {
        private Text statusText;
        private Text feedbackText;
        private readonly System.Collections.Generic.List<Button> buyButtons = new System.Collections.Generic.List<Button>();

        public void Initialize()
        {
            var vlg = gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 16, 16);
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var headerPanel = UIStyleHelper.CreatePanel(transform, "ShopHeader", UIStyleHelper.ColorCardDark, new RectOffset(16, 16, 12, 12));
            LayoutElement hle = headerPanel.AddComponent<LayoutElement>();
            hle.minHeight = 72;
            hle.preferredHeight = 76;

            var title = UIStyleHelper.CreateText(headerPanel.transform, "Title", "KAFE & KIOS RANSUM STASIUN GALAKSI", 18, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            UIStyleHelper.CreateText(headerPanel.transform, "Sub", "Kebutuhan Makanan Harian (GDD Bab 8.5). Pilih makanan setiap hari agar stamina dan konsentrasi kerja tetap prima.", 12, UIStyleHelper.ColorTextSecondary);

            var statusPanel = UIStyleHelper.CreatePanel(transform, "StatusBar", new Color(0.12f, 0.16f, 0.24f, 0.95f), new RectOffset(16, 16, 10, 10));
            LayoutElement sle = statusPanel.AddComponent<LayoutElement>();
            sle.minHeight = 44;
            sle.preferredHeight = 48;

            statusText = UIStyleHelper.CreateText(statusPanel.transform, "StatusTxt", "Memuat status makanan...", 13, UIStyleHelper.ColorTextPrimary, FontStyle.Bold);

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
            crLe.minHeight = 240;
            crLe.preferredHeight = 260;

            buyButtons.Clear();
            foreach (var food in catalog)
            {
                CreateFoodCard(cardsRow.transform, food);
            }

            var fbPanel = UIStyleHelper.CreatePanel(transform, "FeedbackPanel", new Color(0.08f, 0.10f, 0.16f, 0.9f), new RectOffset(14, 14, 8, 8));
            LayoutElement fble = fbPanel.AddComponent<LayoutElement>();
            fble.minHeight = 36;
            fble.preferredHeight = 40;

            feedbackText = UIStyleHelper.CreateText(fbPanel.transform, "FeedbackTxt", "Pilih menu ransum di atas untuk menyantap makanan hari ini.", 12, UIStyleHelper.ColorSuccess, FontStyle.Normal, TextAnchor.MiddleCenter);

            RefreshStatus();
        }

        private void CreateFoodCard(Transform parent, FoodDefinition food)
        {
            var card = UIStyleHelper.CreatePanel(parent, "Card_" + food.foodId, UIStyleHelper.ColorCardDark, new RectOffset(14, 14, 14, 14));
            var cvlg = card.GetComponent<VerticalLayoutGroup>();
            cvlg.spacing = 8;

            var iconBox = new GameObject("DummyIconBox", typeof(RectTransform), typeof(Image));
            iconBox.transform.SetParent(card.transform, false);
            Image ibImg = iconBox.GetComponent<Image>();
            ibImg.sprite = UIStyleHelper.WhiteSprite;
            ibImg.color = food.placeholderColor;

            LayoutElement ibLe = iconBox.AddComponent<LayoutElement>();
            ibLe.minHeight = 70;
            ibLe.preferredHeight = 80;

            string iconLabel = food.foodId == FoodId.Simple ? "[RANSUM]" :
                              food.foodId == FoodId.Standard ? "[HIDROPONIK]" :
                              food.foodId == FoodId.Premium ? "[PREMIUM]" : "[SNACK]";
            var iconTxt = UIStyleHelper.CreateText(iconBox.transform, "IconLabel", iconLabel, 12, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UIStyleHelper.SetRectFull(iconTxt.rectTransform);

            var titleRow = new GameObject("TitleRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            titleRow.transform.SetParent(card.transform, false);
            var trHlg = titleRow.GetComponent<HorizontalLayoutGroup>();
            trHlg.childControlWidth = true;
            trHlg.childForceExpandWidth = false;

            var nameTxt = UIStyleHelper.CreateText(titleRow.transform, "FoodName", food.displayName, 13, UIStyleHelper.ColorTextPrimary, FontStyle.Bold);
            nameTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            UIStyleHelper.CreateBadge(titleRow.transform, food.cost + " cr", new Color(0.25f, 0.20f, 0.08f), UIStyleHelper.ColorWarning);

            var descTxt = UIStyleHelper.CreateText(card.transform, "Desc", food.description, 11, UIStyleHelper.ColorTextSecondary);
            var dLe = descTxt.gameObject.AddComponent<LayoutElement>();
            dLe.minHeight = 44;
            dLe.flexibleHeight = 1;

            var effectTxt = UIStyleHelper.CreateText(card.transform, "Effect", "• " + food.effectDescription, 11, UIStyleHelper.ColorSuccess);
            effectTxt.gameObject.AddComponent<LayoutElement>().minHeight = 24;

            Button buyBtn = UIStyleHelper.CreateButton(card.transform, "BuyBtn", string.Format("Beli & Santap ({0} cr)", food.cost), UIStyleHelper.ColorPrimary, () =>
            {
                OnBuyClicked(food.foodId);
            });
            buyButtons.Add(buyBtn);
        }

        private void OnBuyClicked(FoodId foodId)
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            string message;
            bool success = eco.TryBuyFood(foodId, out message);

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

            statusText.text = string.Format("Saldo Anda: {0} cr  |  Makanan Terkonsumsi Hari Ini: {1}", eco.Credits, foodLabel);
        }
    }
}
