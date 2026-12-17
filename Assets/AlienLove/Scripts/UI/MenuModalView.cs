using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class MenuModalView : MonoBehaviour
    {
        private GameObject modalRoot;
        private Image mcPhotoImage;
        private Text agentNameText;
        private Text rankText;
        private Text bureauText;
        private Text repText;
        private Text mcInfoText;
        private Text feedbackNoticeText;
        private Text audioStatusText;
        private Button muteToggleBtn;

        public event Action OnResumeRequested;
        public event Action OnSaveRequested;
        public event Action OnLoadRequested;
        public event Action OnTitleRequested;

        public void Initialize()
        {
            if (modalRoot != null) return;
            BuildUI();
        }

        private void BuildUI()
        {
            modalRoot = gameObject;

            Image overlayImg = modalRoot.GetComponent<Image>();
            if (overlayImg == null) overlayImg = modalRoot.AddComponent<Image>();
            overlayImg.sprite = UIStyleHelper.WhiteSprite;
            overlayImg.color = new Color(0.04f, 0.06f, 0.10f, 0.88f);

            GameObject windowObj = new GameObject("MenuWindow", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            windowObj.transform.SetParent(modalRoot.transform, false);

            RectTransform wrt = windowObj.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.5f, 0.5f);
            wrt.anchorMax = new Vector2(0.5f, 0.5f);
            wrt.pivot = new Vector2(0.5f, 0.5f);
            wrt.sizeDelta = new Vector2(960, 600);

            Image winImg = windowObj.GetComponent<Image>();
            winImg.sprite = UIStyleHelper.WhiteSprite;
            winImg.color = new Color(0.09f, 0.12f, 0.18f, 0.98f);

            VerticalLayoutGroup winVlg = windowObj.GetComponent<VerticalLayoutGroup>();
            winVlg.padding = new RectOffset(24, 24, 20, 20);
            winVlg.spacing = 14;
            winVlg.childControlWidth = true;
            winVlg.childControlHeight = true;
            winVlg.childForceExpandWidth = true;
            winVlg.childForceExpandHeight = false;

            GameObject headRow = new GameObject("HeadRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            headRow.transform.SetParent(windowObj.transform, false);
            LayoutElement hrLe = headRow.AddComponent<LayoutElement>();
            hrLe.preferredHeight = 44;

            HorizontalLayoutGroup hHlg = headRow.GetComponent<HorizontalLayoutGroup>();
            hHlg.childControlWidth = true;
            hHlg.childControlHeight = true;

            var title = UIStyleHelper.CreateText(headRow.transform, "MenuTitle", "Menu Agensi", 24, Color.white, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            Button closeBtn = UIStyleHelper.CreateButton(headRow.transform, "CloseBtn", "Tutup Menu", new Color(0.35f, 0.15f, 0.2f), () =>
            {
                Hide();
                if (OnResumeRequested != null) OnResumeRequested();
            });
            LayoutElement cLe = closeBtn.GetComponent<LayoutElement>();
            cLe.minWidth = 130;
            cLe.preferredWidth = 140;

            GameObject bodyRow = new GameObject("BodyRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bodyRow.transform.SetParent(windowObj.transform, false);
            LayoutElement bLe = bodyRow.AddComponent<LayoutElement>();
            bLe.minHeight = 460;
            bLe.flexibleHeight = 1;

            HorizontalLayoutGroup bHlg = bodyRow.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 24;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;

            GameObject leftCol = new GameObject("ButtonsCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
            leftCol.transform.SetParent(bodyRow.transform, false);
            LayoutElement lcLe = leftCol.AddComponent<LayoutElement>();
            lcLe.preferredWidth = 260;
            lcLe.minWidth = 240;

            VerticalLayoutGroup lcVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            lcVlg.padding = new RectOffset(10, 10, 14, 14);
            lcVlg.spacing = 12;
            lcVlg.childControlWidth = true;
            lcVlg.childControlHeight = true;
            lcVlg.childForceExpandWidth = true;
            lcVlg.childForceExpandHeight = false;

            CreateMenuButton(leftCol.transform, "SaveBtn", "Simpan Sesi (Save)", new Color(0.18f, 0.32f, 0.50f), () =>
            {
                if (OnSaveRequested != null) OnSaveRequested();
                else ShowFeedback("Data sesi berhasil disimpan!");
            });

            CreateMenuButton(leftCol.transform, "LoadBtn", "Muat Sesi (Load)", new Color(0.18f, 0.32f, 0.50f), () =>
            {
                if (OnLoadRequested != null) OnLoadRequested();
                else ShowFeedback("Data sesi dimuat kembali.");
            });

            CreateMenuButton(leftCol.transform, "SettingBtn", "Pengaturan Audio", new Color(0.18f, 0.32f, 0.50f), () =>
            {
                RefreshAudioStatus();
                ShowFeedback("Gunakan kontrol Lo-Fi BGM & SFX di bawah.");
            });

            var audioBox = UIStyleHelper.CreatePanel(leftCol.transform, "AudioControlBox", new Color(0.06f, 0.09f, 0.14f, 0.95f), new RectOffset(8, 8, 6, 6));
            var abLe = audioBox.AddComponent<LayoutElement>();
            abLe.minHeight = 96;
            abLe.preferredHeight = 104;
            audioBox.GetComponent<VerticalLayoutGroup>().spacing = 4;

            audioStatusText = UIStyleHelper.CreateText(audioBox.transform, "AudioStatus", "BGM: 55%  |  SFX: 80%", 11, UIStyleHelper.ColorTextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);
            audioStatusText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;

            var volRow = new GameObject("VolRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            volRow.transform.SetParent(audioBox.transform, false);
            var vrHlg = volRow.GetComponent<HorizontalLayoutGroup>();
            vrHlg.spacing = 4;
            vrHlg.childControlWidth = true;
            vrHlg.childControlHeight = true;
            vrHlg.childForceExpandWidth = true;
            volRow.AddComponent<LayoutElement>().preferredHeight = 30;

            UIStyleHelper.CreateButton(volRow.transform, "BgmDown", "BGM -", new Color(0.20f, 0.25f, 0.34f), () =>
            {
                var am = AlienLove.Matchmaking.AudioManager.Instance;
                am.SetBgmVolume(am.BgmVolume - 0.1f);
                RefreshAudioStatus();
            });
            UIStyleHelper.CreateButton(volRow.transform, "BgmUp", "BGM +", new Color(0.20f, 0.25f, 0.34f), () =>
            {
                var am = AlienLove.Matchmaking.AudioManager.Instance;
                am.SetBgmVolume(am.BgmVolume + 0.1f);
                RefreshAudioStatus();
            });
            UIStyleHelper.CreateButton(volRow.transform, "SfxDown", "SFX -", new Color(0.20f, 0.25f, 0.34f), () =>
            {
                var am = AlienLove.Matchmaking.AudioManager.Instance;
                am.SetSfxVolume(am.SfxVolume - 0.1f);
                RefreshAudioStatus();
            });
            UIStyleHelper.CreateButton(volRow.transform, "SfxUp", "SFX +", new Color(0.20f, 0.25f, 0.34f), () =>
            {
                var am = AlienLove.Matchmaking.AudioManager.Instance;
                am.SetSfxVolume(am.SfxVolume + 0.1f);
                RefreshAudioStatus();
            });

            muteToggleBtn = UIStyleHelper.CreateButton(audioBox.transform, "MuteBtn", "Mute: OFF", new Color(0.24f, 0.28f, 0.38f), () =>
            {
                var am = AlienLove.Matchmaking.AudioManager.Instance;
                am.SetMuted(!am.IsMuted);
                RefreshAudioStatus();
            });
            muteToggleBtn.GetComponent<LayoutElement>().preferredHeight = 28;

            CreateMenuButton(leftCol.transform, "TitleBtn", "Layar Judul (Title Screen)", new Color(0.35f, 0.22f, 0.28f), () =>
            {
                if (OnTitleRequested != null)
                {
                    Hide();
                    OnTitleRequested();
                }
                else if (Application.CanStreamedLevelBeLoaded("TitleScreen"))
                {
                    Hide();
                    GameLaunchContext.ShouldLoadSavedGame = false;
                    GameLaunchContext.HasEnteredFromTitleScreen = false;
                    SceneManager.LoadScene("TitleScreen");
                }
                else
                {
                    ShowFeedback("Scene 'TitleScreen' belum terdaftar di Build Settings.", false);
                }
            });

            CreateMenuButton(leftCol.transform, "ResumeBtn", "Kembali ke Meja Kerja", UIStyleHelper.ColorPrimary, () =>
            {
                Hide();
                if (OnResumeRequested != null) OnResumeRequested();
            });

            feedbackNoticeText = UIStyleHelper.CreateText(leftCol.transform, "FeedbackNotice", "", 12, UIStyleHelper.ColorSuccess, FontStyle.Italic, TextAnchor.MiddleCenter);
            feedbackNoticeText.gameObject.AddComponent<LayoutElement>().preferredHeight = 30;

            GameObject rightCol = new GameObject("McProfileCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            rightCol.transform.SetParent(bodyRow.transform, false);
            Image rcImg = rightCol.GetComponent<Image>();
            rcImg.sprite = UIStyleHelper.WhiteSprite;
            rcImg.color = new Color(0.06f, 0.08f, 0.13f, 0.95f);

            LayoutElement rcLe = rightCol.AddComponent<LayoutElement>();
            rcLe.flexibleWidth = 1;

            VerticalLayoutGroup rcVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rcVlg.padding = new RectOffset(20, 20, 16, 16);
            rcVlg.spacing = 14;
            rcVlg.childControlWidth = true;
            rcVlg.childControlHeight = true;
            rcVlg.childForceExpandWidth = true;
            rcVlg.childForceExpandHeight = false;

            var mcHeader = UIStyleHelper.CreateText(rightCol.transform, "McHeader", "PROFIL MC (AGEN MAK COMBLANG)", 16, new Color(0.95f, 0.8f, 0.3f), FontStyle.Bold);
            mcHeader.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            GameObject mcProfileRow = new GameObject("ProfileRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            mcProfileRow.transform.SetParent(rightCol.transform, false);
            LayoutElement mprLe = mcProfileRow.AddComponent<LayoutElement>();
            mprLe.preferredHeight = 150;
            mprLe.minHeight = 150;

            HorizontalLayoutGroup mpHlg = mcProfileRow.GetComponent<HorizontalLayoutGroup>();
            mpHlg.spacing = 16;
            mpHlg.childControlWidth = true;
            mpHlg.childControlHeight = true;
            mpHlg.childForceExpandWidth = false;

            GameObject photoBox = new GameObject("PhotoBox", typeof(RectTransform), typeof(Image));
            photoBox.transform.SetParent(mcProfileRow.transform, false);
            LayoutElement pLe = photoBox.AddComponent<LayoutElement>();
            pLe.minWidth = 140;
            pLe.preferredWidth = 140;
            pLe.minHeight = 140;
            pLe.preferredHeight = 140;
            Image pFrame = photoBox.GetComponent<Image>();
            pFrame.sprite = UIStyleHelper.WhiteSprite;
            pFrame.color = new Color(0.9f, 0.75f, 0.25f);

            GameObject photoImgObj = new GameObject("Photo", typeof(RectTransform), typeof(Image));
            photoImgObj.transform.SetParent(photoBox.transform, false);
            UIStyleHelper.SetRectFull(photoImgObj.GetComponent<RectTransform>());
            mcPhotoImage = photoImgObj.GetComponent<Image>();
            mcPhotoImage.sprite = AlienAvatarService.Instance.GetMcPortrait();

            GameObject quickInfoCol = new GameObject("QuickInfo", typeof(RectTransform), typeof(VerticalLayoutGroup));
            quickInfoCol.transform.SetParent(mcProfileRow.transform, false);
            LayoutElement qiLe = quickInfoCol.AddComponent<LayoutElement>();
            qiLe.flexibleWidth = 1;

            VerticalLayoutGroup qiVlg = quickInfoCol.GetComponent<VerticalLayoutGroup>();
            qiVlg.spacing = 6;
            qiVlg.childControlWidth = true;
            qiVlg.childControlHeight = false;

            agentNameText = UIStyleHelper.CreateText(quickInfoCol.transform, "AgentName", "Agen Mak Comblang", 18, Color.white, FontStyle.Bold);
            agentNameText.gameObject.AddComponent<LayoutElement>().preferredHeight = 24;

            rankText = UIStyleHelper.CreateText(quickInfoCol.transform, "Rank", "Pangkat: Agen Pemula", 12, new Color(0.9f, 0.75f, 0.25f), FontStyle.Bold);
            rankText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            bureauText = UIStyleHelper.CreateText(quickInfoCol.transform, "Bureau", "Biro: Alien Love Matchmaking Agency", 12, UIStyleHelper.ColorTextSecondary);
            bureauText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            repText = UIStyleHelper.CreateText(quickInfoCol.transform, "Rep", "Reputasi: Belum Ada Data (0/0 Kasus)", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            repText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            GameObject detailInfoBox = new GameObject("DetailInfoBox", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            detailInfoBox.transform.SetParent(rightCol.transform, false);
            Image dibImg = detailInfoBox.GetComponent<Image>();
            dibImg.sprite = UIStyleHelper.WhiteSprite;
            dibImg.color = new Color(0.04f, 0.05f, 0.08f, 0.9f);

            LayoutElement dibLe = detailInfoBox.AddComponent<LayoutElement>();
            dibLe.minHeight = 160;
            dibLe.preferredHeight = 180;
            dibLe.flexibleHeight = 1;

            VerticalLayoutGroup dibVlg = detailInfoBox.GetComponent<VerticalLayoutGroup>();
            dibVlg.padding = new RectOffset(14, 14, 12, 12);
            dibVlg.spacing = 6;
            dibVlg.childControlWidth = true;
            dibVlg.childControlHeight = false;

            var dibTitle = UIStyleHelper.CreateText(detailInfoBox.transform, "DTitle", "Catatan & Deskripsi Tugas:", 12, UIStyleHelper.ColorTextSecondary, FontStyle.Bold);
            dibTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;

            mcInfoText = UIStyleHelper.CreateText(detailInfoBox.transform, "DetailBody",
                "Bertanggung jawab mencari pasangan ideal bagi para alien dari berbagai ras galaksi (Aquaris, Pyros, dan Verdant).\n\n" +
                "Kunci Sukses:\n" +
                "• Periksa kesesuaian 15 Dimensi Trait antara Klien dan Kandidat.\n" +
                "• Waspadai Green Flags dan hindari Red Flags pasangan!\n" +
                "• Manfaatkan sesi wawancara untuk menguak kepribadian asli klien.", 12, UIStyleHelper.ColorTextPrimary);
            mcInfoText.lineSpacing = 1.25f;
            mcInfoText.gameObject.AddComponent<LayoutElement>().preferredHeight = 120;

            Hide();
        }

        private void CreateMenuButton(Transform parent, string name, string label, Color color, Action onClick)
        {
            Button btn = UIStyleHelper.CreateButton(parent, name, label, color, onClick);
            LayoutElement le = btn.GetComponent<LayoutElement>();
            le.minHeight = 44;
            le.preferredHeight = 48;
        }

        private void RefreshAudioStatus()
        {
            if (audioStatusText == null) return;
            var am = AlienLove.Matchmaking.AudioManager.Instance;
            audioStatusText.text = string.Format("Lo-Fi BGM: {0}%  |  SFX: {1}%",
                Mathf.RoundToInt(am.BgmVolume * 100f),
                Mathf.RoundToInt(am.SfxVolume * 100f));
            if (muteToggleBtn != null)
            {
                var lbl = muteToggleBtn.GetComponentInChildren<Text>();
                if (lbl != null) lbl.text = am.IsMuted ? "Mute: ON" : "Mute: OFF";
            }
        }

        public void ShowFeedback(string msg, bool isSuccess = true)
        {
            if (feedbackNoticeText != null)
            {
                feedbackNoticeText.text = msg;
                feedbackNoticeText.color = isSuccess ? UIStyleHelper.ColorSuccess : UIStyleHelper.ColorDanger;
            }
        }

        public void Show(string currentClientName = "", IReadOnlyList<CompletedCaseRecord> completedCases = null)
        {
            Initialize();
            modalRoot.SetActive(true);
            RefreshAudioStatus();
            RefreshMcProfile(completedCases);
            if (feedbackNoticeText != null) feedbackNoticeText.text = "";
            if (!string.IsNullOrEmpty(currentClientName) && mcInfoText != null)
            {
                mcInfoText.text =
                    string.Format("Sesi Aktif: Sedang melayani klien {0}.\n\n" +
                    "Kunci Sukses Mak Comblang:\n" +
                    "• Wawancarai klien untuk memverifikasi data yang tertera di CV.\n" +
                    "• Bandingkan 15 Trait dan pastikan Green Flags terpenuhi serta Red Flags dihindari.\n" +
                    "• Bila tidak ada yang cocok, gunakan opsi Tolak (Opt-In) demi kepuasan klien.", currentClientName);
            }
        }

        private void RefreshMcProfile(IReadOnlyList<CompletedCaseRecord> completedCases)
        {
            var eco = GameEconomyManager.HasInstance ? GameEconomyManager.Instance : null;

            int totalServed = 0;
            int successCount = 0;
            if (completedCases != null)
            {
                totalServed = completedCases.Count;
                for (int i = 0; i < completedCases.Count; i++)
                {
                    var c = completedCases[i];
                    if (c != null && !c.wasNoRecommendation &&
                        (c.category == MatchCategory.PerfectSuccess || c.category == MatchCategory.NormalSuccess))
                    {
                        successCount++;
                    }
                }
            }
            else if (eco != null)
            {
                totalServed = eco.ClientsServedThisWeek;
                successCount = eco.SuccessfulMatchesThisWeek;
            }

            float successRate = totalServed > 0 ? (successCount * 100f) / totalServed : 0f;

            if (agentNameText != null)
            {
                agentNameText.text = eco != null
                    ? string.Format("Agen Mak Comblang  •  Hari {0} (Minggu {1})", eco.CurrentDay, eco.CurrentWeek)
                    : "Agen Mak Comblang";
            }

            if (rankText != null)
            {
                string rankTitle;
                if (totalServed == 0) rankTitle = "Agen Pemula (Belum Ada Kasus)";
                else if (successRate >= 80f && totalServed >= 5) rankTitle = "Chief Intergalactic Cupid";
                else if (successRate >= 60f && totalServed >= 2) rankTitle = "Senior Matchmaker";
                else if (successRate >= 40f) rankTitle = "Agen Junior";
                else rankTitle = "Agen Dalam Evaluasi";
                rankText.text = "Pangkat: " + rankTitle;
            }

            if (bureauText != null)
            {
                bureauText.text = eco != null
                    ? string.Format("Biro: Alien Love Agency  •  Saldo: {0} cr (Total: +{1} cr)", eco.Credits, eco.TotalLifetimeEarnings)
                    : "Biro: Alien Love Matchmaking Agency";
            }

            if (repText != null)
            {
                if (totalServed == 0)
                {
                    repText.text = "Reputasi: Belum Ada Data (0/0 Kasus)";
                    repText.color = UIStyleHelper.ColorTextSecondary;
                }
                else
                {
                    string repLabel = successRate >= 80f ? "Sangat Baik"
                        : (successRate >= 60f ? "Baik"
                        : (successRate >= 40f ? "Cukup" : "Perlu Perbaikan"));
                    repText.text = string.Format("Reputasi: {0} ({1:0.0}% Berhasil • {2}/{3} Kasus)",
                        repLabel, successRate, successCount, totalServed);
                    repText.color = successRate >= 60f ? UIStyleHelper.ColorSuccess
                        : (successRate >= 40f ? UIStyleHelper.ColorWarning : UIStyleHelper.ColorDanger);
                }
            }
        }

        public void Hide()
        {
            if (modalRoot != null) modalRoot.SetActive(false);
        }
    }
}
