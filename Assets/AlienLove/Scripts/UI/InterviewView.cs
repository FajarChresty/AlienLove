using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class InterviewView : MonoBehaviour
    {
        private MatchmakingController controller;
        private string currentClientId;
        private CharacterRecord currentClient;

        private Image clientAvatarImg;
        private Image clientAvatarFrame;
        private Text clientSpeakerNameText;
        private Text questionQuotaText;
        private Text playerQuestionText;
        private Text dialogueAnswerText;
        private Text repeatNoticeText;

        private Transform questionsContainer;
        private readonly List<GameObject> activeTopicButtons = new List<GameObject>();

        private Transform historyContainer;

        private bool isInitialized = false;
        public event Action OnInterviewUpdated;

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
            vlg.padding = new RectOffset(16, 16, 14, 14);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject dialogBox = new GameObject("DialogBox", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            dialogBox.transform.SetParent(transform, false);
            Image dbImg = dialogBox.GetComponent<Image>();
            dbImg.sprite = UIStyleHelper.WhiteSprite;
            dbImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            dbImg.raycastTarget = false;

            LayoutElement dbLe = dialogBox.AddComponent<LayoutElement>();
            dbLe.minHeight = 160;
            dbLe.preferredHeight = 175;
            dbLe.flexibleHeight = 0;

            HorizontalLayoutGroup dbHlg = dialogBox.GetComponent<HorizontalLayoutGroup>();
            dbHlg.padding = new RectOffset(16, 16, 14, 14);
            dbHlg.spacing = 16;
            dbHlg.childControlWidth = true;
            dbHlg.childControlHeight = true;
            dbHlg.childForceExpandWidth = false;
            dbHlg.childForceExpandHeight = false;

            GameObject portraitCol = new GameObject("PortraitCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            portraitCol.transform.SetParent(dialogBox.transform, false);
            LayoutElement pcLe = portraitCol.AddComponent<LayoutElement>();
            pcLe.minWidth = 84;
            pcLe.preferredWidth = 84;
            pcLe.flexibleWidth = 0;

            VerticalLayoutGroup pcVlg = portraitCol.GetComponent<VerticalLayoutGroup>();
            pcVlg.childControlWidth = true;
            pcVlg.childControlHeight = true;
            pcVlg.childForceExpandWidth = false;
            pcVlg.childForceExpandHeight = false;

            GameObject avatarBox = new GameObject("AvatarBox", typeof(RectTransform), typeof(Image));
            avatarBox.transform.SetParent(portraitCol.transform, false);
            LayoutElement abLe = avatarBox.AddComponent<LayoutElement>();
            abLe.minWidth = 84;
            abLe.preferredWidth = 84;
            abLe.minHeight = 84;
            abLe.preferredHeight = 84;
            abLe.flexibleWidth = 0;
            abLe.flexibleHeight = 0;

            clientAvatarFrame = avatarBox.GetComponent<Image>();
            clientAvatarFrame.sprite = UIStyleHelper.WhiteSprite;
            clientAvatarFrame.raycastTarget = false;

            GameObject avImgObj = new GameObject("Avatar", typeof(RectTransform), typeof(Image));
            avImgObj.transform.SetParent(avatarBox.transform, false);
            RectTransform avRt = avImgObj.GetComponent<RectTransform>();
            avRt.anchorMin = Vector2.zero;
            avRt.anchorMax = Vector2.one;
            avRt.offsetMin = new Vector2(3, 3);
            avRt.offsetMax = new Vector2(-3, -3);

            clientAvatarImg = avImgObj.GetComponent<Image>();
            clientAvatarImg.preserveAspect = true;
            clientAvatarImg.raycastTarget = false;

            GameObject contentCol = new GameObject("ContentCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contentCol.transform.SetParent(dialogBox.transform, false);
            LayoutElement ccLe = contentCol.AddComponent<LayoutElement>();
            ccLe.flexibleWidth = 1;

            VerticalLayoutGroup ccVlg = contentCol.GetComponent<VerticalLayoutGroup>();
            ccVlg.spacing = 6;
            ccVlg.childControlWidth = true;
            ccVlg.childControlHeight = true;
            ccVlg.childForceExpandWidth = true;
            ccVlg.childForceExpandHeight = false;

            clientSpeakerNameText = UIStyleHelper.CreateText(contentCol.transform, "SpeakerName", "Klien", 15, Color.white, FontStyle.Bold);
            clientSpeakerNameText.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            playerQuestionText = UIStyleHelper.CreateText(contentCol.transform, "PlayerQuestionText",
                "Pertanyaan Anda: (Belum ada pertanyaan diajukan. Silakan klik salah satu topik di bawah)", 13, new Color(0.45f, 0.75f, 1f), FontStyle.Italic);
            playerQuestionText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;

            GameObject div = new GameObject("Div", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(contentCol.transform, false);
            Image divImg = div.GetComponent<Image>();
            divImg.sprite = UIStyleHelper.WhiteSprite;
            divImg.color = new Color(0.2f, 0.25f, 0.35f, 0.6f);
            divImg.raycastTarget = false;
            LayoutElement divLe = div.GetComponent<LayoutElement>();
            divLe.minHeight = 1;
            divLe.preferredHeight = 1;
            divLe.flexibleHeight = 0;

            dialogueAnswerText = UIStyleHelper.CreateText(contentCol.transform, "AnswerText",
                "Jawaban Klien: (Klien sedang menunggu pertanyaan dari Anda...)", 13, UIStyleHelper.ColorTextPrimary);
            dialogueAnswerText.lineSpacing = 1.25f;
            LayoutElement datLe = dialogueAnswerText.gameObject.AddComponent<LayoutElement>();
            datLe.minHeight = 44;
            datLe.flexibleHeight = 1;

            repeatNoticeText = UIStyleHelper.CreateText(contentCol.transform, "RepeatNotice",
                "[Catatan: Pertanyaan ini sudah pernah diajukan sebelumnya]", 11, UIStyleHelper.ColorTextMuted);
            repeatNoticeText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16;
            repeatNoticeText.gameObject.SetActive(false);
            repeatNoticeText.gameObject.SetActive(false);

            GameObject splitRow = new GameObject("SplitRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            splitRow.transform.SetParent(transform, false);
            LayoutElement sprLe = splitRow.AddComponent<LayoutElement>();
            sprLe.flexibleHeight = 1;
            sprLe.minHeight = 320;

            HorizontalLayoutGroup spHlg = splitRow.GetComponent<HorizontalLayoutGroup>();
            spHlg.spacing = 16;
            spHlg.childControlWidth = true;
            spHlg.childControlHeight = true;
            spHlg.childForceExpandWidth = true;
            spHlg.childForceExpandHeight = true;

            GameObject leftCol = new GameObject("QuestionsCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            leftCol.transform.SetParent(splitRow.transform, false);
            Image lcImg = leftCol.GetComponent<Image>();
            lcImg.sprite = UIStyleHelper.WhiteSprite;
            lcImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            lcImg.raycastTarget = false;

            LayoutElement lcLe = leftCol.AddComponent<LayoutElement>();
            lcLe.flexibleWidth = 1;

            VerticalLayoutGroup lcVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            lcVlg.padding = new RectOffset(14, 14, 12, 12);
            lcVlg.spacing = 8;
            lcVlg.childControlWidth = true;
            lcVlg.childControlHeight = true;
            lcVlg.childForceExpandWidth = true;
            lcVlg.childForceExpandHeight = false;

            var qHeaderRow = new GameObject("QHeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            qHeaderRow.transform.SetParent(leftCol.transform, false);
            var qhrLe = qHeaderRow.AddComponent<LayoutElement>();
            qhrLe.preferredHeight = 22;
            qhrLe.minHeight = 22;
            var qhrHlg = qHeaderRow.GetComponent<HorizontalLayoutGroup>();
            qhrHlg.childControlWidth = true;
            qhrHlg.childControlHeight = true;
            qhrHlg.childForceExpandWidth = false;

            var qh = UIStyleHelper.CreateText(qHeaderRow.transform, "QHeader", "Pilih Pertanyaan Wawancara:", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            qh.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            questionQuotaText = UIStyleHelper.CreateText(qHeaderRow.transform, "QuotaText", "Kuota: 3 / 3", 12, UIStyleHelper.ColorSuccess, FontStyle.Bold, TextAnchor.MiddleRight);
            questionQuotaText.gameObject.AddComponent<LayoutElement>().minWidth = 220;

            RectTransform questionsContent;
            ScrollRect questionsSr = UIStyleHelper.CreateScrollView(leftCol.transform, "QuestionsScrollView", out questionsContent);
            LayoutElement qSrLe = questionsSr.gameObject.AddComponent<LayoutElement>();
            qSrLe.minHeight = 240;
            qSrLe.flexibleHeight = 1;
            questionsContainer = questionsContent;

            GameObject rightCol = new GameObject("HistoryCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            rightCol.transform.SetParent(splitRow.transform, false);
            Image rcImg = rightCol.GetComponent<Image>();
            rcImg.sprite = UIStyleHelper.WhiteSprite;
            rcImg.color = new Color(0.08f, 0.11f, 0.17f, 0.95f);
            rcImg.raycastTarget = false;

            LayoutElement rcLe = rightCol.AddComponent<LayoutElement>();
            rcLe.preferredWidth = 440;
            rcLe.minWidth = 360;

            VerticalLayoutGroup rcVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rcVlg.padding = new RectOffset(14, 14, 12, 12);
            rcVlg.spacing = 8;
            rcVlg.childControlWidth = true;
            rcVlg.childControlHeight = true;
            rcVlg.childForceExpandWidth = true;
            rcVlg.childForceExpandHeight = false;

            var hh = UIStyleHelper.CreateText(rightCol.transform, "HHeader", "Riwayat Tanya-Jawab Sesi Ini:", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            hh.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;

            RectTransform historyContent;
            ScrollRect histSr = UIStyleHelper.CreateScrollView(rightCol.transform, "HistoryScrollView", out historyContent);
            LayoutElement hSrLe = histSr.gameObject.AddComponent<LayoutElement>();
            hSrLe.minHeight = 240;
            hSrLe.flexibleHeight = 1;
            historyContainer = historyContent;
        }

        public void Bind(MatchmakingController matchController, string clientId, CharacterRecord clientRecord)
        {
            Initialize();
            controller = matchController;
            currentClientId = clientId;
            currentClient = clientRecord;

            if (currentClient != null)
            {
                var avatarService = AlienAvatarService.Instance;
                var race = avatarService.GetRace(currentClient.originId, currentClient.characterId);
                Color raceColor = avatarService.GetRaceColor(race);

                clientAvatarImg.sprite = avatarService.GetPortraitForCharacter(currentClient.originId, currentClient.characterId, currentClient.appearance);
                clientAvatarFrame.color = raceColor;
                clientSpeakerNameText.text = currentClient.displayName + " (" + avatarService.GetRaceLabel(race) + ")";
            }

            playerQuestionText.text = "Pertanyaan Anda: (Belum ada pertanyaan diajukan. Silakan klik salah satu topik di bawah)";
            dialogueAnswerText.text = "Jawaban Klien: (Klien sedang menunggu pertanyaan dari Anda...)";
            repeatNoticeText.gameObject.SetActive(false);

            RefreshTopics();
        }

        public void RefreshTopics()
        {
            if (controller == null || string.IsNullOrEmpty(currentClientId)) return;

            for (int i = 0; i < activeTopicButtons.Count; i++)
            {
                if (activeTopicButtons[i] != null) Destroy(activeTopicButtons[i]);
            }
            activeTopicButtons.Clear();

            var topics = controller.GetInterviewTopics(currentClientId);
            UpdateQuotaDisplay();

            bool hasQuota = controller.CanAskMoreQuestions;
            if (!hasQuota)
            {
                var exhaustedNotice = UIStyleHelper.CreateText(questionsContainer, "QuotaExhausted",
                    "Kuota pertanyaan sesi ini habis karena batas stamina! Makanlah di Kafe untuk memulihkan stamina.",
                    12, UIStyleHelper.ColorDanger, FontStyle.Bold);
                activeTopicButtons.Add(exhaustedNotice.gameObject);
            }

            if (topics == null || topics.Count == 0)
            {
                var empty = UIStyleHelper.CreateText(questionsContainer, "Empty", "(Tidak ada pertanyaan yang tersedia saat ini)", 12, UIStyleHelper.ColorTextMuted);
                activeTopicButtons.Add(empty.gameObject);
                return;
            }

            foreach (var topic in topics)
            {
                string topicId = topic.topicId;
                string qText = topic.question;
                bool asked = topic.alreadyAsked;

                string buttonLabel = (asked ? "[Sudah Diajukan]  " : "[Tanya]  ") + qText;
                Color btnColor = !hasQuota
                    ? new Color(0.14f, 0.14f, 0.18f)
                    : (asked ? new Color(0.18f, 0.22f, 0.30f) : UIStyleHelper.ColorPrimary);

                Button btn = UIStyleHelper.CreateButton(questionsContainer, "Topic_" + topicId, buttonLabel, btnColor, () =>
                {
                    OnTopicClicked(topicId, qText);
                });
                btn.interactable = hasQuota;

                LayoutElement ble = btn.GetComponent<LayoutElement>();
                ble.minHeight = 44;
                ble.preferredHeight = 48;

                activeTopicButtons.Add(btn.gameObject);
            }
        }

        private void UpdateQuotaDisplay()
        {
            if (questionQuotaText == null || controller == null) return;

            int maxQ = controller.MaxInterviewQuestions;
            if (maxQ < 0)
            {
                questionQuotaText.text = "Kuota: Tidak Terbatas";
                questionQuotaText.color = UIStyleHelper.ColorSuccess;
                return;
            }

            int remQ = controller.RemainingInterviewQuestions;
            string staminaLabel = GameEconomyManager.HasInstance && GameEconomyManager.Instance != null
                ? GameEconomyManager.Instance.GetStaminaStatusLabel()
                : "Normal";

            questionQuotaText.text = string.Format("Kuota: {0}/{1} | {2}", remQ, maxQ, staminaLabel);
            questionQuotaText.color = remQ == 0 ? UIStyleHelper.ColorDanger : (remQ == 1 ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorSuccess);
        }

        private void OnTopicClicked(string topicId, string questionText)
        {
            if (controller == null || string.IsNullOrEmpty(currentClientId)) return;

            if (controller.CurrentSession != null && controller.CurrentSession.state != SessionState.Interviewing)
            {
                controller.BeginInterview();
            }

            InterviewResponse response;
            var op = controller.Ask(currentClientId, topicId, out response);
            if (!op.Success)
            {
                dialogueAnswerText.text = "Gagal mengajukan pertanyaan: " + op.Error;
                return;
            }

            playerQuestionText.text = "Pertanyaan Anda: \"" + questionText + "\"";
            dialogueAnswerText.text = currentClient.displayName + " menjawab: \"" + response.text + "\"";

            repeatNoticeText.gameObject.SetActive(response.wasRepeat);

            AddHistoryItem(questionText, response.text, response.wasRepeat);

            RefreshTopics();

            if (OnInterviewUpdated != null) OnInterviewUpdated();
        }

        private void AddHistoryItem(string question, string answer, bool isRepeat)
        {
            if (historyContainer == null) return;

            GameObject item = new GameObject("HistoryItem", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            item.transform.SetParent(historyContainer, false);

            Image img = item.GetComponent<Image>();
            img.sprite = UIStyleHelper.WhiteSprite;
            img.color = new Color(0.12f, 0.16f, 0.24f, 0.85f);
            img.raycastTarget = false;

            VerticalLayoutGroup vlg = item.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 6, 6);
            vlg.spacing = 3;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            LayoutElement le = item.AddComponent<LayoutElement>();
            le.minHeight = 46;
            le.preferredHeight = 52;

            var qText = UIStyleHelper.CreateText(item.transform, "HQ", "Anda: \"" + question + "\"" + (isRepeat ? " (Ulang)" : ""), 11, new Color(0.45f, 0.75f, 1f));
            qText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            var aText = UIStyleHelper.CreateText(item.transform, "HA", currentClient.displayName + ": \"" + answer + "\"", 11, Color.white);
            aText.gameObject.AddComponent<LayoutElement>().preferredHeight = 24;
        }
    }
}
