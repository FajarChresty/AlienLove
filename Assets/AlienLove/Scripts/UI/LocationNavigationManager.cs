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
        private Text homeNoticeText;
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

            homePanelObj = UIStyleHelper.CreatePanel(parent, "HomeLocationPanel", new Color(0.92f, 0.88f, 0.78f, 1f), new RectOffset(32, 32, 24, 24));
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
            }

            SwitchLocation(LocationType.Office);
        }

        private void BuildHomeUI(Transform parent)
        {
            var vlg = parent.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 16;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;

            var headerCard = UIStyleHelper.CreatePanel(parent, "HomeHeaderCard", new Color(0.24f, 0.20f, 0.16f, 0.96f), new RectOffset(20, 20, 16, 16));
            var hcle = headerCard.AddComponent<LayoutElement>();
            hcle.minHeight = 74;
            hcle.preferredHeight = 80;

            UIStyleHelper.CreateText(headerCard.transform, "Title", "APARTEMEN PRIBADI - UNIT 402", 20, new Color(0.96f, 0.90f, 0.78f), FontStyle.Bold);
            UIStyleHelper.CreateText(headerCard.transform, "Sub", "Personal Layer (GDD Bab 10) - Tempat beristirahat, merenungkan hasil kerja, dan memeriksa tagihan sewa.", 12, new Color(0.80f, 0.75f, 0.65f));

            var middleRow = new GameObject("HomeMiddleRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            middleRow.transform.SetParent(parent, false);
            var mrHlg = middleRow.GetComponent<HorizontalLayoutGroup>();
            mrHlg.spacing = 16;
            mrHlg.childControlWidth = true;
            mrHlg.childControlHeight = true;
            mrHlg.childForceExpandWidth = true;
            mrHlg.childForceExpandHeight = true;

            var mrLe = middleRow.AddComponent<LayoutElement>();
            mrLe.minHeight = 320;
            mrLe.flexibleHeight = 1;

            var noticeCard = UIStyleHelper.CreatePanel(middleRow.transform, "NoticeCard", new Color(0.22f, 0.18f, 0.14f, 0.96f), new RectOffset(20, 20, 18, 18));
            var ncle = noticeCard.AddComponent<LayoutElement>();
            ncle.flexibleWidth = 1;

            UIStyleHelper.CreateText(noticeCard.transform, "NTitle", "📌 PEMBERITAHUAN SEWA APARTEMEN (GDD Bab 8.1)", 14, UIStyleHelper.ColorWarning, FontStyle.Bold);
            homeNoticeText = UIStyleHelper.CreateText(noticeCard.transform, "NText", "Memuat pemberitahuan sewa...", 12, new Color(0.92f, 0.88f, 0.80f));
            homeNoticeText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;

            var restCard = UIStyleHelper.CreatePanel(middleRow.transform, "RestCard", new Color(0.20f, 0.18f, 0.16f, 0.96f), new RectOffset(20, 20, 18, 18));
            var rcle = restCard.AddComponent<LayoutElement>();
            rcle.flexibleWidth = 1;

            UIStyleHelper.CreateText(restCard.transform, "RTitle", "🛏️ AREA ISTIRAHAT & SIKLUS HARIAN", 14, UIStyleHelper.ColorPrimary, FontStyle.Bold);

            homeStatusText = UIStyleHelper.CreateText(restCard.transform, "RDesc",
                "Tidur di ranjang ini akan mengakhiri hari dan memajukan kalender ke hari berikutnya.\n\n" +
                "Pastikan Anda sudah menyantap makanan hari ini di Pusat Kota agar stamina tidak drop.\n\n" +
                "Di akhir Hari ke-7, tidur akan langsung memicu Evaluasi Mingguan sewa apartemen (50 cr).",
                12, new Color(0.85f, 0.82f, 0.75f));
            homeStatusText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;

            Button sleepBtn = UIStyleHelper.CreateButton(restCard.transform, "SleepBtn", "🛏️ Tidur & Lanjut ke Hari Berikutnya", UIStyleHelper.ColorSuccess, () =>
            {
                OnSleepClicked();
            });
            var sble = sleepBtn.gameObject.AddComponent<LayoutElement>();
            sble.minHeight = 44;
            sble.preferredHeight = 48;

            var bottomNav = new GameObject("HomeBottomNav", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bottomNav.transform.SetParent(parent, false);
            var bnHlg = bottomNav.GetComponent<HorizontalLayoutGroup>();
            bnHlg.spacing = 16;
            bnHlg.childControlWidth = true;
            bnHlg.childControlHeight = true;
            bnHlg.childForceExpandWidth = false;

            var bnLe = bottomNav.AddComponent<LayoutElement>();
            bnLe.minHeight = 44;
            bnLe.preferredHeight = 48;

            Button goOfficeBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoOfficeBtn", "🏢 Pergi ke Kantor Agensi", UIStyleHelper.ColorPrimary, () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Office);
            });
            goOfficeBtn.gameObject.AddComponent<LayoutElement>().minWidth = 240;

            Button goDowntownBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoDowntownBtn", "🏙️ Pergi ke Pusat Kota / Kafe", new Color(0.18f, 0.28f, 0.44f), () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Downtown);
            });
            goDowntownBtn.gameObject.AddComponent<LayoutElement>().minWidth = 240;

            RefreshHomeStatus();
        }

        private void BuildDowntownUI(Transform parent)
        {
            var vlg = parent.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childForceExpandWidth = true;

            var shopContainer = new GameObject("FoodShopContainer", typeof(RectTransform));
            shopContainer.transform.SetParent(parent, false);
            var scle = shopContainer.AddComponent<LayoutElement>();
            scle.flexibleHeight = 1;
            scle.flexibleWidth = 1;

            foodShopView = shopContainer.AddComponent<FoodShopView>();
            foodShopView.Initialize();

            var bottomNav = new GameObject("DowntownBottomNav", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bottomNav.transform.SetParent(parent, false);
            var bnHlg = bottomNav.GetComponent<HorizontalLayoutGroup>();
            bnHlg.spacing = 16;
            bnHlg.childControlWidth = true;
            bnHlg.childControlHeight = true;
            bnHlg.childForceExpandWidth = false;

            var bnLe = bottomNav.AddComponent<LayoutElement>();
            bnLe.minHeight = 44;
            bnLe.preferredHeight = 48;

            Button goOfficeBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoOfficeBtn", "🏢 Kembali ke Kantor Agensi", UIStyleHelper.ColorPrimary, () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Office);
            });
            goOfficeBtn.gameObject.AddComponent<LayoutElement>().minWidth = 240;

            Button goHomeBtn = UIStyleHelper.CreateButton(bottomNav.transform, "GoHomeBtn", "🏠 Kembali ke Rumah / Apartemen", new Color(0.35f, 0.28f, 0.20f), () =>
            {
                GameEconomyManager.Instance.SetLocation(LocationType.Home);
            });
            goHomeBtn.gameObject.AddComponent<LayoutElement>().minWidth = 240;
        }

        public void SwitchLocation(LocationType loc)
        {
            if (officePanelObj != null) officePanelObj.SetActive(loc == LocationType.Office);
            if (homePanelObj != null) homePanelObj.SetActive(loc == LocationType.Home);
            if (downtownPanelObj != null)
            {
                downtownPanelObj.SetActive(loc == LocationType.Downtown);
                if (loc == LocationType.Downtown && foodShopView != null)
                {
                    foodShopView.RefreshStatus();
                }
            }

            if (loc == LocationType.Home)
            {
                RefreshHomeStatus();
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

            if (homeNoticeText != null)
            {
                int remainingDays = Mathf.Max(0, 7 - eco.CurrentDay);
                int needed = Mathf.Max(0, 50 - eco.Credits);
                string rentStatus = needed == 0 ?
                    "<color=#44EE77>Kas Anda mencukupi (Saldo saat ini: " + eco.Credits + " cr).</color>" :
                    "<color=#FF6666>Kas Anda KURANG " + needed + " cr! (Saldo: " + eco.Credits + " cr / Target: 50 cr).</color>";

                homeNoticeText.text = string.Format(
                    "Kepada Penghuni Unit 402,\n\n" +
                    "Tagihan sewa apartemen mingguan sebesar <color=#FFAA22><b>50 Credits</b></color> wajib dilunasi pada Hari ke-7.\n\n" +
                    "• Hari Ini: <b>Hari {0} / 7</b> (Sisa waktu: {1} hari)\n" +
                    "• Status Dana Sewa: {2}\n\n" +
                    "Peringatan: Apabila sewa gagal dibayar, otoritas distrik akan segera melakukan pengusiran (Eviction)!",
                    eco.CurrentDay, remainingDays, rentStatus);
            }
        }
    }
}
