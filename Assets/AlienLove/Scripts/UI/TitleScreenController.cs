using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlienLove.Matchmaking;

namespace AlienLove.UI
{
    public class TitleScreenController : MonoBehaviour
    {
        [Header("Konfigurasi Scene")]
        [SerializeField] private string gameplaySceneName = "Scene";

        private Canvas rootCanvas;
        private Button newGameBtn;
        private Button continueBtn;
        private Text continueSubText;
        private Button settingsBtn;
        private Button quitBtn;
        private Text statusFeedbackText;

        private GameObject settingsModalObj;
        private Text masterVolText;
        private Text bgmVolText;
        private Text sfxVolText;
        private Button muteBtn;
        private Text settingsFeedbackText;

        private bool isInitialized = false;

        public bool IsSettingsOpen => settingsModalObj != null && settingsModalObj.activeSelf;
        public bool IsContinueInteractable => continueBtn != null && continueBtn.interactable;

        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                AudioManager.Instance.StartBgmForLocation(LocationType.Home);
            }
            RefreshSaveAvailability();
        }

        [ContextMenu("Bangun UI Title Screen")]
        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;
            BuildUI();
            RefreshSaveAvailability();
        }

        private void BuildUI()
        {
            rootCanvas = FindFirstObjectByType<Canvas>();
            if (rootCanvas == null)
            {
                var canvasObj = new GameObject("TitleScreen_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                rootCanvas = canvasObj.GetComponent<Canvas>();
                rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            rootCanvas.pixelPerfect = true;

            var cs = rootCanvas.GetComponent<CanvasScaler>();
            if (cs == null) cs = rootCanvas.gameObject.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;

            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var esObj = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));
                Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
                if (inputSystemModule != null) esObj.AddComponent(inputSystemModule);
                else esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            var oldRoot = rootCanvas.transform.Find("TitleScreenRoot");
            if (oldRoot != null)
            {
                if (Application.isPlaying) Destroy(oldRoot.gameObject);
                else DestroyImmediate(oldRoot.gameObject);
            }

            var root = new GameObject("TitleScreenRoot", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(rootCanvas.transform, false);
            UIStyleHelper.SetRectFull(root.GetComponent<RectTransform>());
            var rootImg = root.GetComponent<Image>();
            rootImg.sprite = UIStyleHelper.WhiteSprite;
            rootImg.color = new Color(0.04f, 0.06f, 0.10f, 1f);
            rootImg.raycastTarget = false;

            var centerCard = UIStyleHelper.CreatePanel(root.transform, "TitleMenuCard", new Color(0.08f, 0.11f, 0.17f, 0.98f), new RectOffset(28, 28, 24, 24));
            var ccRt = centerCard.GetComponent<RectTransform>();
            ccRt.anchorMin = new Vector2(0.5f, 0.5f);
            ccRt.anchorMax = new Vector2(0.5f, 0.5f);
            ccRt.pivot = new Vector2(0.5f, 0.5f);
            ccRt.sizeDelta = new Vector2(440, 470);

            var ccVlg = centerCard.GetComponent<VerticalLayoutGroup>();
            ccVlg.spacing = 10;
            ccVlg.childAlignment = TextAnchor.UpperCenter;
            ccVlg.childControlWidth = true;
            ccVlg.childForceExpandWidth = true;

            var demoBadge = UIStyleHelper.CreateBadge(centerCard.transform, "DEMO BUILD  •  7 HARI DI PLANET NERA", new Color(0.14f, 0.24f, 0.38f), UIStyleHelper.ColorBorderSelected);
            demoBadge.GetComponent<LayoutElement>().minHeight = 24;

            var titleTxt = UIStyleHelper.CreateText(centerCard.transform, "GameTitle", "ALIEN LOVE", 34, new Color(0.95f, 0.80f, 0.25f), FontStyle.Bold, TextAnchor.MiddleCenter);
            titleTxt.gameObject.AddComponent<LayoutElement>().minHeight = 42;

            var subTxt = UIStyleHelper.CreateText(centerCard.transform, "GameSubtitle",
                "Biro Mak Comblang Antargalaksi  •  Tahun 5351", 13, UIStyleHelper.ColorTextSecondary, FontStyle.Normal, TextAnchor.MiddleCenter);
            subTxt.gameObject.AddComponent<LayoutElement>().minHeight = 20;

            var divider = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            divider.transform.SetParent(centerCard.transform, false);
            var divImg = divider.GetComponent<Image>();
            divImg.sprite = UIStyleHelper.WhiteSprite;
            divImg.color = UIStyleHelper.ColorBorder;
            divider.AddComponent<LayoutElement>().minHeight = 2;

            newGameBtn = CreateMainMenuButton(centerCard.transform, "NewGameBtn", "Permainan Baru (New Game)", UIStyleHelper.ColorPrimary, OnNewGameClicked);

            continueBtn = CreateMainMenuButton(centerCard.transform, "ContinueBtn", "Lanjutkan (Continue / Load)", UIStyleHelper.ColorSuccess, OnContinueClicked);
            continueSubText = UIStyleHelper.CreateText(centerCard.transform, "ContinueSub", "Belum ada data simpanan", 11, UIStyleHelper.ColorTextMuted, FontStyle.Italic, TextAnchor.MiddleCenter);
            continueSubText.gameObject.AddComponent<LayoutElement>().minHeight = 16;

            settingsBtn = CreateMainMenuButton(centerCard.transform, "SettingsBtn", "Pengaturan (Settings)", new Color(0.20f, 0.26f, 0.36f), OpenSettings);
            quitBtn = CreateMainMenuButton(centerCard.transform, "QuitBtn", "Keluar (Quit)", new Color(0.45f, 0.16f, 0.22f), OnQuitClicked);

            statusFeedbackText = UIStyleHelper.CreateText(centerCard.transform, "StatusFeedback", "", 11, UIStyleHelper.ColorWarning, FontStyle.Italic, TextAnchor.MiddleCenter);
            statusFeedbackText.gameObject.AddComponent<LayoutElement>().minHeight = 18;

            BuildSettingsModal(rootCanvas.transform);
        }

        private Button CreateMainMenuButton(Transform parent, string name, string label, Color color, Action onClick)
        {
            var btn = UIStyleHelper.CreateButton(parent, name, label, color, onClick);
            var le = btn.GetComponent<LayoutElement>();
            le.minHeight = 40;
            le.preferredHeight = 42;
            var txt = btn.GetComponentInChildren<Text>();
            if (txt != null) txt.fontSize = 14;
            return btn;
        }

        private void BuildSettingsModal(Transform parent)
        {
            settingsModalObj = new GameObject("SettingsModal", typeof(RectTransform), typeof(Image));
            settingsModalObj.transform.SetParent(parent, false);
            UIStyleHelper.SetRectFull(settingsModalObj.GetComponent<RectTransform>());

            var overlayImg = settingsModalObj.GetComponent<Image>();
            overlayImg.sprite = UIStyleHelper.WhiteSprite;
            overlayImg.color = new Color(0.02f, 0.03f, 0.06f, 0.88f);
            overlayImg.raycastTarget = true;

            var card = new GameObject("SettingsCard", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            card.transform.SetParent(settingsModalObj.transform, false);
            var crt = card.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.pivot = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(520, 460);

            var cImg = card.GetComponent<Image>();
            cImg.sprite = UIStyleHelper.WhiteSprite;
            cImg.color = new Color(0.09f, 0.12f, 0.18f, 0.99f);

            var vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 22, 22);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var header = UIStyleHelper.CreateText(card.transform, "SettingsTitle", "PENGATURAN AUDIO & DATA", 18, UIStyleHelper.ColorPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 28;

            masterVolText = CreateVolumeRow(card.transform, "Master", "Volume Utama",
                () => AudioManager.Instance.SetMasterVolume(AudioManager.Instance.MasterVolume - 0.1f),
                () => AudioManager.Instance.SetMasterVolume(AudioManager.Instance.MasterVolume + 0.1f));

            bgmVolText = CreateVolumeRow(card.transform, "Bgm", "Volume Lo-Fi BGM",
                () => AudioManager.Instance.SetBgmVolume(AudioManager.Instance.BgmVolume - 0.1f),
                () => AudioManager.Instance.SetBgmVolume(AudioManager.Instance.BgmVolume + 0.1f));

            sfxVolText = CreateVolumeRow(card.transform, "Sfx", "Volume Efek Suara (SFX)",
                () => AudioManager.Instance.SetSfxVolume(AudioManager.Instance.SfxVolume - 0.1f),
                () => AudioManager.Instance.SetSfxVolume(AudioManager.Instance.SfxVolume + 0.1f));

            muteBtn = UIStyleHelper.CreateButton(card.transform, "MuteBtn", "Mute Audio: OFF", new Color(0.22f, 0.27f, 0.36f), () =>
            {
                var am = AudioManager.Instance;
                am.SetMuted(!am.IsMuted);
                RefreshAudioLabels();
            });
            muteBtn.GetComponent<LayoutElement>().minHeight = 40;

            var clearSaveBtn = UIStyleHelper.CreateButton(card.transform, "ClearSaveBtn", "Hapus Data Simpanan (Reset Save)", new Color(0.45f, 0.18f, 0.22f), () =>
            {
                GameSaveSystem.DeleteSaveFile();
                GameSaveSystem.DeletePlayerPrefsSave();
                RefreshSaveAvailability();
                if (settingsFeedbackText != null)
                {
                    settingsFeedbackText.text = "Data simpanan berhasil dihapus.";
                    settingsFeedbackText.color = UIStyleHelper.ColorWarning;
                }
            });
            clearSaveBtn.GetComponent<LayoutElement>().minHeight = 40;

            settingsFeedbackText = UIStyleHelper.CreateText(card.transform, "SettingsFeedback", "", 12, UIStyleHelper.ColorSuccess, FontStyle.Italic, TextAnchor.MiddleCenter);
            settingsFeedbackText.gameObject.AddComponent<LayoutElement>().minHeight = 20;

            var closeBtn = UIStyleHelper.CreateButton(card.transform, "CloseSettingsBtn", "Tutup Pengaturan", UIStyleHelper.ColorPrimary, CloseSettings);
            closeBtn.GetComponent<LayoutElement>().minHeight = 42;

            settingsModalObj.SetActive(false);
        }

        private Text CreateVolumeRow(Transform parent, string id, string label, Action onMinus, Action onPlus)
        {
            var row = UIStyleHelper.CreatePanel(parent, id + "Row", new Color(0.06f, 0.08f, 0.12f, 0.95f), new RectOffset(10, 10, 6, 6));
            DestroyImmediate(row.GetComponent<VerticalLayoutGroup>());
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 6, 6);
            hlg.spacing = 8;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            row.AddComponent<LayoutElement>().minHeight = 42;

            var valueTxt = UIStyleHelper.CreateText(row.transform, id + "Label", label + ": 100%", 13, UIStyleHelper.ColorTextPrimary, FontStyle.Bold);
            valueTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var minusBtn = UIStyleHelper.CreateButton(row.transform, id + "Minus", "-", new Color(0.20f, 0.25f, 0.34f), () =>
            {
                onMinus?.Invoke();
                RefreshAudioLabels();
            });
            minusBtn.GetComponent<LayoutElement>().minWidth = 44;

            var plusBtn = UIStyleHelper.CreateButton(row.transform, id + "Plus", "+", new Color(0.20f, 0.25f, 0.34f), () =>
            {
                onPlus?.Invoke();
                RefreshAudioLabels();
            });
            plusBtn.GetComponent<LayoutElement>().minWidth = 44;

            return valueTxt;
        }

        public void RefreshSaveAvailability()
        {
            GameSaveData save = GameSaveSystem.LoadFromFile() ?? GameSaveSystem.LoadFromPlayerPrefs();
            bool hasSave = save != null;

            if (continueBtn != null)
            {
                continueBtn.interactable = hasSave;
            }

            if (continueSubText != null)
            {
                if (hasSave)
                {
                    continueSubText.text = string.Format("Simpanan Tersedia: Hari {0}/7  •  Saldo {1} cr  •  {2} kasus",
                        save.currentDay, save.credits, save.completedCases != null ? save.completedCases.Count : 0);
                    continueSubText.color = UIStyleHelper.ColorSuccess;
                }
                else
                {
                    continueSubText.text = "Belum ada data simpanan tersimpan";
                    continueSubText.color = UIStyleHelper.ColorTextMuted;
                }
            }
        }

        private void RefreshAudioLabels()
        {
            var am = AudioManager.Instance;
            if (masterVolText != null)
                masterVolText.text = string.Format("Volume Utama: {0}%", Mathf.RoundToInt(am.MasterVolume * 100f));
            if (bgmVolText != null)
                bgmVolText.text = string.Format("Volume Lo-Fi BGM: {0}%", Mathf.RoundToInt(am.BgmVolume * 100f));
            if (sfxVolText != null)
                sfxVolText.text = string.Format("Volume Efek Suara (SFX): {0}%", Mathf.RoundToInt(am.SfxVolume * 100f));
            if (muteBtn != null)
            {
                var lbl = muteBtn.GetComponentInChildren<Text>();
                if (lbl != null) lbl.text = am.IsMuted ? "Mute Audio: ON" : "Mute Audio: OFF";
            }
        }

        public void OnNewGameClicked()
        {
            GameLaunchContext.HasEnteredFromTitleScreen = true;
            GameLaunchContext.ShouldLoadSavedGame = false;
            if (GameEconomyManager.HasInstance)
            {
                GameEconomyManager.Instance.RestartGame();
            }
            LoadGameplayScene();
        }

        public void OnContinueClicked()
        {
            if (!GameSaveSystem.HasSaveFile() && !GameSaveSystem.HasPlayerPrefsSave())
            {
                if (statusFeedbackText != null) statusFeedbackText.text = "Tidak ditemukan data simpanan!";
                return;
            }

            GameLaunchContext.HasEnteredFromTitleScreen = true;
            GameLaunchContext.ShouldLoadSavedGame = true;
            LoadGameplayScene();
        }

        public void OpenSettings()
        {
            if (settingsModalObj == null) return;
            settingsModalObj.SetActive(true);
            settingsModalObj.transform.SetAsLastSibling();
            if (settingsFeedbackText != null) settingsFeedbackText.text = "";
            RefreshAudioLabels();
        }

        public void CloseSettings()
        {
            if (settingsModalObj != null) settingsModalObj.SetActive(false);
        }

        public void OnQuitClicked()
        {
            if (statusFeedbackText != null) statusFeedbackText.text = "Menutup aplikasi...";
            Application.Quit();
        }

        private void LoadGameplayScene()
        {
            if (Application.CanStreamedLevelBeLoaded(gameplaySceneName))
            {
                SceneManager.LoadScene(gameplaySceneName);
            }
            else if (statusFeedbackText != null)
            {
                statusFeedbackText.text = string.Format("Scene '{0}' belum terdaftar di Build Settings.", gameplaySceneName);
            }
        }
    }
}
