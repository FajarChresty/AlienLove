using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class NeraNewsView : MonoBehaviour
    {
        private Text sourceBadgeText;
        private Text headlineText;
        private Text bodyText;
        private Text atmosphereText;
        private Text statusMetaText;
        private Image threatBarFill;
        private Button markReadBtn;
        private Button prevDayBtn;
        private Button nextDayBtn;

        private int viewingDay = 1;
        private bool isInitialized = false;

        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;

            var vlg = gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Top Row: Source Badge + Day Navigation Buttons
            var topRow = new GameObject("NewsTopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            topRow.transform.SetParent(transform, false);
            var trHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            trHlg.spacing = 8;
            trHlg.childControlWidth = true;
            trHlg.childControlHeight = true;
            trHlg.childForceExpandWidth = false;
            trHlg.childForceExpandHeight = false;
            trHlg.childAlignment = TextAnchor.MiddleLeft;
            var trLe = topRow.AddComponent<LayoutElement>();
            trLe.minHeight = 32;
            trLe.preferredHeight = 32;
            trLe.flexibleHeight = 0;

            sourceBadgeText = UIStyleHelper.CreateText(topRow.transform, "SourceBadge", "NERA HOLO-NEWS // HARI 1", 13, UIStyleHelper.ColorPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            var sbLe = sourceBadgeText.gameObject.AddComponent<LayoutElement>();
            sbLe.minWidth = 0;
            sbLe.preferredWidth = 0;
            sbLe.flexibleWidth = 1;
            sbLe.minHeight = 28;
            sbLe.preferredHeight = 30;

            prevDayBtn = UIStyleHelper.CreateButton(topRow.transform, "PrevNewsBtn", "<", new Color(0.20f, 0.24f, 0.32f), () =>
            {
                if (viewingDay > 1)
                {
                    viewingDay--;
                    RefreshView();
                }
            });
            var pLe = prevDayBtn.GetComponent<LayoutElement>();
            pLe.minWidth = 34;
            pLe.preferredWidth = 34;
            pLe.flexibleWidth = 0;
            pLe.minHeight = 28;
            pLe.preferredHeight = 28;
            pLe.flexibleHeight = 0;

            nextDayBtn = UIStyleHelper.CreateButton(topRow.transform, "NextNewsBtn", ">", new Color(0.20f, 0.24f, 0.32f), () =>
            {
                var eco = GameEconomyManager.Instance;
                int maxDay = eco != null ? eco.CurrentDay : 1;
                if (viewingDay < maxDay)
                {
                    viewingDay++;
                    RefreshView();
                }
            });
            var nLe = nextDayBtn.GetComponent<LayoutElement>();
            nLe.minWidth = 34;
            nLe.preferredWidth = 34;
            nLe.flexibleWidth = 0;
            nLe.minHeight = 28;
            nLe.preferredHeight = 28;
            nLe.flexibleHeight = 0;

            // Article Container
            var articleBox = UIStyleHelper.CreatePanel(transform, "ArticleBox", new Color(0.08f, 0.10f, 0.16f, 0.94f), new RectOffset(14, 14, 12, 12));
            var abOutline = articleBox.AddComponent<Outline>();
            abOutline.effectColor = new Color(0.20f, 0.28f, 0.40f, 0.7f);
            abOutline.effectDistance = new Vector2(1f, -1f);
            articleBox.GetComponent<VerticalLayoutGroup>().spacing = 8;
            var abLe = articleBox.AddComponent<LayoutElement>();
            abLe.minHeight = 0;
            abLe.preferredHeight = 0;
            abLe.flexibleHeight = 1;

            headlineText = UIStyleHelper.CreateText(articleBox.transform, "Headline", "Memuat berita...", 16, new Color(0.98f, 0.92f, 0.78f), FontStyle.Bold, TextAnchor.UpperLeft);
            var hlLe = headlineText.gameObject.AddComponent<LayoutElement>();
            hlLe.minHeight = 46;
            hlLe.preferredHeight = 46;
            hlLe.flexibleHeight = 0;

            var div = new GameObject("ArticleDivider", typeof(RectTransform), typeof(Image));
            div.transform.SetParent(articleBox.transform, false);
            var divImg = div.GetComponent<Image>();
            divImg.sprite = UIStyleHelper.WhiteSprite;
            divImg.color = new Color(0.24f, 0.32f, 0.44f, 0.45f);
            var divLe = div.AddComponent<LayoutElement>();
            divLe.minHeight = 1;
            divLe.preferredHeight = 1;
            divLe.flexibleHeight = 0;

            bodyText = UIStyleHelper.CreateText(articleBox.transform, "Body", "", 15, new Color(0.88f, 0.87f, 0.84f), FontStyle.Normal, TextAnchor.UpperLeft);
            bodyText.lineSpacing = 1.25f;
            var bLe = bodyText.gameObject.AddComponent<LayoutElement>();
            bLe.minHeight = 0;
            bLe.preferredHeight = 0;
            bLe.flexibleHeight = 1;

            // Atmosphere Note Box
            var quoteBox = UIStyleHelper.CreatePanel(transform, "QuoteBox", new Color(0.11f, 0.15f, 0.22f, 0.90f), new RectOffset(12, 12, 8, 8));
            var qbLe = quoteBox.AddComponent<LayoutElement>();
            qbLe.minHeight = 54;
            qbLe.preferredHeight = 60;
            qbLe.flexibleHeight = 0;

            atmosphereText = UIStyleHelper.CreateText(quoteBox.transform, "Atmosphere", "", 14, new Color(0.72f, 0.86f, 0.96f), FontStyle.Italic, TextAnchor.MiddleLeft);
            var atLe = atmosphereText.gameObject.AddComponent<LayoutElement>();
            atLe.minHeight = 0;
            atLe.preferredHeight = 0;
            atLe.flexibleHeight = 1;

            // Crisis Telemetry Box
            var metaBox = UIStyleHelper.CreatePanel(transform, "CrisisMetaBox", new Color(0.12f, 0.11f, 0.14f, 0.95f), new RectOffset(12, 12, 8, 8));
            metaBox.GetComponent<VerticalLayoutGroup>().spacing = 6;
            var mbLe = metaBox.AddComponent<LayoutElement>();
            mbLe.minHeight = 52;
            mbLe.preferredHeight = 56;
            mbLe.flexibleHeight = 0;

            statusMetaText = UIStyleHelper.CreateText(metaBox.transform, "StatusMeta", "", 13, UIStyleHelper.ColorWarning, FontStyle.Bold, TextAnchor.MiddleLeft);
            var smLe = statusMetaText.gameObject.AddComponent<LayoutElement>();
            smLe.minHeight = 20;
            smLe.flexibleHeight = 0;

            var threatBarBg = new GameObject("ThreatBarBg", typeof(RectTransform), typeof(Image));
            threatBarBg.transform.SetParent(metaBox.transform, false);
            var tbImg = threatBarBg.GetComponent<Image>();
            tbImg.sprite = UIStyleHelper.WhiteSprite;
            tbImg.color = new Color(0.20f, 0.18f, 0.22f, 1f);
            var tbLe = threatBarBg.AddComponent<LayoutElement>();
            tbLe.minHeight = 6;
            tbLe.preferredHeight = 6;
            tbLe.flexibleHeight = 0;

            var threatFillObj = new GameObject("ThreatBarFill", typeof(RectTransform), typeof(Image));
            threatFillObj.transform.SetParent(threatBarBg.transform, false);
            threatBarFill = threatFillObj.GetComponent<Image>();
            threatBarFill.sprite = UIStyleHelper.WhiteSprite;
            threatBarFill.color = UIStyleHelper.ColorWarning;
            var tfRt = threatFillObj.GetComponent<RectTransform>();
            tfRt.anchorMin = Vector2.zero;
            tfRt.anchorMax = new Vector2(0.2f, 1f);
            tfRt.offsetMin = Vector2.zero;
            tfRt.offsetMax = Vector2.zero;

            markReadBtn = UIStyleHelper.CreateButton(transform, "MarkReadBtn", "Tandai Berita Hari Ini Sudah Dibaca", new Color(0.14f, 0.64f, 0.94f), () =>
            {
                NeraNewsManager.Instance.MarkDayAsRead(viewingDay);
                RefreshView();
            });
            var markLbl = markReadBtn.GetComponentInChildren<Text>();
            if (markLbl != null) markLbl.fontSize = 14;
            var mLe = markReadBtn.GetComponent<LayoutElement>();
            mLe.minHeight = 38;
            mLe.preferredHeight = 40;
            mLe.flexibleHeight = 0;

            var ecoMgr = GameEconomyManager.Instance;
            if (ecoMgr != null)
            {
                viewingDay = ecoMgr.CurrentDay;
                ecoMgr.OnDayOrPhaseChanged += HandleDayOrPhaseChanged;
            }

            RefreshView();
        }

        private void OnDestroy()
        {
            if (GameEconomyManager.HasInstance)
            {
                GameEconomyManager.Instance.OnDayOrPhaseChanged -= HandleDayOrPhaseChanged;
            }
        }

        private void HandleDayOrPhaseChanged(int d, DayPhase p)
        {
            viewingDay = d;
            RefreshView();
        }

        public void SyncToCurrentDay()
        {
            var eco = GameEconomyManager.Instance;
            viewingDay = eco != null ? eco.CurrentDay : 1;
            RefreshView();
        }

        public void RefreshView()
        {
            if (!isInitialized || sourceBadgeText == null) return;
            var eco = GameEconomyManager.Instance;
            int currentDay = eco != null ? eco.CurrentDay : 1;
            int currentWeek = eco != null ? eco.CurrentWeek : 1;
            viewingDay = Mathf.Clamp(viewingDay, 1, Mathf.Max(1, currentDay));

            DailyNewsEntry entry = NeraNewsCatalog.GetNewsForDay(viewingDay, currentWeek);
            if (entry == null) return;

            bool unread = NeraNewsManager.Instance.HasUnreadNewsToday() && viewingDay == currentDay;
            string badgePrefix = entry.sourceType == NewsSourceType.HoloNews ? "[HOLO-NEWS] " : "[RADIO] ";
            sourceBadgeText.text = badgePrefix + entry.sourceLabel + (unread ? "  [BARU]" : "");
            sourceBadgeText.color = unread ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorPrimary;

            headlineText.text = string.Format("[Hari {0}] {1}", viewingDay, entry.headline);
            bodyText.text = entry.bodyText;
            atmosphereText.text = entry.atmosphereNote;
            statusMetaText.text = string.Format("Ancaman Bajak Laut: {0}%  |  Evakuasi Veyrika: {1}",
                entry.threatLevelPercent, entry.evacuationStatus);

            if (threatBarFill != null)
            {
                float pct = Mathf.Clamp01(entry.threatLevelPercent / 100f);
                threatBarFill.rectTransform.anchorMax = new Vector2(pct, 1f);
                threatBarFill.color = entry.threatLevelPercent >= 60 ? UIStyleHelper.ColorDanger : UIStyleHelper.ColorWarning;
            }

            if (prevDayBtn != null) prevDayBtn.interactable = viewingDay > 1;
            if (nextDayBtn != null) nextDayBtn.interactable = viewingDay < currentDay;
            if (markReadBtn != null)
            {
                bool isTodayUnread = viewingDay == currentDay && NeraNewsManager.Instance.HasUnreadNewsToday();
                markReadBtn.gameObject.SetActive(isTodayUnread);
            }
        }
    }
}
