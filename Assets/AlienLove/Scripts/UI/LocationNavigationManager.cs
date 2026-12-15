using System;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class LocationNavigationManager : MonoBehaviour
    {
        [Header("Panel Lokasi")]
        private GameObject homePanelObj;
        private GameObject officePanelObj;
        private GameObject downtownPanelObj;

        private FoodShopView foodShopView;
        private SocialDistrictView socialDistrictView;
        private NeraNewsView neraNewsView;
        private Button downtownFoodTabBtn;
        private Button downtownSocialTabBtn;
        private Text homeHeaderDayBadgeText;
        private Text homeRentBadgeText;
        private Image homeRentProgressFill;
        private Text homeNoticeText;
        private Text homeTodayMealBadgeText;
        private Text homeTodayNewsBadgeText;
        private Text homeStatusText;

        public event Action<LocationType> OnLocationSwitched;

        public void Initialize(Transform parent, GameObject officeContentPrefabOrObj)
        {
            officePanelObj = officeContentPrefabOrObj;
            if (officePanelObj == null)
            {
                officePanelObj = UIStyleHelper.CreatePanel(parent, "OfficeLocationPanel", new Color(0.10f, 0.13f, 0.18f, 1f));
                UIStyleHelper.SetRectFull(officePanelObj.GetComponent<RectTransform>());
            }

            homePanelObj = UIStyleHelper.CreatePanel(parent, "HomeLocationPanel", new Color(0.08f, 0.08f, 0.11f, 1f), new RectOffset(28, 28, 18, 18));
            UIStyleHelper.SetRectFull(homePanelObj.GetComponent<RectTransform>());
            BuildHomeUI(homePanelObj.transform);

            downtownPanelObj = UIStyleHelper.CreatePanel(parent, "DowntownLocationPanel", new Color(0.06f, 0.09f, 0.17f, 1f), new RectOffset(24, 24, 20, 20));
            UIStyleHelper.SetRectFull(downtownPanelObj.GetComponent<RectTransform>());
            BuildDowntownUI(downtownPanelObj.transform);

            var eco = GameEconomyManager.Instance;
            if (eco != null)
            {
                eco.OnLocationChanged += SwitchLocation;
                eco.OnDayOrPhaseChanged += (d, p) => RefreshHomeStatus();
                eco.OnCreditsChanged += (c, delta, r) => RefreshHomeStatus();
                eco.OnFoodConsumed += (f, m) => RefreshHomeStatus();
            }

            SwitchLocation(LocationType.Office);
        }

        private void AddOutline(GameObject obj, Color color)
        {
            var outline = obj.GetComponent<Outline>();
            if (outline == null) outline = obj.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(1.2f, -1.2f);
        }

        private void CreateAccentBar(Transform parent, Color color)
        {
            var bar = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(parent, false);
            var img = bar.GetComponent<Image>();
            img.sprite = UIStyleHelper.WhiteSprite;
            img.color = color;
            var le = bar.AddComponent<LayoutElement>();
            le.minHeight = 4;
            le.preferredHeight = 4;
            le.flexibleHeight = 0;
        }

        private void CreateDivider(Transform parent, Color? customColor = null)
        {
            var div = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            div.transform.SetParent(parent, false);
            var img = div.GetComponent<Image>();
            img.sprite = UIStyleHelper.WhiteSprite;
            img.color = customColor ?? new Color(0.28f, 0.30f, 0.36f, 0.55f);
            var le = div.AddComponent<LayoutElement>();
            le.minHeight = 1;
            le.preferredHeight = 1;
            le.flexibleHeight = 0;
        }

        private void BuildHomeUI(Transform parent)
        {
            var vlg = parent.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;

            // Header Card
            var headerCard = new GameObject("HomeHeaderCard", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            headerCard.transform.SetParent(parent, false);
            var hcImg = headerCard.GetComponent<Image>();
            hcImg.sprite = UIStyleHelper.WhiteSprite;
            hcImg.color = new Color(0.14f, 0.12f, 0.11f, 0.98f);
            AddOutline(headerCard, new Color(0.45f, 0.35f, 0.22f, 0.85f));
            var hcHlg = headerCard.GetComponent<HorizontalLayoutGroup>();
            hcHlg.padding = new RectOffset(20, 20, 14, 14);
            hcHlg.spacing = 16;
            hcHlg.childControlWidth = true;
            hcHlg.childControlHeight = true;
            hcHlg.childForceExpandWidth = false;
            hcHlg.childForceExpandHeight = false;
            hcHlg.childAlignment = TextAnchor.MiddleLeft;
            var hcle = headerCard.AddComponent<LayoutElement>();
            hcle.minHeight = 74;
            hcle.preferredHeight = 78;
            hcle.flexibleHeight = 0;

            var headerTextCol = new GameObject("HeaderTextCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            headerTextCol.transform.SetParent(headerCard.transform, false);
            var htcVlg = headerTextCol.GetComponent<VerticalLayoutGroup>();
            htcVlg.spacing = 4;
            htcVlg.childControlWidth = true;
            htcVlg.childControlHeight = true;
            htcVlg.childForceExpandWidth = true;
            htcVlg.childForceExpandHeight = false;
            headerTextCol.AddComponent<LayoutElement>().flexibleWidth = 1;

            UIStyleHelper.CreateText(headerTextCol.transform, "Title", "APARTEMEN PRIBADI - UNIT 402", 22, new Color(0.98f, 0.91f, 0.76f), FontStyle.Bold);
            UIStyleHelper.CreateText(headerTextCol.transform, "Sub", "Kehidupan Pribadi: Tempat beristirahat, memantau kabar Planet Nera, dan memeriksa tagihan sewa.", 14, new Color(0.76f, 0.72f, 0.66f));

            var dayPill = UIStyleHelper.CreatePanel(headerCard.transform, "HeaderDayPill", new Color(0.22f, 0.18f, 0.13f, 1f), new RectOffset(14, 14, 8, 8));
            AddOutline(dayPill, new Color(0.65f, 0.48f, 0.22f, 0.8f));
            var dpLe = dayPill.AddComponent<LayoutElement>();
            dpLe.minWidth = 185;
            dpLe.preferredWidth = 200;
            dpLe.minHeight = 40;
            dpLe.preferredHeight = 42;
            dpLe.flexibleWidth = 0;
            homeHeaderDayBadgeText = UIStyleHelper.CreateText(dayPill.transform, "DayTxt", "HARI 1 / 7  |  MINGGU 1", 14, UIStyleHelper.ColorWarning, FontStyle.Bold, TextAnchor.MiddleCenter);

            // Middle 3-Column Row
            var middleRow = new GameObject("HomeMiddleRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            middleRow.transform.SetParent(parent, false);
            var mrHlg = middleRow.GetComponent<HorizontalLayoutGroup>();
            mrHlg.spacing = 14;
            mrHlg.childControlWidth = true;
            mrHlg.childControlHeight = true;
            mrHlg.childForceExpandWidth = true;
            mrHlg.childForceExpandHeight = true;

            var mrLe = middleRow.AddComponent<LayoutElement>();
            mrLe.minHeight = 360;
            mrLe.flexibleHeight = 1;

            // Left Card: Pemberitahuan Sewa Apartemen
            var noticeCard = UIStyleHelper.CreatePanel(middleRow.transform, "NoticeCard", new Color(0.14f, 0.12f, 0.11f, 0.98f), new RectOffset(18, 18, 14, 16));
            AddOutline(noticeCard, new Color(0.45f, 0.34f, 0.20f, 0.85f));
            noticeCard.GetComponent<VerticalLayoutGroup>().spacing = 10;
            var ncle = noticeCard.AddComponent<LayoutElement>();
            ncle.minWidth = 0;
            ncle.preferredWidth = 0;
            ncle.flexibleWidth = 0.95f;

            CreateAccentBar(noticeCard.transform, UIStyleHelper.ColorWarning);
            UIStyleHelper.CreateText(noticeCard.transform, "NTitle", "PEMBERITAHUAN SEWA APARTEMEN", 17, UIStyleHelper.ColorWarning, FontStyle.Bold);
            CreateDivider(noticeCard.transform, new Color(0.45f, 0.34f, 0.20f, 0.55f));

            var rentSummaryBox = UIStyleHelper.CreatePanel(noticeCard.transform, "RentSummaryBox", new Color(0.10f, 0.09f, 0.08f, 0.95f), new RectOffset(12, 12, 10, 10));
            AddOutline(rentSummaryBox, new Color(0.35f, 0.28f, 0.18f, 0.7f));
            var rsbVlg = rentSummaryBox.GetComponent<VerticalLayoutGroup>();
            rsbVlg.spacing = 8;
            var rsbLe = rentSummaryBox.AddComponent<LayoutElement>();
            rsbLe.minHeight = 64;
            rsbLe.preferredHeight = 68;
            rsbLe.flexibleHeight = 0;

            homeRentBadgeText = UIStyleHelper.CreateText(rentSummaryBox.transform, "RentStatusTxt", "Target Sewa: 40 / 50 cr", 15, UIStyleHelper.ColorWarning, FontStyle.Bold, TextAnchor.MiddleLeft);

            var barBg = new GameObject("RentProgressBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(rentSummaryBox.transform, false);
            var barBgImg = barBg.GetComponent<Image>();
            barBgImg.sprite = UIStyleHelper.WhiteSprite;
            barBgImg.color = new Color(0.20f, 0.18f, 0.16f, 1f);
            var barBgLe = barBg.AddComponent<LayoutElement>();
            barBgLe.minHeight = 8;
            barBgLe.preferredHeight = 8;
            barBgLe.flexibleHeight = 0;

            var barFill = new GameObject("RentProgressFill", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barBg.transform, false);
            homeRentProgressFill = barFill.GetComponent<Image>();
            homeRentProgressFill.sprite = UIStyleHelper.WhiteSprite;
            homeRentProgressFill.color = UIStyleHelper.ColorWarning;
            var fillRt = barFill.GetComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0.8f, 1f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;

            var noticeBodyBox = UIStyleHelper.CreatePanel(noticeCard.transform, "NoticeBodyBox", new Color(0.11f, 0.10f, 0.09f, 0.9f), new RectOffset(14, 14, 12, 12));
            noticeBodyBox.AddComponent<LayoutElement>().flexibleHeight = 1;
            homeNoticeText = UIStyleHelper.CreateText(noticeBodyBox.transform, "NText", "Memuat pemberitahuan sewa...", 15, new Color(0.90f, 0.86f, 0.78f), FontStyle.Normal, TextAnchor.UpperLeft);
            homeNoticeText.lineSpacing = 1.25f;
            homeNoticeText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;

            // Center Card: Berita Krisis Planet Nera
            var newsCard = UIStyleHelper.CreatePanel(middleRow.transform, "NeraNewsCard", new Color(0.10f, 0.13f, 0.20f, 0.98f), new RectOffset(18, 18, 14, 16));
            AddOutline(newsCard, UIStyleHelper.ColorBorder);
            newsCard.GetComponent<VerticalLayoutGroup>().spacing = 10;
            var newsLe = newsCard.AddComponent<LayoutElement>();
            newsLe.minWidth = 0;
            newsLe.preferredWidth = 0;
            newsLe.flexibleWidth = 1.35f;

            CreateAccentBar(newsCard.transform, UIStyleHelper.ColorPrimary);
            UIStyleHelper.CreateText(newsCard.transform, "NewsCardTitle", "BERITA KRISIS PLANET NERA", 17, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            CreateDivider(newsCard.transform);

            var newsBodyObj = new GameObject("NeraNewsBody", typeof(RectTransform));
            newsBodyObj.transform.SetParent(newsCard.transform, false);
            newsBodyObj.AddComponent<LayoutElement>().flexibleHeight = 1;
            neraNewsView = newsBodyObj.AddComponent<NeraNewsView>();
            neraNewsView.Initialize();

            // Right Card: Area Istirahat & Siklus Harian
            var restCard = UIStyleHelper.CreatePanel(middleRow.transform, "RestCard", new Color(0.12f, 0.13f, 0.15f, 0.98f), new RectOffset(18, 18, 14, 16));
            AddOutline(restCard, new Color(0.24f, 0.36f, 0.32f, 0.85f));
            restCard.GetComponent<VerticalLayoutGroup>().spacing = 10;
            var rcle = restCard.AddComponent<LayoutElement>();
            rcle.minWidth = 0;
            rcle.preferredWidth = 0;
            rcle.flexibleWidth = 0.95f;

            CreateAccentBar(restCard.transform, UIStyleHelper.ColorSuccess);
            UIStyleHelper.CreateText(restCard.transform, "RTitle", "AREA ISTIRAHAT & SIKLUS HARIAN", 17, UIStyleHelper.ColorSuccess, FontStyle.Bold);
            CreateDivider(restCard.transform, new Color(0.24f, 0.36f, 0.32f, 0.55f));

            var checklistBox = UIStyleHelper.CreatePanel(restCard.transform, "DailyChecklistBox", new Color(0.09f, 0.10f, 0.12f, 0.95f), new RectOffset(12, 12, 10, 10));
            AddOutline(checklistBox, new Color(0.22f, 0.28f, 0.34f, 0.75f));
            checklistBox.GetComponent<VerticalLayoutGroup>().spacing = 6;
            var clLe = checklistBox.AddComponent<LayoutElement>();
            clLe.minHeight = 84;
            clLe.preferredHeight = 90;
            clLe.flexibleHeight = 0;

            UIStyleHelper.CreateText(checklistBox.transform, "ChecklistHeader", "STATUS PERSIAPAN HARI INI", 13, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            homeTodayMealBadgeText = UIStyleHelper.CreateText(checklistBox.transform, "MealCheck", "Makan Hari Ini: Belum Makan", 14, UIStyleHelper.ColorDanger, FontStyle.Bold);
            homeTodayNewsBadgeText = UIStyleHelper.CreateText(checklistBox.transform, "NewsCheck", "Berita Nera: Belum Dibaca", 14, UIStyleHelper.ColorWarning, FontStyle.Normal);

            var restDescBox = UIStyleHelper.CreatePanel(restCard.transform, "RestDescBox", new Color(0.10f, 0.11f, 0.13f, 0.9f), new RectOffset(14, 14, 12, 12));
            restDescBox.AddComponent<LayoutElement>().flexibleHeight = 1;
            homeStatusText = UIStyleHelper.CreateText(restDescBox.transform, "RDesc",
                "Tidur di ranjang ini akan mengakhiri hari dan memajukan kalender ke hari berikutnya.\n\n" +
                "Pastikan Anda sudah menyantap makanan hari ini di Pusat Kota agar stamina dan konsentrasi kerja tetap terjaga.\n\n" +
                "Pada akhir Hari ke-7, tidur akan memicu Evaluasi Mingguan serta penagihan sewa apartemen sebesar 50 cr.",
                15, new Color(0.84f, 0.84f, 0.82f), FontStyle.Normal, TextAnchor.UpperLeft);
            homeStatusText.lineSpacing = 1.25f;
            homeStatusText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;

            Button sleepBtn = UIStyleHelper.CreateButton(restCard.transform, "SleepBtn", "Tidur & Lanjut ke Hari Berikutnya", UIStyleHelper.ColorSuccess, () =>
            {
                OnSleepClicked();
            });
            var sleepLbl = sleepBtn.GetComponentInChildren<Text>();
            if (sleepLbl != null) sleepLbl.fontSize = 15;
            var sble = sleepBtn.gameObject.AddComponent<LayoutElement>();
            sble.minHeight = 44;
            sble.preferredHeight = 48;
            sble.flexibleHeight = 0;

            // Bottom Navigation Bar
            var bottomNav = new GameObject("HomeBottomNav", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bottomNav.transform.SetParent(parent, false);
            var bnHlg = bottomNav.GetComponent<HorizontalLayoutGroup>();
            bnHlg.spacing = 14;
            bnHlg.childControlWidth = true;
            bnHlg.childControlHeight = true;
            bnHlg.childForceExpandWidth = false;
            bnHlg.childForceExpandHeight = false;

            var bnLe = bottomNav.AddComponent<LayoutElement>();
            bnLe.minHeight = 42;
            bnLe.preferredHeight = 44;
            bnLe.flexibleHeight = 0;

            Button goOfficeBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoOfficeBtn", "Pergi ke Kantor Agensi", UIStyleHelper.ColorPrimary, () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Office);
            });
            ConfigureNavButton(goOfficeBtn, 230, 42);

            Button goDowntownBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoDowntownBtn", "Pergi ke Pusat Kota / Kafe", new Color(0.18f, 0.28f, 0.44f), () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Downtown);
            });
            ConfigureNavButton(goDowntownBtn, 240, 42);

            RefreshHomeStatus();
        }

        private void BuildDowntownUI(Transform parent)
        {
            var vlg = parent.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;

            var subTabRow = new GameObject("DowntownSubTabRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            subTabRow.transform.SetParent(parent, false);
            var stHlg = subTabRow.GetComponent<HorizontalLayoutGroup>();
            stHlg.spacing = 12;
            stHlg.childControlWidth = true;
            stHlg.childControlHeight = true;
            stHlg.childForceExpandWidth = false;
            stHlg.childForceExpandHeight = false;
            var stLe = subTabRow.AddComponent<LayoutElement>();
            stLe.minHeight = 38;
            stLe.preferredHeight = 40;
            stLe.flexibleHeight = 0;

            downtownFoodTabBtn = UIStyleHelper.CreateButton(subTabRow.transform, "TabFoodBtn", "Kafe & Kios Ransum", UIStyleHelper.ColorPrimary, () =>
            {
                SwitchDowntownTab(true);
            });
            ConfigureNavButton(downtownFoodTabBtn, 220, 38);

            downtownSocialTabBtn = UIStyleHelper.CreateButton(subTabRow.transform, "TabSocialBtn", "Promenade & 5 Kenalan Kota", new Color(0.18f, 0.25f, 0.38f), () =>
            {
                SwitchDowntownTab(false);
            });
            ConfigureNavButton(downtownSocialTabBtn, 260, 38);

            var contentArea = new GameObject("DowntownContentArea", typeof(RectTransform));
            contentArea.transform.SetParent(parent, false);
            var cale = contentArea.AddComponent<LayoutElement>();
            cale.flexibleHeight = 1;
            cale.flexibleWidth = 1;

            var shopContainer = new GameObject("FoodShopContainer", typeof(RectTransform));
            shopContainer.transform.SetParent(contentArea.transform, false);
            UIStyleHelper.SetRectFull(shopContainer.GetComponent<RectTransform>());
            foodShopView = shopContainer.AddComponent<FoodShopView>();
            foodShopView.Initialize();

            var socialContainer = new GameObject("SocialDistrictContainer", typeof(RectTransform));
            socialContainer.transform.SetParent(contentArea.transform, false);
            UIStyleHelper.SetRectFull(socialContainer.GetComponent<RectTransform>());
            socialDistrictView = socialContainer.AddComponent<SocialDistrictView>();
            socialDistrictView.Initialize();

            SwitchDowntownTab(true);

            var bottomNav = new GameObject("DowntownBottomNav", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bottomNav.transform.SetParent(parent, false);
            var bnHlg = bottomNav.GetComponent<HorizontalLayoutGroup>();
            bnHlg.spacing = 16;
            bnHlg.childControlWidth = true;
            bnHlg.childControlHeight = true;
            bnHlg.childForceExpandWidth = false;
            bnHlg.childForceExpandHeight = false;

            var bnLe = bottomNav.AddComponent<LayoutElement>();
            bnLe.minHeight = 40;
            bnLe.preferredHeight = 44;
            bnLe.flexibleHeight = 0;

            Button goOfficeBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoOfficeBtn", "Kembali ke Kantor Agensi", UIStyleHelper.ColorPrimary, () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Office);
            });
            ConfigureNavButton(goOfficeBtn, 240, 42);

            Button goHomeBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoHomeBtn", "Kembali ke Rumah / Apartemen", new Color(0.35f, 0.28f, 0.20f), () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Home);
            });
            ConfigureNavButton(goHomeBtn, 240, 42);
        }

        private void ConfigureNavButton(Button btn, float width, float height)
        {
            if (btn == null) return;
            var le = btn.GetComponent<LayoutElement>();
            if (le == null) le = btn.gameObject.AddComponent<LayoutElement>();
            le.minWidth = width - 20;
            le.preferredWidth = width;
            le.flexibleWidth = 0;
            le.minHeight = height - 4;
            le.preferredHeight = height;
            le.flexibleHeight = 0;
        }

        public void SwitchDowntownTab(bool showFoodShop)
        {
            if (foodShopView != null) foodShopView.gameObject.SetActive(showFoodShop);
            if (socialDistrictView != null)
            {
                socialDistrictView.gameObject.SetActive(!showFoodShop);
                if (!showFoodShop) socialDistrictView.RefreshView();
            }

            if (downtownFoodTabBtn != null)
            {
                var img = downtownFoodTabBtn.GetComponent<Image>();
                if (img != null) img.color = showFoodShop ? UIStyleHelper.ColorPrimary : new Color(0.18f, 0.24f, 0.36f);
            }
            if (downtownSocialTabBtn != null)
            {
                var img = downtownSocialTabBtn.GetComponent<Image>();
                if (img != null) img.color = !showFoodShop ? UIStyleHelper.ColorPrimary : new Color(0.18f, 0.24f, 0.36f);
            }
        }

        public void SwitchLocation(LocationType loc)
        {
            if (officePanelObj != null) officePanelObj.SetActive(loc == LocationType.Office);
            if (homePanelObj != null) homePanelObj.SetActive(loc == LocationType.Home);
            if (downtownPanelObj != null)
            {
                downtownPanelObj.SetActive(loc == LocationType.Downtown);
                if (loc == LocationType.Downtown)
                {
                    if (foodShopView != null) foodShopView.RefreshStatus();
                    if (socialDistrictView != null) socialDistrictView.RefreshView();
                }
            }

            if (loc == LocationType.Home)
            {
                RefreshHomeStatus();
                if (neraNewsView != null) neraNewsView.SyncToCurrentDay();
            }

            if (Application.isPlaying)
            {
                AudioManager.Instance.StartBgmForLocation(loc);
            }

            OnLocationSwitched?.Invoke(loc);
        }

        private void OnSleepClicked()
        {
            var eco = GameEconomyManager.Instance;
            if (eco != null)
            {
                eco.SleepAndAdvanceDay();
                RefreshHomeStatus();
            }
        }

        public void RefreshHomeStatus()
        {
            var eco = GameEconomyManager.Instance;
            if (eco == null) return;

            if (homeHeaderDayBadgeText != null)
            {
                homeHeaderDayBadgeText.text = string.Format("HARI {0} / 7  |  MINGGU {1}", eco.CurrentDay, eco.CurrentWeek);
            }

            int needed = Mathf.Max(0, 50 - eco.Credits);
            if (homeRentBadgeText != null)
            {
                if (needed == 0)
                {
                    homeRentBadgeText.text = string.Format("Dana Sewa: {0} / 50 cr (AMAN)", eco.Credits);
                    homeRentBadgeText.color = UIStyleHelper.ColorSuccess;
                }
                else
                {
                    homeRentBadgeText.text = string.Format("Dana Sewa: {0} / 50 cr (Kurang {1} cr)", eco.Credits, needed);
                    homeRentBadgeText.color = eco.CurrentDay >= 6 ? UIStyleHelper.ColorDanger : UIStyleHelper.ColorWarning;
                }
            }

            if (homeRentProgressFill != null)
            {
                float ratio = Mathf.Clamp01(eco.Credits / 50f);
                var fillRt = homeRentProgressFill.rectTransform;
                fillRt.anchorMax = new Vector2(ratio, 1f);
                homeRentProgressFill.color = needed == 0 ? UIStyleHelper.ColorSuccess : UIStyleHelper.ColorWarning;
            }

            if (homeNoticeText != null)
            {
                int remainingDays = Mathf.Max(0, 7 - eco.CurrentDay);
                string rentStatus = needed == 0
                    ? "<color=#44EE77>Kas Anda mencukupi (Saldo saat ini: " + eco.Credits + " cr).</color>"
                    : "<color=#FF7766>Kas Anda KURANG " + needed + " cr (Saldo: " + eco.Credits + " cr / Target: 50 cr).</color>";

                homeNoticeText.text = string.Format(
                    "Kepada Penghuni Unit 402,\n\n" +
                    "Tagihan sewa apartemen mingguan sebesar <color=#FFAA22><b>50 Credits</b></color> wajib dilunasi pada Hari ke-7.\n\n" +
                    "• Hari Ini: <b>Hari {0} / 7</b> (Sisa waktu: {1} hari)\n" +
                    "• Status Dana Sewa: {2}\n\n" +
                    "Peringatan: Apabila sewa gagal dibayar, otoritas distrik akan segera melakukan pengusiran (Eviction).",
                    eco.CurrentDay, remainingDays, rentStatus);
            }

            if (homeTodayMealBadgeText != null)
            {
                int quota = eco.GetInterviewQuestionQuota();
                if (eco.TodayFoodEaten == FoodId.None)
                {
                    string starveWarn = eco.ConsecutiveDaysStarved > 0
                        ? string.Format(" (Lapar {0}/3 hari!)", eco.ConsecutiveDaysStarved)
                        : "";
                    homeTodayMealBadgeText.text = string.Format("Makan: Belum Makan{0} | Kuota Tanya: {1}/sesi", starveWarn, quota);
                    homeTodayMealBadgeText.color = UIStyleHelper.ColorDanger;
                }
                else if (eco.TodayFoodEaten == FoodId.Snack)
                {
                    homeTodayMealBadgeText.text = string.Format("Makan: Snack Saja | Kuota Tanya: {0}/sesi", quota);
                    homeTodayMealBadgeText.color = UIStyleHelper.ColorWarning;
                }
                else
                {
                    homeTodayMealBadgeText.text = string.Format("Makan: {0} | Kuota Tanya: {1}/sesi", eco.TodayFoodEaten, quota);
                    homeTodayMealBadgeText.color = UIStyleHelper.ColorSuccess;
                }
            }

            if (homeTodayNewsBadgeText != null)
            {
                bool unread = NeraNewsManager.Instance.HasUnreadNewsToday();
                homeTodayNewsBadgeText.text = unread
                    ? "Berita Nera: Edisi hari ini belum dibaca"
                    : "Berita Nera: Sudah dibaca";
                homeTodayNewsBadgeText.color = unread ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorTextSecondary;
            }
        }
    }
}
