using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class SocialDistrictView : MonoBehaviour
    {
        private readonly Dictionary<string, Button> npcButtons = new Dictionary<string, Button>();
        private readonly Dictionary<string, Text> npcBondBadges = new Dictionary<string, Text>();
        private readonly Dictionary<string, Image> npcBadgeBgs = new Dictionary<string, Image>();
        private readonly Dictionary<string, Image> npcAccentBars = new Dictionary<string, Image>();

        private Image selectedPortrait;
        private Image portraitFrame;
        private Text selectedNameText;
        private Text selectedRoleText;
        private Text selectedRaceBadgeText;
        private GameObject romanceBadgeObj;
        private Text selectedBioText;
        private Text selectedBondText;
        private Text actionSlotBadgeText;
        private Image actionSlotBadgeBg;
        private Image bondProgressFill;
        private Text chatStatusBadgeText;
        private Image chatStatusBadgeBg;
        private Text activityStatusBadgeText;
        private Image activityStatusBadgeBg;
        private Text dialogueSpeakerText;
        private Text dialogueText;

        private Button freeChatBtn;
        private Button simpleActivityBtn;
        private Button specialActivityBtn;
        private Text freeBtnLabel;
        private Text simpleBtnLabel;
        private Text specialBtnLabel;

        private string selectedNpcId = "NPC_LYRA";
        private bool isInitialized = false;

        private static readonly Color ColorRomanceAccent = new Color(0.92f, 0.38f, 0.56f);
        private static readonly Color ColorSpecialPurple = new Color(0.50f, 0.24f, 0.62f);

        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;

            var vlg = gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 10, 10);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header Panel (konsisten dengan FoodShopView, tanpa teks GDD)
            var headerPanel = UIStyleHelper.CreatePanel(transform, "SocialHeader", UIStyleHelper.ColorCardDark, new RectOffset(18, 18, 12, 12));
            AddOutline(headerPanel, UIStyleHelper.ColorBorder);
            var hle = headerPanel.AddComponent<LayoutElement>();
            hle.minHeight = 76;
            hle.preferredHeight = 80;
            hle.flexibleHeight = 0;

            UIStyleHelper.CreateText(headerPanel.transform, "Title", "PROMENADE KOTA NERA - INTERAKSI SOSIAL & KENALAN", 21, UIStyleHelper.ColorPrimary, FontStyle.Bold);
            UIStyleHelper.CreateText(headerPanel.transform, "Sub", "Temui 5 tokoh penting di luar kantor. Bangun kedekatan lewat obrolan gratis, kegiatan sosial (3 cr), atau kegiatan spesial (6-10 cr).", 14, UIStyleHelper.ColorTextSecondary);

            // Body Split Row
            var bodyRow = new GameObject("SocialBodyRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bodyRow.transform.SetParent(transform, false);
            var brHlg = bodyRow.GetComponent<HorizontalLayoutGroup>();
            brHlg.spacing = 14;
            brHlg.childControlWidth = true;
            brHlg.childControlHeight = true;
            brHlg.childForceExpandWidth = false;
            brHlg.childForceExpandHeight = true;
            var brLe = bodyRow.AddComponent<LayoutElement>();
            brLe.minHeight = 360;
            brLe.flexibleHeight = 1;

            // Left Column: 5 Tokoh Penting (40%)
            var leftList = UIStyleHelper.CreatePanel(bodyRow.transform, "NpcListCol", new Color(0.08f, 0.11f, 0.17f, 0.96f), new RectOffset(14, 14, 14, 14));
            AddOutline(leftList, UIStyleHelper.ColorBorder);
            var llLe = leftList.AddComponent<LayoutElement>();
            llLe.minWidth = 0;
            llLe.preferredWidth = 0;
            llLe.flexibleWidth = 0.4f;

            var llVlg = leftList.GetComponent<VerticalLayoutGroup>();
            llVlg.spacing = 9;

            var listHeaderRow = new GameObject("ListHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            listHeaderRow.transform.SetParent(leftList.transform, false);
            var lhLe = listHeaderRow.AddComponent<LayoutElement>();
            lhLe.minHeight = 24;
            lhLe.preferredHeight = 24;
            lhLe.flexibleHeight = 0;
            var lhHlg = listHeaderRow.GetComponent<HorizontalLayoutGroup>();
            lhHlg.childControlWidth = true;
            lhHlg.childControlHeight = true;
            lhHlg.childForceExpandWidth = false;

            var listTitle = UIStyleHelper.CreateText(listHeaderRow.transform, "ListTitle", "5 TOKOH PENTING KOTA", 13, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            var listTitleLe = listTitle.gameObject.AddComponent<LayoutElement>();
            listTitleLe.minWidth = 0;
            listTitleLe.preferredWidth = 0;
            listTitleLe.flexibleWidth = 1;
            var romanceLegend = UIStyleHelper.CreateText(listHeaderRow.transform, "Legend", "Potensi Romance", 12, ColorRomanceAccent, FontStyle.Bold, TextAnchor.MiddleRight);
            romanceLegend.gameObject.AddComponent<LayoutElement>().minWidth = 105;

            CreateDivider(leftList.transform);

            npcButtons.Clear();
            npcBondBadges.Clear();
            npcBadgeBgs.Clear();
            npcAccentBars.Clear();
            foreach (var npc in PersonalCharacterCatalog.GetAll())
            {
                CreateNpcListItem(leftList.transform, npc);
            }

            // Right Column: Detail Tokoh & Interaksi (60%)
            var rightDetail = UIStyleHelper.CreatePanel(bodyRow.transform, "NpcDetailCol", UIStyleHelper.ColorCardDark, new RectOffset(18, 18, 16, 16));
            AddOutline(rightDetail, UIStyleHelper.ColorBorder);
            var rdLe = rightDetail.AddComponent<LayoutElement>();
            rdLe.minWidth = 0;
            rdLe.preferredWidth = 0;
            rdLe.flexibleWidth = 0.6f;
            var rdVlg = rightDetail.GetComponent<VerticalLayoutGroup>();
            rdVlg.spacing = 12;

            // Profile Header Card
            var profileCard = UIStyleHelper.CreatePanel(rightDetail.transform, "ProfileCard", new Color(0.08f, 0.11f, 0.18f, 0.94f), new RectOffset(14, 14, 14, 14));
            AddOutline(profileCard, new Color(0.20f, 0.28f, 0.40f, 0.7f));
            var pcLe = profileCard.AddComponent<LayoutElement>();
            pcLe.minHeight = 152;
            pcLe.preferredHeight = 152;
            pcLe.flexibleHeight = 0;

            var profileRow = new GameObject("ProfileRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            profileRow.transform.SetParent(profileCard.transform, false);
            var prHlg = profileRow.GetComponent<HorizontalLayoutGroup>();
            prHlg.spacing = 16;
            prHlg.childControlWidth = true;
            prHlg.childControlHeight = true;
            prHlg.childForceExpandWidth = false;
            prHlg.childForceExpandHeight = false;
            var prLe = profileRow.AddComponent<LayoutElement>();
            prLe.minHeight = 124;
            prLe.preferredHeight = 124;
            prLe.flexibleHeight = 0;

            // Framed square portrait (preserveAspect = true agar tidak gepeng/tertarik)
            var portraitBox = new GameObject("PortraitBox", typeof(RectTransform), typeof(Image));
            portraitBox.transform.SetParent(profileRow.transform, false);
            var pbLe = portraitBox.AddComponent<LayoutElement>();
            pbLe.minWidth = 112;
            pbLe.preferredWidth = 112;
            pbLe.minHeight = 112;
            pbLe.preferredHeight = 112;
            pbLe.flexibleWidth = 0;
            pbLe.flexibleHeight = 0;
            portraitFrame = portraitBox.GetComponent<Image>();
            portraitFrame.sprite = UIStyleHelper.WhiteSprite;
            portraitFrame.color = UIStyleHelper.ColorBorder;
            portraitFrame.raycastTarget = false;

            var portraitInnerBg = new GameObject("PortraitInnerBg", typeof(RectTransform), typeof(Image));
            portraitInnerBg.transform.SetParent(portraitBox.transform, false);
            var pbgRt = portraitInnerBg.GetComponent<RectTransform>();
            pbgRt.anchorMin = Vector2.zero;
            pbgRt.anchorMax = Vector2.one;
            pbgRt.offsetMin = new Vector2(2, 2);
            pbgRt.offsetMax = new Vector2(-2, -2);
            var pbgImg = portraitInnerBg.GetComponent<Image>();
            pbgImg.sprite = UIStyleHelper.WhiteSprite;
            pbgImg.color = new Color(0.05f, 0.08f, 0.14f, 1f);
            pbgImg.raycastTarget = false;

            var portraitImgObj = new GameObject("PortraitImg", typeof(RectTransform), typeof(Image));
            portraitImgObj.transform.SetParent(portraitInnerBg.transform, false);
            var pirt = portraitImgObj.GetComponent<RectTransform>();
            pirt.anchorMin = Vector2.zero;
            pirt.anchorMax = Vector2.one;
            pirt.offsetMin = new Vector2(4, 4);
            pirt.offsetMax = new Vector2(-4, -4);
            selectedPortrait = portraitImgObj.GetComponent<Image>();
            selectedPortrait.preserveAspect = true;
            selectedPortrait.raycastTarget = false;

            // Info Column
            var infoCol = new GameObject("InfoCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            infoCol.transform.SetParent(profileRow.transform, false);
            var icLe = infoCol.AddComponent<LayoutElement>();
            icLe.minWidth = 0;
            icLe.preferredWidth = 0;
            icLe.flexibleWidth = 1;
            icLe.flexibleHeight = 1;
            var icVlg = infoCol.GetComponent<VerticalLayoutGroup>();
            icVlg.spacing = 6;
            icVlg.childControlWidth = true;
            icVlg.childControlHeight = true;
            icVlg.childForceExpandWidth = true;
            icVlg.childForceExpandHeight = false;

            // Name + Badges Row
            var nameRow = new GameObject("NameRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            nameRow.transform.SetParent(infoCol.transform, false);
            var nrHlg = nameRow.GetComponent<HorizontalLayoutGroup>();
            nrHlg.spacing = 8;
            nrHlg.childControlWidth = true;
            nrHlg.childControlHeight = true;
            nrHlg.childForceExpandWidth = false;
            nrHlg.childForceExpandHeight = false;
            var nrLe = nameRow.AddComponent<LayoutElement>();
            nrLe.minHeight = 30;
            nrLe.preferredHeight = 32;
            nrLe.flexibleHeight = 0;

            selectedNameText = UIStyleHelper.CreateText(nameRow.transform, "Name", "-", 22, Color.white, FontStyle.Bold);
            var nameLe = selectedNameText.gameObject.AddComponent<LayoutElement>();
            nameLe.minWidth = 0;
            nameLe.preferredWidth = 0;
            nameLe.flexibleWidth = 1;

            romanceBadgeObj = UIStyleHelper.CreateBadge(nameRow.transform, "Potensi Romance", new Color(0.32f, 0.12f, 0.22f), ColorRomanceAccent);

            var raceBadgeObj = UIStyleHelper.CreateBadge(nameRow.transform, "Ras", new Color(0.12f, 0.20f, 0.32f), UIStyleHelper.ColorBorderSelected);
            selectedRaceBadgeText = raceBadgeObj.GetComponentInChildren<Text>();

            selectedRoleText = UIStyleHelper.CreateText(infoCol.transform, "Role", "-", 14, UIStyleHelper.ColorWarning, FontStyle.Bold);
            var roleLe = selectedRoleText.gameObject.AddComponent<LayoutElement>();
            roleLe.minHeight = 20;
            roleLe.preferredHeight = 20;
            roleLe.flexibleHeight = 0;

            selectedBioText = UIStyleHelper.CreateText(infoCol.transform, "Bio", "-", 14, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.UpperLeft);
            selectedBioText.lineSpacing = 1.2f;
            var bioLe = selectedBioText.gameObject.AddComponent<LayoutElement>();
            bioLe.minWidth = 0;
            bioLe.preferredWidth = 0;
            bioLe.flexibleWidth = 1;
            bioLe.minHeight = 58;
            bioLe.preferredHeight = 58;
            bioLe.flexibleHeight = 0;

            // Bond Progress & Daily Status Bar
            var bondCard = UIStyleHelper.CreatePanel(rightDetail.transform, "BondCard", new Color(0.08f, 0.12f, 0.19f, 0.94f), new RectOffset(14, 14, 10, 10));
            AddOutline(bondCard, new Color(0.20f, 0.28f, 0.40f, 0.6f));
            var bcLe = bondCard.AddComponent<LayoutElement>();
            bcLe.minHeight = 62;
            bcLe.preferredHeight = 64;
            bcLe.flexibleHeight = 0;
            var bcVlg = bondCard.GetComponent<VerticalLayoutGroup>();
            bcVlg.spacing = 6;

            var bondTopRow = new GameObject("BondTopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bondTopRow.transform.SetParent(bondCard.transform, false);
            var btHlg = bondTopRow.GetComponent<HorizontalLayoutGroup>();
            btHlg.spacing = 8;
            btHlg.childControlWidth = true;
            btHlg.childControlHeight = true;
            btHlg.childForceExpandWidth = false;
            btHlg.childForceExpandHeight = false;
            var btLe = bondTopRow.AddComponent<LayoutElement>();
            btLe.minHeight = 24;
            btLe.preferredHeight = 26;
            btLe.flexibleHeight = 0;

            selectedBondText = UIStyleHelper.CreateText(bondTopRow.transform, "Bond", "-", 14, UIStyleHelper.ColorSuccess, FontStyle.Bold);
            var bondTextLe = selectedBondText.gameObject.AddComponent<LayoutElement>();
            bondTextLe.minWidth = 0;
            bondTextLe.preferredWidth = 0;
            bondTextLe.flexibleWidth = 1;

            var chatBadge = UIStyleHelper.CreateBadge(bondTopRow.transform, "Obrolan: Tersedia", new Color(0.10f, 0.22f, 0.18f), UIStyleHelper.ColorSuccess);
            chatStatusBadgeText = chatBadge.GetComponentInChildren<Text>();
            chatStatusBadgeBg = chatBadge.GetComponent<Image>();

            var actBadge = UIStyleHelper.CreateBadge(bondTopRow.transform, "Kegiatan: Tersedia", new Color(0.10f, 0.22f, 0.18f), UIStyleHelper.ColorSuccess);
            activityStatusBadgeText = actBadge.GetComponentInChildren<Text>();
            activityStatusBadgeBg = actBadge.GetComponent<Image>();

            var slotBadge = UIStyleHelper.CreateBadge(bondTopRow.transform, "Slot: 2/2", new Color(0.12f, 0.20f, 0.30f), UIStyleHelper.ColorPrimary);
            actionSlotBadgeText = slotBadge.GetComponentInChildren<Text>();
            actionSlotBadgeBg = slotBadge.GetComponent<Image>();

            // Bond Progress Track
            var trackObj = new GameObject("BondProgressTrack", typeof(RectTransform), typeof(Image));
            trackObj.transform.SetParent(bondCard.transform, false);
            var trackImg = trackObj.GetComponent<Image>();
            trackImg.sprite = UIStyleHelper.WhiteSprite;
            trackImg.color = new Color(0.04f, 0.06f, 0.10f, 1f);
            trackImg.raycastTarget = false;
            var trackLe = trackObj.AddComponent<LayoutElement>();
            trackLe.minHeight = 8;
            trackLe.preferredHeight = 8;
            trackLe.flexibleHeight = 0;

            var fillObj = new GameObject("BondProgressFill", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(trackObj.transform, false);
            var fillRt = fillObj.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            bondProgressFill = fillObj.GetComponent<Image>();
            bondProgressFill.sprite = UIStyleHelper.WhiteSprite;
            bondProgressFill.color = UIStyleHelper.ColorPrimary;
            bondProgressFill.raycastTarget = false;

            // Dialogue Box
            var dlgBox = UIStyleHelper.CreatePanel(rightDetail.transform, "DialogueBox", new Color(0.05f, 0.07f, 0.12f, 0.96f), new RectOffset(16, 16, 12, 12));
            AddOutline(dlgBox, new Color(0.18f, 0.25f, 0.36f, 0.7f));
            var dlgLe = dlgBox.AddComponent<LayoutElement>();
            dlgLe.minHeight = 130;
            dlgLe.preferredHeight = 130;
            dlgLe.flexibleHeight = 1;
            var dlgVlg = dlgBox.GetComponent<VerticalLayoutGroup>();
            dlgVlg.spacing = 8;

            var dlgHeaderRow = new GameObject("DlgHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            dlgHeaderRow.transform.SetParent(dlgBox.transform, false);
            var dhrLe = dlgHeaderRow.AddComponent<LayoutElement>();
            dhrLe.minHeight = 20;
            dhrLe.preferredHeight = 20;
            dhrLe.flexibleHeight = 0;
            var dhrHlg = dlgHeaderRow.GetComponent<HorizontalLayoutGroup>();
            dhrHlg.childControlWidth = true;
            dhrHlg.childControlHeight = true;
            dhrHlg.childForceExpandWidth = false;

            var dlgHeader = UIStyleHelper.CreateText(dlgHeaderRow.transform, "DlgHeader", "PERCAKAPAN & KEGIATAN", 12, UIStyleHelper.ColorTextMuted, FontStyle.Bold);
            var dlgHeaderLe = dlgHeader.gameObject.AddComponent<LayoutElement>();
            dlgHeaderLe.minWidth = 0;
            dlgHeaderLe.preferredWidth = 0;
            dlgHeaderLe.flexibleWidth = 1;
            dialogueSpeakerText = UIStyleHelper.CreateText(dlgHeaderRow.transform, "DlgSpeaker", "", 12, UIStyleHelper.ColorPrimary, FontStyle.Bold, TextAnchor.MiddleRight);
            dialogueSpeakerText.gameObject.AddComponent<LayoutElement>().minWidth = 160;

            CreateDivider(dlgBox.transform);

            dialogueText = UIStyleHelper.CreateText(dlgBox.transform, "DlgText", "Pilih salah satu interaksi di bawah untuk berbicara atau berkegiatan.", 15, UIStyleHelper.ColorTextPrimary, FontStyle.Normal, TextAnchor.UpperLeft);
            dialogueText.lineSpacing = 1.3f;
            var dtLe = dialogueText.gameObject.AddComponent<LayoutElement>();
            dtLe.minWidth = 0;
            dtLe.preferredWidth = 0;
            dtLe.flexibleWidth = 1;
            dtLe.minHeight = 60;
            dtLe.preferredHeight = 60;
            dtLe.flexibleHeight = 1;

            // Action Buttons Row
            var btnRow = new GameObject("ActivityButtonsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            btnRow.transform.SetParent(rightDetail.transform, false);
            var btnHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            btnHlg.spacing = 12;
            btnHlg.childControlWidth = true;
            btnHlg.childControlHeight = true;
            btnHlg.childForceExpandWidth = true;
            btnHlg.childForceExpandHeight = true;
            var btnLe = btnRow.AddComponent<LayoutElement>();
            btnLe.minHeight = 72;
            btnLe.preferredHeight = 72;
            btnLe.flexibleHeight = 0;

            freeChatBtn = CreateActivityButton(btnRow.transform, "FreeChatBtn", "Ngobrol Santai\nGratis • +3 Kedekatan", new Color(0.16f, 0.24f, 0.38f), () =>
            {
                OnInteractClicked(SocialActivityType.FreeChat);
            }, out freeBtnLabel);

            simpleActivityBtn = CreateActivityButton(btnRow.transform, "SimpleActBtn", "Kegiatan Sosial\n3 cr • +12 Kedekatan", UIStyleHelper.ColorPrimary, () =>
            {
                OnInteractClicked(SocialActivityType.SimpleSocial);
            }, out simpleBtnLabel);

            specialActivityBtn = CreateActivityButton(btnRow.transform, "SpecialActBtn", "Kegiatan Spesial\n8 cr • +25 Kedekatan", ColorSpecialPurple, () =>
            {
                OnInteractClicked(SocialActivityType.SpecialCharacter);
            }, out specialBtnLabel);

            SelectNpc("NPC_LYRA");
        }

        private Button CreateActivityButton(Transform parent, string name, string text, Color bgColor, System.Action onClick, out Text labelRef)
        {
            var btn = UIStyleHelper.CreateButton(parent, name, text, bgColor, onClick);
            AddOutline(btn.gameObject, Color.Lerp(bgColor, Color.white, 0.25f));
            var le = btn.GetComponent<LayoutElement>();
            le.minWidth = 0;
            le.preferredWidth = 0;
            le.flexibleWidth = 1;
            le.minHeight = 72;
            le.preferredHeight = 72;
            le.flexibleHeight = 0;

            labelRef = btn.GetComponentInChildren<Text>();
            if (labelRef != null)
            {
                labelRef.fontSize = 13;
                labelRef.lineSpacing = 1.25f;
            }
            return btn;
        }

        private void CreateNpcListItem(Transform parent, PersonalCharacterDefinition npc)
        {
            var cardColor = new Color(0.11f, 0.15f, 0.23f, 0.98f);
            var btn = UIStyleHelper.CreateButton(parent, "NpcItem_" + npc.characterId, "", cardColor, () =>
            {
                if (Application.isPlaying) AudioManager.Instance.PlayButtonClick();
                SelectNpc(npc.characterId);
            });
            AddOutline(btn.gameObject, UIStyleHelper.ColorBorder);

            var le = btn.GetComponent<LayoutElement>();
            le.minWidth = 0;
            le.preferredWidth = 0;
            le.flexibleWidth = 1;
            le.minHeight = 72;
            le.preferredHeight = 72;
            le.flexibleHeight = 0;

            var defaultLabel = btn.GetComponentInChildren<Text>();
            if (defaultLabel != null) defaultLabel.text = "";

            var row = new GameObject("RowContent", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(btn.transform, false);
            UIStyleHelper.SetRectFull(row.GetComponent<RectTransform>());
            var hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 12, 0, 0);
            hlg.spacing = 10;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Left accent bar
            var accentObj = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            accentObj.transform.SetParent(row.transform, false);
            var accImg = accentObj.GetComponent<Image>();
            accImg.sprite = UIStyleHelper.WhiteSprite;
            accImg.color = npc.isRomanceInterest ? ColorRomanceAccent : UIStyleHelper.ColorBorder;
            accImg.raycastTarget = false;
            var accLe = accentObj.AddComponent<LayoutElement>();
            accLe.minWidth = 5;
            accLe.preferredWidth = 5;
            accLe.flexibleWidth = 0;

            // Text stack (Name + Role)
            var textCol = new GameObject("TextCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            textCol.transform.SetParent(row.transform, false);
            var tcLe = textCol.AddComponent<LayoutElement>();
            tcLe.minWidth = 0;
            tcLe.preferredWidth = 0;
            tcLe.flexibleWidth = 1;
            var tcVlg = textCol.GetComponent<VerticalLayoutGroup>();
            tcVlg.padding = new RectOffset(0, 0, 8, 8);
            tcVlg.spacing = 2;
            tcVlg.childControlWidth = true;
            tcVlg.childControlHeight = true;
            tcVlg.childForceExpandWidth = true;
            tcVlg.childForceExpandHeight = false;

            string prefix = npc.isRomanceInterest ? "[R] " : "• ";
            var nameTxt = UIStyleHelper.CreateText(textCol.transform, "Name", prefix + npc.displayName, 15, Color.white, FontStyle.Bold);
            nameTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            string shortRole = npc.roleTitle.Replace(" (Potensi Romance)", "");
            var roleTxt = UIStyleHelper.CreateText(textCol.transform, "Role", shortRole, 12, UIStyleHelper.ColorTextSecondary);
            roleTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            // Right Bond Badge Pill
            var badgeHolder = new GameObject("BadgeHolder", typeof(RectTransform), typeof(VerticalLayoutGroup));
            badgeHolder.transform.SetParent(row.transform, false);
            var bhVlg = badgeHolder.GetComponent<VerticalLayoutGroup>();
            bhVlg.childAlignment = TextAnchor.MiddleRight;
            bhVlg.childControlWidth = true;
            bhVlg.childControlHeight = true;
            bhVlg.childForceExpandWidth = false;
            bhVlg.childForceExpandHeight = false;
            var bhLe = badgeHolder.AddComponent<LayoutElement>();
            bhLe.minWidth = 106;
            bhLe.preferredWidth = 106;
            bhLe.flexibleWidth = 0;

            var badgeObj = UIStyleHelper.CreateBadge(badgeHolder.transform, "Baru Kenal (0)", new Color(0.08f, 0.16f, 0.14f), UIStyleHelper.ColorSuccess);
            var bondTxt = badgeObj.GetComponentInChildren<Text>();
            if (bondTxt != null) bondTxt.fontSize = 11;
            var badgeBg = badgeObj.GetComponent<Image>();

            npcButtons[npc.characterId] = btn;
            npcBondBadges[npc.characterId] = bondTxt;
            npcBadgeBgs[npc.characterId] = badgeBg;
            npcAccentBars[npc.characterId] = accImg;
        }

        public void SelectNpc(string npcId)
        {
            selectedNpcId = npcId;
            RefreshView();
            var def = PersonalCharacterCatalog.GetById(npcId);
            if (def != null && dialogueText != null)
            {
                var mgr = SocialInteractionManager.Instance;
                int day = mgr != null ? mgr.GetCurrentDay() : 1;
                if (DailyScheduleService.IsNpcAvailableOnDay(npcId, day))
                {
                    dialogueText.color = UIStyleHelper.ColorTextPrimary;
                    dialogueText.text = string.Format("Anda menghampiri {0}. Pilih obrolan gratis atau ajak berkegiatan bersama!", def.displayName);
                }
                else
                {
                    dialogueText.color = UIStyleHelper.ColorWarning;
                    dialogueText.text = DailyScheduleService.GetNpcUnavailableReason(npcId, day);
                }
            }
        }

        private void OnInteractClicked(SocialActivityType type)
        {
            string response;
            bool ok = SocialInteractionManager.Instance.TryInteract(selectedNpcId, type, out response);
            if (Application.isPlaying)
            {
                if (ok)
                {
                    if (type == SocialActivityType.FreeChat) AudioManager.Instance.PlayButtonClick();
                    else AudioManager.Instance.PlayPurchase();
                }
                else
                {
                    AudioManager.Instance.PlayMatchFailure();
                }
            }

            if (dialogueText != null)
            {
                dialogueText.text = response;
                dialogueText.color = ok ? UIStyleHelper.ColorTextPrimary : UIStyleHelper.ColorWarning;
            }

            RefreshView();
        }

        public void RefreshView()
        {
            if (!isInitialized) return;

            var mgr = SocialInteractionManager.Instance;
            int currentDay = mgr.GetCurrentDay();
            int remainingSlots = mgr.GetRemainingActionSlots();
            int maxSlots = mgr.GetMaxActionSlots();

            foreach (var kv in npcButtons)
            {
                bool isSelected = kv.Key == selectedNpcId;
                bool isNpcHereToday = DailyScheduleService.IsNpcAvailableOnDay(kv.Key, currentDay);
                var npcDef = PersonalCharacterCatalog.GetById(kv.Key);
                var img = kv.Value.GetComponent<Image>();
                if (img != null)
                {
                    img.color = isSelected
                        ? UIStyleHelper.ColorCardSelected
                        : (isNpcHereToday ? new Color(0.11f, 0.15f, 0.23f, 0.98f) : new Color(0.08f, 0.10f, 0.15f, 0.85f));
                }

                var outline = kv.Value.GetComponent<Outline>();
                if (outline != null)
                {
                    outline.effectColor = isSelected ? UIStyleHelper.ColorBorderSelected : UIStyleHelper.ColorBorder;
                }

                Image acc;
                if (npcAccentBars.TryGetValue(kv.Key, out acc) && acc != null)
                {
                    bool isRomance = npcDef != null && npcDef.isRomanceInterest;
                    acc.color = !isNpcHereToday
                        ? new Color(0.25f, 0.25f, 0.30f)
                        : (isSelected ? UIStyleHelper.ColorBorderSelected : (isRomance ? ColorRomanceAccent : new Color(0.28f, 0.36f, 0.50f)));
                }

                var st = mgr.GetState(kv.Key);
                int pts = st != null ? st.bondPoints : 0;

                Text badge;
                if (npcBondBadges.TryGetValue(kv.Key, out badge) && badge != null)
                {
                    badge.text = isNpcHereToday
                        ? string.Format("{0} ({1})", mgr.GetBondRankLabel(kv.Key), pts)
                        : string.Format("Absen ({0})", pts);
                    badge.color = !isNpcHereToday
                        ? UIStyleHelper.ColorTextMuted
                        : (pts >= 60 ? ColorRomanceAccent : (pts >= 30 ? UIStyleHelper.ColorPrimary : UIStyleHelper.ColorSuccess));
                }

                Image badgeBg;
                if (npcBadgeBgs.TryGetValue(kv.Key, out badgeBg) && badgeBg != null)
                {
                    badgeBg.color = !isNpcHereToday
                        ? new Color(0.14f, 0.15f, 0.18f)
                        : (pts >= 60 ? new Color(0.28f, 0.12f, 0.20f) : (pts >= 30 ? new Color(0.10f, 0.20f, 0.32f) : new Color(0.08f, 0.16f, 0.14f)));
                }
            }

            var def = PersonalCharacterCatalog.GetById(selectedNpcId);
            var state = mgr.GetState(selectedNpcId);
            if (def == null) return;

            if (selectedPortrait != null)
            {
                var avatar = AlienAvatarService.Instance;
                selectedPortrait.sprite = avatar.GetPortraitForCharacter(def.originId, def.characterId, def.appearance);
            }
            if (portraitFrame != null)
            {
                portraitFrame.color = def.isRomanceInterest ? ColorRomanceAccent : UIStyleHelper.ColorBorderSelected;
            }
            if (selectedNameText != null)
                selectedNameText.text = def.displayName;
            if (romanceBadgeObj != null)
                romanceBadgeObj.SetActive(def.isRomanceInterest);
            if (selectedRaceBadgeText != null)
                selectedRaceBadgeText.text = def.originId;
            bool selectedAvailableToday = DailyScheduleService.IsNpcAvailableOnDay(def.characterId, currentDay);
            if (selectedRoleText != null)
            {
                string scheduleText = DailyScheduleService.GetNpcScheduleSummary(def.characterId);
                string presenceLabel = selectedAvailableToday ? "Hadir Hari Ini" : "Tidak Hadir Hari Ini";
                selectedRoleText.text = string.Format("{0}  •  {1} ({2})",
                    def.roleTitle.Replace(" (Potensi Romance)", ""), presenceLabel, scheduleText);
                selectedRoleText.color = selectedAvailableToday ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorDanger;
            }
            if (selectedBioText != null)
                selectedBioText.text = def.bio;

            int bondPts = state != null ? state.bondPoints : 0;
            bool talkedToday = state != null && state.talkedToday;
            bool didActivityToday = state != null && state.didActivityToday;

            if (selectedBondText != null)
                selectedBondText.text = string.Format("Kedekatan: {0}  ({1} / 60 Poin)", mgr.GetBondRankLabel(def.characterId), bondPts);

            if (bondProgressFill != null)
            {
                float ratio = Mathf.Clamp01(bondPts / 60f);
                var fillRt = bondProgressFill.rectTransform;
                fillRt.anchorMax = new Vector2(ratio, 1f);
                bondProgressFill.color = bondPts >= 60
                    ? (def.isRomanceInterest ? ColorRomanceAccent : UIStyleHelper.ColorWarning)
                    : (bondPts >= 30 ? UIStyleHelper.ColorSuccess : UIStyleHelper.ColorPrimary);
            }

            if (chatStatusBadgeText != null && chatStatusBadgeBg != null)
            {
                chatStatusBadgeText.text = talkedToday ? "Obrolan: Sudah (+3)" : "Obrolan: Tersedia";
                chatStatusBadgeText.color = talkedToday ? UIStyleHelper.ColorTextSecondary : UIStyleHelper.ColorSuccess;
                chatStatusBadgeBg.color = talkedToday ? new Color(0.14f, 0.18f, 0.25f) : new Color(0.09f, 0.22f, 0.16f);
            }

            if (activityStatusBadgeText != null && activityStatusBadgeBg != null)
            {
                activityStatusBadgeText.text = didActivityToday ? "Kegiatan: Selesai Hari Ini" : "Kegiatan: Tersedia";
                activityStatusBadgeText.color = didActivityToday ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorSuccess;
                activityStatusBadgeBg.color = didActivityToday ? new Color(0.24f, 0.18f, 0.09f) : new Color(0.09f, 0.22f, 0.16f);
            }

            if (actionSlotBadgeText != null && actionSlotBadgeBg != null)
            {
                actionSlotBadgeText.text = string.Format("Slot Waktu: {0}/{1}", remainingSlots, maxSlots);
                actionSlotBadgeText.color = remainingSlots > 0 ? UIStyleHelper.ColorPrimary : UIStyleHelper.ColorDanger;
                actionSlotBadgeBg.color = remainingSlots > 0 ? new Color(0.10f, 0.18f, 0.28f) : new Color(0.26f, 0.10f, 0.12f);
            }

            if (dialogueSpeakerText != null)
                dialogueSpeakerText.text = def.displayName;

            if (freeBtnLabel != null)
                freeBtnLabel.text = !selectedAvailableToday
                    ? "Ngobrol Santai\n(Tidak Hadir Hari Ini)"
                    : (talkedToday ? "Ngobrol Santai\nGratis • Ngobrol Lagi" : "Ngobrol Santai\nGratis • +3 Kedekatan");

            if (simpleBtnLabel != null)
                simpleBtnLabel.text = !selectedAvailableToday
                    ? string.Format("{0}\n(Tidak Hadir Hari Ini)", def.simpleActivityName)
                    : (didActivityToday
                        ? string.Format("{0}\nSelesai Hari Ini", def.simpleActivityName)
                        : (remainingSlots <= 0
                            ? string.Format("{0}\nSlot Waktu Habis", def.simpleActivityName)
                            : string.Format("{0}\n{1} cr • +12 Kedekatan (1 Slot)", def.simpleActivityName, def.simpleActivityCost)));

            if (specialBtnLabel != null)
                specialBtnLabel.text = !selectedAvailableToday
                    ? string.Format("{0}\n(Tidak Hadir Hari Ini)", def.specialActivityName)
                    : (didActivityToday
                        ? string.Format("{0}\nSelesai Hari Ini", def.specialActivityName)
                        : (remainingSlots <= 0
                            ? string.Format("{0}\nSlot Waktu Habis", def.specialActivityName)
                            : string.Format("{0}\n{1} cr • +25 Kedekatan (1 Slot)", def.specialActivityName, def.specialActivityCost)));

            if (freeChatBtn != null) freeChatBtn.interactable = selectedAvailableToday;
            bool canDoPaid = selectedAvailableToday && !didActivityToday && remainingSlots > 0;
            if (simpleActivityBtn != null) simpleActivityBtn.interactable = canDoPaid;
            if (specialActivityBtn != null) specialActivityBtn.interactable = canDoPaid;

            SetButtonTint(freeChatBtn, selectedAvailableToday ? new Color(0.16f, 0.24f, 0.38f) : new Color(0.12f, 0.14f, 0.18f));
            SetButtonTint(simpleActivityBtn, canDoPaid ? UIStyleHelper.ColorPrimary : new Color(0.14f, 0.18f, 0.24f));
            SetButtonTint(specialActivityBtn, canDoPaid ? ColorSpecialPurple : new Color(0.18f, 0.14f, 0.22f));
        }

        private static void SetButtonTint(Button btn, Color color)
        {
            if (btn == null) return;
            var img = btn.GetComponent<Image>();
            if (img != null) img.color = color;
            var cb = btn.colors;
            cb.normalColor = color;
            cb.highlightedColor = Color.Lerp(color, Color.white, 0.22f);
            cb.pressedColor = Color.Lerp(color, Color.black, 0.25f);
            btn.colors = cb;
        }

        private static void AddOutline(GameObject obj, Color color)
        {
            var outline = obj.GetComponent<Outline>();
            if (outline == null) outline = obj.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(1.2f, -1.2f);
        }

        private static void CreateDivider(Transform parent)
        {
            var divider = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            divider.transform.SetParent(parent, false);
            var divImg = divider.GetComponent<Image>();
            divImg.sprite = UIStyleHelper.WhiteSprite;
            divImg.color = new Color(0.24f, 0.32f, 0.44f, 0.45f);
            divImg.raycastTarget = false;
            var divLe = divider.AddComponent<LayoutElement>();
            divLe.minHeight = 1;
            divLe.preferredHeight = 1;
            divLe.flexibleHeight = 0;
        }
    }
}
