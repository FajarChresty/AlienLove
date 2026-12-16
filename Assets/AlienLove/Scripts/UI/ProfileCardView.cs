using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class ProfileCardView : MonoBehaviour
    {
        private Image portraitImage;
        private Image portraitFrame;
        private Text nameText;
        private Text idText;
        private Text raceBadgeText;
        private Image raceBadgeBg;
        private Text cvNoticeText;

        private Transform tagsContainer;
        private Transform greenFlagsContainer;
        private Transform redFlagsContainer;
        private Image dealBreakerBg;
        private Text dealBreakerText;
        private Transform traitsContainer;

        private readonly List<TraitRowUI> traitRows = new List<TraitRowUI>();
        private bool isInitialized = false;

        private class TraitRowUI
        {
            public Text nameLabel;
            public Image[] segments;
            public Text valueLabel;
        }

        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;
            BuildUI();
        }

        private void BuildUI()
        {
            Image bg = gameObject.GetComponent<Image>();
            if (bg == null) bg = gameObject.AddComponent<Image>();
            bg.sprite = UIStyleHelper.WhiteSprite;
            bg.color = UIStyleHelper.ColorCardDark;
            bg.raycastTarget = false;

            HorizontalLayoutGroup splitHlg = gameObject.GetComponent<HorizontalLayoutGroup>();
            if (splitHlg == null) splitHlg = gameObject.AddComponent<HorizontalLayoutGroup>();
            splitHlg.padding = new RectOffset(14, 14, 12, 12);
            splitHlg.spacing = 14;
            splitHlg.childControlWidth = true;
            splitHlg.childControlHeight = true;
            splitHlg.childForceExpandWidth = false;
            splitHlg.childForceExpandHeight = true;

            GameObject leftCol = new GameObject("LeftInfoCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            leftCol.transform.SetParent(transform, false);
            Image lcImg = leftCol.GetComponent<Image>();
            lcImg.sprite = UIStyleHelper.WhiteSprite;
            lcImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            lcImg.raycastTarget = false;

            LayoutElement lcLe = leftCol.AddComponent<LayoutElement>();
            lcLe.preferredWidth = 400;
            lcLe.minWidth = 360;
            lcLe.flexibleWidth = 0;

            VerticalLayoutGroup lcVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            lcVlg.padding = new RectOffset(14, 14, 12, 12);
            lcVlg.spacing = 8;
            lcVlg.childControlWidth = true;
            lcVlg.childControlHeight = true;
            lcVlg.childForceExpandWidth = true;
            lcVlg.childForceExpandHeight = false;

            GameObject idHeaderRow = new GameObject("IdHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            idHeaderRow.transform.SetParent(leftCol.transform, false);
            LayoutElement idhLe = idHeaderRow.AddComponent<LayoutElement>();
            idhLe.preferredHeight = 88;
            idhLe.minHeight = 88;
            idhLe.flexibleHeight = 0;

            HorizontalLayoutGroup idhHlg = idHeaderRow.GetComponent<HorizontalLayoutGroup>();
            idhHlg.spacing = 12;
            idhHlg.childControlWidth = true;
            idhHlg.childControlHeight = true;
            idhHlg.childForceExpandWidth = false;

            GameObject portraitBox = new GameObject("PortraitBox", typeof(RectTransform), typeof(Image));
            portraitBox.transform.SetParent(idHeaderRow.transform, false);
            LayoutElement pLe = portraitBox.AddComponent<LayoutElement>();
            pLe.minWidth = 84;
            pLe.preferredWidth = 84;
            pLe.minHeight = 84;
            pLe.preferredHeight = 84;
            pLe.flexibleWidth = 0;
            pLe.flexibleHeight = 0;
            portraitFrame = portraitBox.GetComponent<Image>();
            portraitFrame.sprite = UIStyleHelper.WhiteSprite;
            portraitFrame.color = UIStyleHelper.ColorBorder;
            portraitFrame.raycastTarget = false;

            GameObject portraitImgObj = new GameObject("PortraitImg", typeof(RectTransform), typeof(Image));
            portraitImgObj.transform.SetParent(portraitBox.transform, false);
            RectTransform pirt = portraitImgObj.GetComponent<RectTransform>();
            pirt.anchorMin = Vector2.zero;
            pirt.anchorMax = Vector2.one;
            pirt.offsetMin = new Vector2(3, 3);
            pirt.offsetMax = new Vector2(-3, -3);
            portraitImage = portraitImgObj.GetComponent<Image>();
            portraitImage.raycastTarget = false;

            GameObject textCol = new GameObject("TextCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            textCol.transform.SetParent(idHeaderRow.transform, false);
            LayoutElement tcLe = textCol.AddComponent<LayoutElement>();
            tcLe.flexibleWidth = 1;

            VerticalLayoutGroup tcVlg = textCol.GetComponent<VerticalLayoutGroup>();
            tcVlg.spacing = 3;
            tcVlg.childControlWidth = true;
            tcVlg.childControlHeight = true;
            tcVlg.childForceExpandWidth = true;
            tcVlg.childForceExpandHeight = false;

            nameText = UIStyleHelper.CreateText(textCol.transform, "Name", "Nama Karakter", 18, Color.white, FontStyle.Bold);
            nameText.gameObject.AddComponent<LayoutElement>().preferredHeight = 24;

            idText = UIStyleHelper.CreateText(textCol.transform, "Id", "ID: -", 11, UIStyleHelper.ColorTextMuted);
            idText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16;

            GameObject raceBadgeObj = new GameObject("RaceBadge", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            raceBadgeObj.transform.SetParent(textCol.transform, false);
            raceBadgeBg = raceBadgeObj.GetComponent<Image>();
            raceBadgeBg.sprite = UIStyleHelper.WhiteSprite;
            raceBadgeBg.raycastTarget = false;
            HorizontalLayoutGroup rhlg = raceBadgeObj.GetComponent<HorizontalLayoutGroup>();
            rhlg.padding = new RectOffset(8, 8, 2, 2);
            ContentSizeFitter rcsf = raceBadgeObj.GetComponent<ContentSizeFitter>();
            rcsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            rcsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            LayoutElement rble = raceBadgeObj.AddComponent<LayoutElement>();
            rble.preferredHeight = 22;
            raceBadgeText = UIStyleHelper.CreateText(raceBadgeObj.transform, "RaceLabel", "Ras Alien", 11, Color.white, FontStyle.Bold);

            cvNoticeText = UIStyleHelper.CreateText(textCol.transform, "Notice", "CV Resmi (Publik)", 11, UIStyleHelper.ColorTextSecondary, FontStyle.Italic);
            cvNoticeText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16;

            CreateDivider(leftCol.transform);

            var thText = UIStyleHelper.CreateText(leftCol.transform, "TagsHeader", "Ciri & Kepribadian (Tags):", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            thText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            GameObject tagsObj = new GameObject("TagsContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tagsObj.transform.SetParent(leftCol.transform, false);
            VerticalLayoutGroup tVlg = tagsObj.GetComponent<VerticalLayoutGroup>();
            tVlg.spacing = 6;
            tVlg.childControlWidth = true;
            tVlg.childControlHeight = true;
            tVlg.childForceExpandWidth = true;
            tVlg.childForceExpandHeight = false;
            tagsContainer = tagsObj.transform;

            CreateDivider(leftCol.transform);

            var gt = UIStyleHelper.CreateText(leftCol.transform, "GTitle", "Yang Dicari (Green Flags):", 12, UIStyleHelper.ColorSuccess, FontStyle.Bold);
            gt.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            GameObject greenBox = new GameObject("GreenFlagsBox", typeof(RectTransform), typeof(VerticalLayoutGroup));
            greenBox.transform.SetParent(leftCol.transform, false);
            VerticalLayoutGroup gVlg = greenBox.GetComponent<VerticalLayoutGroup>();
            gVlg.spacing = 6;
            gVlg.childControlWidth = true;
            gVlg.childControlHeight = true;
            gVlg.childForceExpandWidth = true;
            gVlg.childForceExpandHeight = false;
            greenFlagsContainer = greenBox.transform;

            CreateDivider(leftCol.transform);

            var rt = UIStyleHelper.CreateText(leftCol.transform, "RTitle", "Yang Dihindari (Red Flags):", 12, UIStyleHelper.ColorDanger, FontStyle.Bold);
            rt.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            GameObject redBox = new GameObject("RedFlagsBox", typeof(RectTransform), typeof(VerticalLayoutGroup));
            redBox.transform.SetParent(leftCol.transform, false);
            VerticalLayoutGroup rVlg = redBox.GetComponent<VerticalLayoutGroup>();
            rVlg.spacing = 6;
            rVlg.childControlWidth = true;
            rVlg.childControlHeight = true;
            rVlg.childForceExpandWidth = true;
            rVlg.childForceExpandHeight = false;
            redFlagsContainer = redBox.transform;

            CreateDivider(leftCol.transform);

            var dbTitle = UIStyleHelper.CreateText(leftCol.transform, "DealBreakerTitle", "Batas Mutlak (Deal-Breaker):", 12, new Color(1f, 0.45f, 0.45f), FontStyle.Bold);
            dbTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            GameObject dbBox = new GameObject("DealBreakerBox", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            dbBox.transform.SetParent(leftCol.transform, false);
            dealBreakerBg = dbBox.GetComponent<Image>();
            dealBreakerBg.sprite = UIStyleHelper.WhiteSprite;
            dealBreakerBg.color = new Color(0.38f, 0.09f, 0.12f, 0.95f);
            dealBreakerBg.raycastTarget = false;

            HorizontalLayoutGroup dbHlg = dbBox.GetComponent<HorizontalLayoutGroup>();
            dbHlg.padding = new RectOffset(10, 10, 6, 6);
            dbHlg.childControlWidth = true;
            dbHlg.childControlHeight = true;
            dbHlg.childForceExpandWidth = true;
            dbHlg.childForceExpandHeight = false;

            LayoutElement dbLe = dbBox.AddComponent<LayoutElement>();
            dbLe.minHeight = 30;
            dbLe.preferredHeight = 34;

            dealBreakerText = UIStyleHelper.CreateText(dbBox.transform, "DealBreakerValue", "(Tidak ada)", 12, new Color(1f, 0.85f, 0.85f), FontStyle.Bold);

            GameObject rightCol = new GameObject("RightTraitsCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            rightCol.transform.SetParent(transform, false);
            Image rcImg = rightCol.GetComponent<Image>();
            rcImg.sprite = UIStyleHelper.WhiteSprite;
            rcImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            rcImg.raycastTarget = false;

            LayoutElement rcLe = rightCol.AddComponent<LayoutElement>();
            rcLe.flexibleWidth = 1;

            VerticalLayoutGroup rcVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rcVlg.padding = new RectOffset(16, 16, 12, 12);
            rcVlg.spacing = 8;
            rcVlg.childControlWidth = true;
            rcVlg.childControlHeight = true;
            rcVlg.childForceExpandWidth = true;
            rcVlg.childForceExpandHeight = false;

            var trh = UIStyleHelper.CreateText(rightCol.transform, "TraitsHeader", "Formulir 15 Dimensi Trait Karakter (Tingkat Level 1 - 4):", 13, UIStyleHelper.ColorTextPrimary, FontStyle.Bold);
            trh.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            RectTransform traitsScrollContent;
            ScrollRect traitsSr = UIStyleHelper.CreateScrollView(rightCol.transform, "TraitsScrollView", out traitsScrollContent);
            LayoutElement srLe = traitsSr.gameObject.AddComponent<LayoutElement>();
            srLe.minHeight = 300;
            srLe.flexibleHeight = 1;
            traitsContainer = traitsScrollContent;

            traitRows.Clear();
            for (int i = 0; i < TraitCatalog.TraitCount; i++)
            {
                var def = TraitCatalog.GetByIndex(i);
                GameObject rowObj = new GameObject("TraitRow_" + i, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(Image));
                rowObj.transform.SetParent(traitsContainer, false);

                Image rowBg = rowObj.GetComponent<Image>();
                rowBg.sprite = UIStyleHelper.WhiteSprite;
                rowBg.color = (i % 2 == 0) ? new Color(0.12f, 0.16f, 0.23f, 0.9f) : new Color(0.09f, 0.12f, 0.18f, 0.9f);
                rowBg.raycastTarget = false;

                HorizontalLayoutGroup rowHlg = rowObj.GetComponent<HorizontalLayoutGroup>();
                rowHlg.padding = new RectOffset(12, 12, 6, 6);
                rowHlg.spacing = 12;
                rowHlg.childControlWidth = true;
                rowHlg.childControlHeight = true;
                rowHlg.childForceExpandWidth = false;
                rowHlg.childForceExpandHeight = false;

                LayoutElement rowLe = rowObj.AddComponent<LayoutElement>();
                rowLe.minHeight = 36;
                rowLe.preferredHeight = 38;
                rowLe.flexibleHeight = 0;

                Text nameL = UIStyleHelper.CreateText(rowObj.transform, "Name", (i + 1) + ". " + def.displayName, 12, Color.white, FontStyle.Bold);
                nameL.alignment = TextAnchor.MiddleLeft;
                LayoutElement nlLe = nameL.gameObject.AddComponent<LayoutElement>();
                nlLe.minWidth = 190;
                nlLe.preferredWidth = 210;
                nlLe.flexibleWidth = 1;

                GameObject segsRow = new GameObject("SegmentsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                segsRow.transform.SetParent(rowObj.transform, false);
                LayoutElement segsLe = segsRow.AddComponent<LayoutElement>();
                segsLe.minWidth = 120;
                segsLe.preferredWidth = 120;
                segsLe.flexibleWidth = 0;
                segsLe.minHeight = 8;
                segsLe.preferredHeight = 8;
                segsLe.flexibleHeight = 0;

                HorizontalLayoutGroup sHlg = segsRow.GetComponent<HorizontalLayoutGroup>();
                sHlg.spacing = 6;
                sHlg.childControlWidth = true;
                sHlg.childControlHeight = true;
                sHlg.childForceExpandWidth = true;
                sHlg.childForceExpandHeight = false;

                Image[] segs = new Image[4];
                for (int s = 0; s < 4; s++)
                {
                    GameObject seg = new GameObject("Seg_" + s, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                    seg.transform.SetParent(segsRow.transform, false);

                    LayoutElement segLe = seg.GetComponent<LayoutElement>();
                    segLe.flexibleWidth = 1;
                    segLe.minHeight = 8;
                    segLe.preferredHeight = 8;
                    segLe.flexibleHeight = 0;

                    Image segImg = seg.GetComponent<Image>();
                    segImg.sprite = UIStyleHelper.WhiteSprite;
                    segImg.color = new Color(0.18f, 0.22f, 0.28f, 0.7f);
                    segImg.raycastTarget = false;
                    segs[s] = segImg;
                }

                Text valL = UIStyleHelper.CreateText(rowObj.transform, "Val", "Posisi", 11, UIStyleHelper.ColorPrimary, FontStyle.Normal, TextAnchor.MiddleRight);
                LayoutElement vlLe = valL.gameObject.AddComponent<LayoutElement>();
                vlLe.minWidth = 200;
                vlLe.preferredWidth = 240;
                vlLe.flexibleWidth = 1.2f;

                traitRows.Add(new TraitRowUI
                {
                    nameLabel = nameL,
                    segments = segs,
                    valueLabel = valL
                });
            }
        }

        private void CreateDivider(Transform parent)
        {
            GameObject div = new GameObject("Div", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(parent, false);
            Image img = div.GetComponent<Image>();
            img.sprite = UIStyleHelper.WhiteSprite;
            img.color = new Color(0.18f, 0.24f, 0.35f, 0.6f);
            img.raycastTarget = false;
            LayoutElement le = div.GetComponent<LayoutElement>();
            le.minHeight = 1;
            le.preferredHeight = 1;
            le.flexibleHeight = 0;
        }

        public void SetCharacter(CharacterRecord character, bool showAsCv = true)
        {
            Initialize();

            if (character == null)
            {
                nameText.text = "Tidak Ada Karakter";
                idText.text = "-";
                return;
            }

            var avatarService = AlienAvatarService.Instance;
            var race = avatarService.GetRace(character.originId, character.characterId);
            portraitImage.sprite = avatarService.GetPortraitForCharacter(character.originId, character.characterId, character.appearance);
            Color raceColor = avatarService.GetRaceColor(race);
            portraitFrame.color = raceColor;

            nameText.text = character.displayName;
            idText.text = "ID: " + character.characterId;

            raceBadgeText.text = avatarService.GetRaceLabel(race);
            raceBadgeBg.color = new Color(raceColor.r * 0.4f, raceColor.g * 0.4f, raceColor.b * 0.4f, 0.95f);

            cvNoticeText.text = showAsCv ? "Formulir CV Resmi (Publik)" : "Data Asli Karakter";
            cvNoticeText.color = showAsCv ? UIStyleHelper.ColorTextSecondary : UIStyleHelper.ColorWarning;

            CvData cv = showAsCv ? character.GetDisplayedCv() : null;
            var tags = (showAsCv && cv != null) ? cv.tags : character.tags;
            PopulateBadgesMultiRow(tagsContainer, tags, new Color(0.18f, 0.24f, 0.35f), UIStyleHelper.ColorTextPrimary, 2);

            PopulateBadgesMultiRow(greenFlagsContainer, character.greenFlags, new Color(0.08f, 0.35f, 0.20f), new Color(0.5f, 0.98f, 0.7f), 2, "+ ");

            PopulateBadgesMultiRow(redFlagsContainer, character.redFlags, new Color(0.45f, 0.12f, 0.16f), new Color(1f, 0.65f, 0.7f), 2, "- ");

            if (dealBreakerText != null)
            {
                string rawDb = character.dealBreakerId != null ? character.dealBreakerId.Trim() : "";
                if (string.IsNullOrEmpty(rawDb))
                {
                    dealBreakerText.text = "(Tidak ada batas mutlak)";
                    dealBreakerText.color = UIStyleHelper.ColorTextMuted;
                    if (dealBreakerBg != null) dealBreakerBg.color = new Color(0.14f, 0.17f, 0.22f, 0.85f);
                }
                else if (rawDb.StartsWith("!"))
                {
                    string req = rawDb.Substring(1).Trim();
                    dealBreakerText.text = string.Format("WAJIB PUNYA: {0} ({1})", req, rawDb);
                    dealBreakerText.color = new Color(1f, 0.90f, 0.65f);
                    if (dealBreakerBg != null) dealBreakerBg.color = new Color(0.42f, 0.20f, 0.08f, 0.95f);
                }
                else
                {
                    dealBreakerText.text = string.Format("TOLAK KERAS: {0}", rawDb);
                    dealBreakerText.color = new Color(1f, 0.82f, 0.84f);
                    if (dealBreakerBg != null) dealBreakerBg.color = new Color(0.42f, 0.09f, 0.13f, 0.95f);
                }
            }

            int[] traits = (showAsCv && cv != null && cv.statedTraits != null) ? cv.statedTraits : character.actualTraits;
            int[] prefs = (showAsCv && cv != null && cv.statedPartnerPreferences != null) ? cv.statedPartnerPreferences : character.partnerPreferences;

            for (int i = 0; i < TraitCatalog.TraitCount; i++)
            {
                var def = TraitCatalog.GetByIndex(i);
                int val = (traits != null && i < traits.Length) ? traits[i] : 0;
                string label = def.GetLabel(val);

                var row = traitRows[i];
                for (int s = 0; s < 4; s++)
                {
                    if (s <= val)
                    {
                        row.segments[s].color = raceColor;
                    }
                    else
                    {
                        row.segments[s].color = new Color(0.14f, 0.18f, 0.25f, 0.8f);
                    }
                }

                if (prefs != null && i < prefs.Length)
                {
                    string prefLabel = def.GetLabel(prefs[i]);
                    row.valueLabel.text = label + "  |  Cari: " + prefLabel;
                }
                else
                {
                    row.valueLabel.text = label;
                }
            }
        }

        private void PopulateBadgesMultiRow(Transform container, List<string> items, Color bgColor, Color textColor, int maxPerRow, string prefix = "")
        {
            ClearChildren(container);

            if (items == null || items.Count == 0)
            {
                UIStyleHelper.CreateText(container, "None", "(Tidak ada)", 11, UIStyleHelper.ColorTextMuted);
                return;
            }

            GameObject currentRow = null;
            for (int i = 0; i < items.Count; i++)
            {
                if (i % maxPerRow == 0)
                {
                    currentRow = new GameObject("BadgeRow_" + (i / maxPerRow), typeof(RectTransform), typeof(HorizontalLayoutGroup));
                    currentRow.transform.SetParent(container, false);
                    HorizontalLayoutGroup hlg = currentRow.GetComponent<HorizontalLayoutGroup>();
                    hlg.spacing = 8;
                    hlg.childControlWidth = false;
                    hlg.childControlHeight = true;
                    hlg.childForceExpandWidth = false;
                    hlg.childForceExpandHeight = false;

                    LayoutElement le = currentRow.AddComponent<LayoutElement>();
                    le.minHeight = 26;
                    le.preferredHeight = 28;
                }

                UIStyleHelper.CreateBadge(currentRow.transform, prefix + items[i], bgColor, textColor);
            }
        }

        private void ClearChildren(Transform t)
        {
            if (t == null) return;
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var childGo = t.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(childGo);
                else DestroyImmediate(childGo);
            }
        }
    }
}
