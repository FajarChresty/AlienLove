using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class MainHUDView : MonoBehaviour
    {
        private Text creditsText;
        private Text calendarPhaseText;
        private Text foodStatusText;
        private Text rentTargetText;
        private Text locationBadgeText;

        private Button navOfficeBtn;
        private Button navHomeBtn;
        private Button navDowntownBtn;

        public event Action<LocationType> OnLocationRequested;

        public void Initialize()
        {
            var mrt = GetComponent<RectTransform>();
            if (mrt == null) mrt = gameObject.AddComponent<RectTransform>();

            var hlg = gameObject.GetComponent<HorizontalLayoutGroup>();
            if (hlg == null) hlg = gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 6, 6);
            hlg.spacing = 12;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var img = gameObject.GetComponent<Image>();
            if (img == null) img = gameObject.AddComponent<Image>();
            img.sprite = UIStyleHelper.WhiteSprite;
            img.color = new Color(0.08f, 0.10f, 0.15f, 0.98f);

            var le = gameObject.GetComponent<LayoutElement>();
            if (le == null) le = gameObject.AddComponent<LayoutElement>();
            le.minHeight = 48;
            le.preferredHeight = 52;

            var credPanel = UIStyleHelper.CreatePanel(transform, "CreditsBadge", new Color(0.18f, 0.15f, 0.06f), new RectOffset(10, 10, 4, 4));
            var cple = credPanel.AddComponent<LayoutElement>();
            cple.minWidth = 140;
            cple.preferredWidth = 150;
            creditsText = UIStyleHelper.CreateText(credPanel.transform, "CreditsTxt", "Credits: 40 cr", 14, UIStyleHelper.ColorWarning, FontStyle.Bold, TextAnchor.MiddleCenter);

            var calPanel = UIStyleHelper.CreatePanel(transform, "CalendarBadge", new Color(0.12f, 0.16f, 0.24f), new RectOffset(10, 10, 4, 4));
            var calLe = calPanel.AddComponent<LayoutElement>();
            calLe.minWidth = 200;
            calLe.preferredWidth = 220;
            calendarPhaseText = UIStyleHelper.CreateText(calPanel.transform, "CalendarTxt", "Hari: 1 / 7 (Fase: Jam Kerja)", 12, UIStyleHelper.ColorTextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);

            var foodPanel = UIStyleHelper.CreatePanel(transform, "FoodBadge", new Color(0.10f, 0.14f, 0.18f), new RectOffset(10, 10, 4, 4));
            var foodLe = foodPanel.AddComponent<LayoutElement>();
            foodLe.minWidth = 180;
            foodLe.preferredWidth = 200;
            foodStatusText = UIStyleHelper.CreateText(foodPanel.transform, "FoodTxt", "Makan: Belum Makan", 12, UIStyleHelper.ColorDanger, FontStyle.Normal, TextAnchor.MiddleCenter);

            var rentPanel = UIStyleHelper.CreatePanel(transform, "RentBadge", new Color(0.14f, 0.10f, 0.12f), new RectOffset(10, 10, 4, 4));
            var rentLe = rentPanel.AddComponent<LayoutElement>();
            rentLe.minWidth = 160;
            rentLe.preferredWidth = 180;
            rentTargetText = UIStyleHelper.CreateText(rentPanel.transform, "RentTxt", "Sewa: 50 cr (Hari 7)", 12, new Color(0.95f, 0.55f, 0.55f), FontStyle.Normal, TextAnchor.MiddleCenter);

            var spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(transform, false);
            spacer.GetComponent<LayoutElement>().flexibleWidth = 1;

            navOfficeBtn = UIStyleHelper.CreateButton(transform, "NavOffice", "🏢 Kantor", UIStyleHelper.ColorPrimary, () =>
            {
                OnLocationRequested?.Invoke(LocationType.Office);
            });
            SetNavBtnWidth(navOfficeBtn, 95);

            navDowntownBtn = UIStyleHelper.CreateButton(transform, "NavDowntown", "🏙️ Kota/Kafe", new Color(0.18f, 0.25f, 0.38f), () =>
            {
                OnLocationRequested?.Invoke(LocationType.Downtown);
            });
            SetNavBtnWidth(navDowntownBtn, 105);

            navHomeBtn = UIStyleHelper.CreateButton(transform, "NavHome", "🏠 Rumah", new Color(0.28f, 0.24f, 0.18f), () =>
            {
                OnLocationRequested?.Invoke(LocationType.Home);
            });
            SetNavBtnWidth(navHomeBtn, 95);

            BindToEconomyManager();
            RefreshHUD();
        }

        private void SetNavBtnWidth(Button btn, float width)
        {
            if (btn == null) return;
            var le = btn.GetComponent<LayoutElement>();
            if (le != null)
            {
                le.minWidth = width - 10;
                le.preferredWidth = width;
                le.minHeight = 32;
                le.preferredHeight = 36;
            }
        }

        public void BindToEconomyManager()
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            eco.OnCreditsChanged += (c, d, r) => RefreshHUD();
            eco.OnDayOrPhaseChanged += (d, p) => RefreshHUD();
            eco.OnLocationChanged += l => UpdateLocationButtons(l);
            eco.OnFoodConsumed += (f, m) => RefreshHUD();
        }

        public void RefreshHUD()
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            if (creditsText != null)
            {
                creditsText.text = string.Format("Credits: {0} cr", eco.Credits);
                creditsText.color = eco.Credits >= 50 ? UIStyleHelper.ColorSuccess :
                                    eco.Credits >= 20 ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorDanger;
            }

            if (calendarPhaseText != null)
            {
                string phaseStr = eco.CurrentPhase == DayPhase.WorkHours ? "Jam Kerja" :
                                 eco.CurrentPhase == DayPhase.Evening ? "Sore / Bebas" : "Malam / Istirahat";
                calendarPhaseText.text = string.Format("Hari: {0} / 7 (Fase: {1})", eco.CurrentDay, phaseStr);
            }

            if (foodStatusText != null)
            {
                switch (eco.TodayFoodEaten)
                {
                    case FoodId.Simple:
                        foodStatusText.text = "🍽️ Makan: Ransum (2 cr)";
                        foodStatusText.color = UIStyleHelper.ColorWarning;
                        break;
                    case FoodId.Standard:
                        foodStatusText.text = "🍽️ Makan: Hidroponik (4 cr)";
                        foodStatusText.color = UIStyleHelper.ColorSuccess;
                        break;
                    case FoodId.Premium:
                        foodStatusText.text = "🍽️ Makan: Premium (7 cr)";
                        foodStatusText.color = new Color(0.85f, 0.45f, 0.95f);
                        break;
                    case FoodId.Snack:
                        foodStatusText.text = "🍽️ Makan: Snack Saja";
                        foodStatusText.color = UIStyleHelper.ColorWarning;
                        break;
                    default:
                        foodStatusText.text = "⚠️ Makan: Belum Makan!";
                        foodStatusText.color = UIStyleHelper.ColorDanger;
                        break;
                }
            }

            if (rentTargetText != null)
            {
                int remaining = Mathf.Max(0, 50 - eco.Credits);
                if (remaining == 0)
                {
                    rentTargetText.text = "🏠 Sewa: 50 cr (Aman!)";
                    rentTargetText.color = UIStyleHelper.ColorSuccess;
                }
                else
                {
                    rentTargetText.text = string.Format("🏠 Sewa: 50 cr (Kurang {0} cr)", remaining);
                    rentTargetText.color = new Color(0.95f, 0.60f, 0.55f);
                }
            }

            UpdateLocationButtons(eco.CurrentLocation);
        }

        public void UpdateLocationButtons(LocationType loc)
        {
            Color activeCol = UIStyleHelper.ColorPrimary;
            Color inactiveOffice = new Color(0.18f, 0.22f, 0.30f);
            Color inactiveDowntown = new Color(0.14f, 0.20f, 0.32f);
            Color inactiveHome = new Color(0.24f, 0.20f, 0.16f);

            SetButtonColor(navOfficeBtn, loc == LocationType.Office ? activeCol : inactiveOffice);
            SetButtonColor(navDowntownBtn, loc == LocationType.Downtown ? activeCol : inactiveDowntown);
            SetButtonColor(navHomeBtn, loc == LocationType.Home ? activeCol : inactiveHome);
        }

        private void SetButtonColor(Button btn, Color c)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = c;
        }
    }
}
