using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class CandidateSelectionView : MonoBehaviour
    {
        private MatchmakingController controller;
        private CharacterRepository repository;
        private string currentClientId;
        private CharacterRecord currentClient;
        private string selectedCandidateId;

        private Transform candidateListContainer;
        private readonly List<CandidateCardItem> candidateCards = new List<CandidateCardItem>();

        private GameObject comparisonContainer;
        private ProfileCardView candidateProfileView;
        private Text comparisonNoticeText;

        private Button recommendButton;
        private Button declineButton;
        private Toggle optInToggle;
        private Text actionStatusText;

        private bool isInitialized = false;

        public event Action<string> OnCandidateSelected;
        public event Action<string> OnRecommended;
        public event Action<bool> OnDeclined;

        private class CandidateCardItem
        {
            public string candidateId;
            public GameObject rootObject;
            public Image background;
            public Image portrait;
            public Image frame;
            public Text nameText;
            public Text raceText;
            public Text tagsSummaryText;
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

            VerticalLayoutGroup vlg = gameObject.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 12, 12);
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject splitRow = new GameObject("SplitRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            splitRow.transform.SetParent(transform, false);
            LayoutElement sprLe = splitRow.AddComponent<LayoutElement>();
            sprLe.flexibleHeight = 1;
            sprLe.minHeight = 420;

            HorizontalLayoutGroup spHlg = splitRow.GetComponent<HorizontalLayoutGroup>();
            spHlg.spacing = 16;
            spHlg.childControlWidth = true;
            spHlg.childControlHeight = true;
            spHlg.childForceExpandWidth = true;
            spHlg.childForceExpandHeight = true;

            GameObject leftCol = new GameObject("LeftListCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            leftCol.transform.SetParent(splitRow.transform, false);
            Image lcImg = leftCol.GetComponent<Image>();
            lcImg.sprite = UIStyleHelper.WhiteSprite;
            lcImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            lcImg.raycastTarget = false;

            LayoutElement lcLe = leftCol.AddComponent<LayoutElement>();
            lcLe.preferredWidth = 360;
            lcLe.minWidth = 320;

            VerticalLayoutGroup lcVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            lcVlg.padding = new RectOffset(12, 12, 10, 10);
            lcVlg.spacing = 8;
            lcVlg.childControlWidth = true;
            lcVlg.childControlHeight = true;
            lcVlg.childForceExpandWidth = true;
            lcVlg.childForceExpandHeight = false;

            var lh = UIStyleHelper.CreateText(leftCol.transform, "ListHeader", "Daftar Kandidat di Database:", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            lh.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;

            RectTransform candContent;
            ScrollRect candSr = UIStyleHelper.CreateScrollView(leftCol.transform, "CandidateScrollView", out candContent);
            LayoutElement candSrLe = candSr.gameObject.AddComponent<LayoutElement>();
            candSrLe.minHeight = 340;
            candSrLe.flexibleHeight = 1;
            candidateListContainer = candContent;

            GameObject rightCol = new GameObject("RightDetailCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            rightCol.transform.SetParent(splitRow.transform, false);
            LayoutElement rcLe = rightCol.AddComponent<LayoutElement>();
            rcLe.flexibleWidth = 1;

            VerticalLayoutGroup rcVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rcVlg.spacing = 6;
            rcVlg.childControlWidth = true;
            rcVlg.childControlHeight = true;
            rcVlg.childForceExpandWidth = true;
            rcVlg.childForceExpandHeight = false;

            var dh = UIStyleHelper.CreateText(rightCol.transform, "DetailHeader", "Detail Profil Kandidat Terpilih:", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            dh.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            comparisonNoticeText = UIStyleHelper.CreateText(rightCol.transform, "NoticeText",
                "Pilih salah satu kandidat di samping untuk melihat formulir profil lengkap.", 13, UIStyleHelper.ColorTextMuted, FontStyle.Italic, TextAnchor.MiddleCenter);
            comparisonNoticeText.gameObject.AddComponent<LayoutElement>().preferredHeight = 40;

            comparisonContainer = new GameObject("CandidateProfileContainer", typeof(RectTransform));
            comparisonContainer.transform.SetParent(rightCol.transform, false);
            LayoutElement ccLe = comparisonContainer.AddComponent<LayoutElement>();
            ccLe.minHeight = 360;
            ccLe.flexibleHeight = 1;

            candidateProfileView = comparisonContainer.AddComponent<ProfileCardView>();
            candidateProfileView.Initialize();

            GameObject actionBar = new GameObject("ActionBar", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            actionBar.transform.SetParent(transform, false);
            Image abImg = actionBar.GetComponent<Image>();
            abImg.sprite = UIStyleHelper.WhiteSprite;
            abImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            abImg.raycastTarget = false;

            VerticalLayoutGroup abVlg = actionBar.GetComponent<VerticalLayoutGroup>();
            abVlg.padding = new RectOffset(16, 16, 10, 10);
            abVlg.spacing = 8;
            abVlg.childControlWidth = true;
            abVlg.childControlHeight = true;
            abVlg.childForceExpandWidth = true;
            abVlg.childForceExpandHeight = false;

            LayoutElement abLe = actionBar.AddComponent<LayoutElement>();
            abLe.minHeight = 98;
            abLe.preferredHeight = 104;

            actionStatusText = UIStyleHelper.CreateText(actionBar.transform, "ActionStatus",
                "Pilih kandidat dari daftar untuk merekomendasikan, atau pilih opsi Tolak jika tidak ada yang cocok.", 12, UIStyleHelper.ColorTextSecondary);
            actionStatusText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            GameObject btnRow = new GameObject("ButtonsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            btnRow.transform.SetParent(actionBar.transform, false);
            LayoutElement brLe = btnRow.AddComponent<LayoutElement>();
            brLe.preferredHeight = 44;

            HorizontalLayoutGroup bHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 16;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = false;
            bHlg.childForceExpandHeight = false;

            recommendButton = UIStyleHelper.CreateButton(btnRow.transform, "RecommendBtn", "Rekomendasikan Pasangan Ini", UIStyleHelper.ColorSuccess, () =>
            {
                OnRecommendClicked();
            });
            recommendButton.interactable = false;
            LayoutElement recLe = recommendButton.GetComponent<LayoutElement>();
            recLe.minWidth = 280;
            recLe.preferredWidth = 320;
            recLe.flexibleWidth = 0;
            recLe.minHeight = 40;
            recLe.preferredHeight = 42;

            declineButton = UIStyleHelper.CreateButton(btnRow.transform, "DeclineBtn", "Tolak (Tidak Ada yang Cocok)", UIStyleHelper.ColorDanger, () =>
            {
                OnDeclineClicked();
            });
            LayoutElement decLe = declineButton.GetComponent<LayoutElement>();
            decLe.minWidth = 280;
            decLe.preferredWidth = 320;
            decLe.flexibleWidth = 0;
            decLe.minHeight = 40;
            decLe.preferredHeight = 42;

            GameObject toggleObj = new GameObject("OptInToggle", typeof(RectTransform), typeof(Toggle), typeof(HorizontalLayoutGroup));
            toggleObj.transform.SetParent(actionBar.transform, false);
            LayoutElement toLe = toggleObj.AddComponent<LayoutElement>();
            toLe.minHeight = 22;
            toLe.preferredHeight = 24;

            HorizontalLayoutGroup tHlg = toggleObj.GetComponent<HorizontalLayoutGroup>();
            tHlg.spacing = 8;
            tHlg.childControlWidth = true;
            tHlg.childControlHeight = true;
            tHlg.childForceExpandWidth = false;
            tHlg.childForceExpandHeight = false;

            optInToggle = toggleObj.GetComponent<Toggle>();
            optInToggle.isOn = true;

            GameObject boxObj = new GameObject("Box", typeof(RectTransform), typeof(Image));
            boxObj.transform.SetParent(toggleObj.transform, false);
            LayoutElement ble = boxObj.AddComponent<LayoutElement>();
            ble.minWidth = 18;
            ble.minHeight = 18;
            ble.preferredWidth = 18;
            ble.preferredHeight = 18;
            ble.flexibleWidth = 0;
            ble.flexibleHeight = 0;
            Image boxImg = boxObj.GetComponent<Image>();
            boxImg.sprite = UIStyleHelper.WhiteSprite;
            boxImg.color = UIStyleHelper.ColorPrimary;

            GameObject checkObj = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            checkObj.transform.SetParent(boxObj.transform, false);
            RectTransform crt = checkObj.GetComponent<RectTransform>();
            crt.anchorMin = Vector2.zero;
            crt.anchorMax = Vector2.one;
            crt.offsetMin = new Vector2(3, 3);
            crt.offsetMax = new Vector2(-3, -3);
            Image checkImg = checkObj.GetComponent<Image>();
            checkImg.sprite = UIStyleHelper.WhiteSprite;
            checkImg.color = Color.white;
            checkImg.raycastTarget = false;
            optInToggle.graphic = checkImg;

            var optInTxt = UIStyleHelper.CreateText(toggleObj.transform, "OptInLabel",
                "Tawarkan klien masuk ke database kandidat jika ditolak (Opt-In)", 11, UIStyleHelper.ColorTextSecondary);
            var optLe = optInTxt.gameObject.AddComponent<LayoutElement>();
            optLe.flexibleWidth = 1;
            optLe.preferredHeight = 20;
            optInTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            optInTxt.verticalOverflow = VerticalWrapMode.Truncate;
        }

        public void Bind(MatchmakingController matchController, CharacterRepository repo, string clientId, CharacterRecord clientRecord)
        {
            Initialize();
            controller = matchController;
            repository = repo;
            currentClientId = clientId;
            currentClient = clientRecord;
            selectedCandidateId = null;

            recommendButton.interactable = false;
            declineButton.interactable = true;
            comparisonNoticeText.gameObject.SetActive(true);
            candidateProfileView.gameObject.SetActive(false);

            RefreshCandidateList();
        }

        public void RefreshCandidateList()
        {
            if (controller == null) return;

            for (int i = 0; i < candidateCards.Count; i++)
            {
                if (candidateCards[i].rootObject != null) Destroy(candidateCards[i].rootObject);
            }
            candidateCards.Clear();

            var candidates = controller.GetAvailableCandidates();
            if (candidates == null || candidates.Count == 0)
            {
                UIStyleHelper.CreateText(candidateListContainer, "Empty", "(Tidak ada kandidat di database)", 12, UIStyleHelper.ColorTextMuted);
                return;
            }

            var avatarService = AlienAvatarService.Instance;

            foreach (var cand in candidates)
            {
                string id = cand.characterId;
                var race = avatarService.GetRace(cand.originId, id);
                Color raceColor = avatarService.GetRaceColor(race);

                GameObject cardObj = new GameObject("Card_" + id, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(Image), typeof(Button));
                cardObj.transform.SetParent(candidateListContainer, false);

                Image bgImg = cardObj.GetComponent<Image>();
                bgImg.sprite = UIStyleHelper.WhiteSprite;
                bgImg.color = UIStyleHelper.ColorCardDark;
                bgImg.raycastTarget = true;

                HorizontalLayoutGroup hlg = cardObj.GetComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(8, 10, 6, 6);
                hlg.spacing = 10;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;

                LayoutElement cle = cardObj.AddComponent<LayoutElement>();
                cle.minHeight = 68;
                cle.preferredHeight = 72;

                GameObject portraitBox = new GameObject("PortraitBox", typeof(RectTransform), typeof(Image));
                portraitBox.transform.SetParent(cardObj.transform, false);
                LayoutElement pLe = portraitBox.AddComponent<LayoutElement>();
                pLe.minWidth = 50;
                pLe.preferredWidth = 50;
                pLe.minHeight = 50;
                pLe.preferredHeight = 50;
                Image frameImg = portraitBox.GetComponent<Image>();
                frameImg.sprite = UIStyleHelper.WhiteSprite;
                frameImg.color = raceColor;
                frameImg.raycastTarget = false;

                GameObject portraitImgObj = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
                portraitImgObj.transform.SetParent(portraitBox.transform, false);
                UIStyleHelper.SetRectFull(portraitImgObj.GetComponent<RectTransform>());
                Image pImg = portraitImgObj.GetComponent<Image>();
                pImg.sprite = avatarService.GetPortraitForCharacter(cand.originId, id, cand.appearance);
                pImg.raycastTarget = false;

                GameObject infoCol = new GameObject("InfoCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
                infoCol.transform.SetParent(cardObj.transform, false);
                LayoutElement infoLe = infoCol.AddComponent<LayoutElement>();
                infoLe.flexibleWidth = 1;

                VerticalLayoutGroup ivlg = infoCol.GetComponent<VerticalLayoutGroup>();
                ivlg.spacing = 2;
                ivlg.childControlWidth = true;
                ivlg.childControlHeight = true;
                ivlg.childForceExpandWidth = true;
                ivlg.childForceExpandHeight = false;

                Text nameTxt = UIStyleHelper.CreateText(infoCol.transform, "Name", cand.displayName, 13, Color.white, FontStyle.Bold);
                nameTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

                Text raceTxt = UIStyleHelper.CreateText(infoCol.transform, "Race", avatarService.GetRaceLabel(race), 11, raceColor);
                raceTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 16;

                string tagsStr = (cand.tags != null && cand.tags.Count > 0) ? string.Join(", ", cand.tags.GetRange(0, Math.Min(3, cand.tags.Count))) : "";
                Text tagTxt = UIStyleHelper.CreateText(infoCol.transform, "Tags", tagsStr, 10, UIStyleHelper.ColorTextMuted);
                tagTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 14;

                Button btn = cardObj.GetComponent<Button>();
                btn.targetGraphic = bgImg;
                btn.onClick.AddListener(() =>
                {
                    SelectCandidate(id);
                });

                candidateCards.Add(new CandidateCardItem
                {
                    candidateId = id,
                    rootObject = cardObj,
                    background = bgImg,
                    portrait = pImg,
                    frame = frameImg,
                    nameText = nameTxt,
                    raceText = raceTxt,
                    tagsSummaryText = tagTxt
                });
            }

            if (candidates.Count > 0)
            {
                SelectCandidate(candidates[0].characterId);
            }
        }

        public void SelectCandidate(string candidateId)
        {
            if (string.IsNullOrEmpty(candidateId) || repository == null) return;

            bool sessionCompleted = controller != null && controller.CurrentSession != null && controller.CurrentSession.state == SessionState.Completed;

            selectedCandidateId = candidateId;
            recommendButton.interactable = !sessionCompleted;
            declineButton.interactable = !sessionCompleted;

            foreach (var card in candidateCards)
            {
                bool isThis = card.candidateId == candidateId;
                card.background.color = isThis ? UIStyleHelper.ColorCardSelected : UIStyleHelper.ColorCardDark;
                card.nameText.color = isThis ? Color.white : UIStyleHelper.ColorTextSecondary;
            }

            var candRecord = repository.Get(candidateId);
            if (candRecord != null)
            {
                comparisonNoticeText.gameObject.SetActive(false);
                candidateProfileView.gameObject.SetActive(true);
                candidateProfileView.SetCharacter(candRecord, showAsCv: true);
                actionStatusText.text = sessionCompleted
                    ? "Sesi klien ini sudah selesai. Silakan lanjut ke klien berikutnya."
                    : "Kandidat terpilih: " + candRecord.displayName + ". Siap direkomendasikan.";
            }

            if (controller != null && !sessionCompleted)
            {
                EnsureSessionActiveForSelection(candidateId);
            }

            if (OnCandidateSelected != null) OnCandidateSelected(candidateId);
        }

        private void EnsureSessionActiveForSelection(string candidateId)
        {
            if (controller == null) return;

            if (controller.CurrentSession == null)
            {
                controller.StartSession(currentClientId);
            }

            if (controller.CurrentSession != null && controller.CurrentSession.IsActive && controller.CurrentSession.state != SessionState.Completed)
            {
                controller.SelectCandidate(candidateId);
            }
        }

        private void OnRecommendClicked()
        {
            if (controller == null)
            {
                if (actionStatusText != null) actionStatusText.text = "Sesi controller belum siap.";
                return;
            }

            if (controller.CurrentSession != null && controller.CurrentSession.state == SessionState.Completed)
            {
                if (actionStatusText != null) actionStatusText.text = "Sesi klien ini sudah selesai. Silakan lanjut ke klien berikutnya.";
                recommendButton.interactable = false;
                declineButton.interactable = false;
                return;
            }

            if (string.IsNullOrEmpty(selectedCandidateId))
            {
                if (candidateCards.Count > 0)
                {
                    SelectCandidate(candidateCards[0].candidateId);
                }
                else
                {
                    if (actionStatusText != null) actionStatusText.text = "Pilih salah satu kandidat terlebih dahulu dari daftar di sebelah kiri!";
                    return;
                }
            }

            EnsureSessionActiveForSelection(selectedCandidateId);

            var readyOp = controller.MarkReadyToRecommend();
            if (!readyOp.Success)
            {
                if (actionStatusText != null) actionStatusText.text = "Gagal mempersiapkan rekomendasi: " + readyOp.Error;
                Debug.LogWarning("[CandidateSelectionView] MarkReadyToRecommend: " + readyOp.Error);
                return;
            }

            var recOp = controller.Recommend(selectedCandidateId);
            if (!recOp.Success)
            {
                if (actionStatusText != null) actionStatusText.text = "Gagal merekomendasikan: " + recOp.Error;
                Debug.LogWarning("[CandidateSelectionView] Rekomendasi gagal: " + recOp.Error);
                return;
            }

            if (actionStatusText != null)
            {
                actionStatusText.text = "Rekomendasi berhasil dikirim! Silakan lanjut ke klien berikutnya.";
            }

            recommendButton.interactable = false;
            declineButton.interactable = false;

            if (OnRecommended != null) OnRecommended(selectedCandidateId);
        }

        private void OnDeclineClicked()
        {
            if (controller == null)
            {
                if (actionStatusText != null) actionStatusText.text = "Sesi controller belum siap.";
                return;
            }

            if (controller.CurrentSession == null)
            {
                var startOp = controller.StartSession(currentClientId);
                if (!startOp.Success)
                {
                    if (actionStatusText != null) actionStatusText.text = "Gagal memulai sesi: " + startOp.Error;
                    return;
                }
            }

            if (controller.CurrentSession.state == SessionState.Completed)
            {
                if (actionStatusText != null) actionStatusText.text = "Sesi klien ini sudah selesai. Silakan lanjut ke klien berikutnya.";
                recommendButton.interactable = false;
                declineButton.interactable = false;
                return;
            }

            bool optIn = optInToggle != null && optInToggle.isOn;

            var decOp = controller.DeclineMatch(optIn);
            if (!decOp.Success)
            {
                if (actionStatusText != null) actionStatusText.text = "Gagal menolak klien: " + decOp.Error;
                Debug.LogWarning("[CandidateSelectionView] Penolakan gagal: " + decOp.Error);
                return;
            }

            if (actionStatusText != null)
            {
                actionStatusText.text = optIn
                    ? "Klien ditolak dan didaftarkan ke database (Opt-In). Silakan lanjut ke klien berikutnya."
                    : "Klien ditolak (tanpa rekomendasi). Silakan lanjut ke klien berikutnya.";
            }

            recommendButton.interactable = false;
            declineButton.interactable = false;

            if (OnDeclined != null) OnDeclined(optIn);
        }
    }
}
