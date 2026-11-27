using System;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    public enum SfxType
    {
        UiClick,
        MatchPerfect,
        MatchSuccess,
        MatchFailure,
        LawsuitPenalty,
        RentPaid,
        Purchase,
        NewsAlert
    }

    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;
        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<AudioManager>();
                    if (instance == null)
                    {
                        var go = new GameObject("AudioManager");
                        instance = go.AddComponent<AudioManager>();
                    }
                }
                return instance;
            }
        }

        private const string PrefMasterVol = "ALM_MasterVol";
        private const string PrefBgmVol = "ALM_BgmVol";
        private const string PrefSfxVol = "ALM_SfxVol";
        private const string PrefMuted = "ALM_Muted";

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Optional Custom Clips (Procedural Lo-Fi Fallback if Null)")]
        [SerializeField] private AudioClip officeLoFiBgm = null;
        [SerializeField] private AudioClip homeLoFiBgm = null;
        [SerializeField] private AudioClip downtownLoFiBgm = null;

        [Range(0f, 1f)] [SerializeField] private float masterVolume = 0.85f;
        [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.55f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.80f;
        [SerializeField] private bool isMuted = false;

        private AudioClip proceduralLoFiClip;
        private AudioClip sfxClickClip;
        private AudioClip sfxPerfectClip;
        private AudioClip sfxSuccessClip;
        private AudioClip sfxFailureClip;
        private AudioClip sfxLawsuitClip;
        private AudioClip sfxRentClip;
        private AudioClip sfxPurchaseClip;
        private AudioClip sfxNewsClip;

        public float MasterVolume => masterVolume;
        public float BgmVolume => bgmVolume;
        public float SfxVolume => sfxVolume;
        public bool IsMuted => isMuted;

        public event Action OnVolumeChanged;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);

            LoadSettings();
            EnsureAudioSources();
            EnsureProceduralClips();
            ApplyVolume();
        }

        private void Start()
        {
            StartBgmForLocation(LocationType.Office);
        }

        private void EnsureAudioSources()
        {
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        private void EnsureProceduralClips()
        {
            if (proceduralLoFiClip == null) proceduralLoFiClip = CreateLoFiAmbientLoop();
            if (sfxClickClip == null) sfxClickClip = CreateToneClip("SFX_Click", 680f, 520f, 0.055f, 0.25f);
            if (sfxSuccessClip == null) sfxSuccessClip = CreateChordArpClip("SFX_Success", new[] { 523.25f, 659.25f }, 0.22f, 0.32f);
            if (sfxPerfectClip == null) sfxPerfectClip = CreateChordArpClip("SFX_Perfect", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.36f, 0.36f);
            if (sfxFailureClip == null) sfxFailureClip = CreateToneClip("SFX_Failure", 310f, 210f, 0.22f, 0.28f);
            if (sfxLawsuitClip == null) sfxLawsuitClip = CreateToneClip("SFX_Lawsuit", 190f, 110f, 0.42f, 0.40f);
            if (sfxRentClip == null) sfxRentClip = CreateChordArpClip("SFX_Rent", new[] { 440f, 554.37f, 659.25f }, 0.28f, 0.30f);
            if (sfxPurchaseClip == null) sfxPurchaseClip = CreateToneClip("SFX_Purchase", 740f, 920f, 0.11f, 0.26f);
            if (sfxNewsClip == null) sfxNewsClip = CreateChordArpClip("SFX_News", new[] { 587.33f, 880f }, 0.18f, 0.26f);
        }

        public void StartBgmForLocation(LocationType location)
        {
            EnsureAudioSources();
            EnsureProceduralClips();

            AudioClip target = proceduralLoFiClip;
            float targetPitch = 1.0f;

            switch (location)
            {
                case LocationType.Office:
                    if (officeLoFiBgm != null) target = officeLoFiBgm;
                    targetPitch = 1.0f;
                    break;
                case LocationType.Home:
                    if (homeLoFiBgm != null) target = homeLoFiBgm;
                    targetPitch = 0.94f;
                    break;
                case LocationType.Downtown:
                    if (downtownLoFiBgm != null) target = downtownLoFiBgm;
                    targetPitch = 1.04f;
                    break;
            }

            bgmSource.pitch = targetPitch;
            if (bgmSource.clip != target || !bgmSource.isPlaying)
            {
                bgmSource.clip = target;
                if (Application.isPlaying) bgmSource.Play();
            }
            ApplyVolume();
        }

        public void PlaySfx(SfxType sfx)
        {
            EnsureAudioSources();
            EnsureProceduralClips();
            if (isMuted) return;

            AudioClip clip = GetClipForSfx(sfx);
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, Mathf.Clamp01(masterVolume * sfxVolume));
            }
        }

        public void PlayButtonClick() => PlaySfx(SfxType.UiClick);
        public void PlayMatchPerfect() => PlaySfx(SfxType.MatchPerfect);
        public void PlayMatchSuccess() => PlaySfx(SfxType.MatchSuccess);
        public void PlayMatchFailure() => PlaySfx(SfxType.MatchFailure);
        public void PlayLawsuitPenalty() => PlaySfx(SfxType.LawsuitPenalty);
        public void PlayRentPaid() => PlaySfx(SfxType.RentPaid);
        public void PlayPurchase() => PlaySfx(SfxType.Purchase);
        public void PlayNewsAlert() => PlaySfx(SfxType.NewsAlert);

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            SaveSettings();
            ApplyVolume();
            OnVolumeChanged?.Invoke();
        }

        public void SetBgmVolume(float value)
        {
            bgmVolume = Mathf.Clamp01(value);
            SaveSettings();
            ApplyVolume();
            OnVolumeChanged?.Invoke();
        }

        public void SetSfxVolume(float value)
        {
            sfxVolume = Mathf.Clamp01(value);
            SaveSettings();
            ApplyVolume();
            OnVolumeChanged?.Invoke();
        }

        public void SetMuted(bool muted)
        {
            isMuted = muted;
            SaveSettings();
            ApplyVolume();
            OnVolumeChanged?.Invoke();
        }

        private void ApplyVolume()
        {
            if (bgmSource != null)
            {
                bgmSource.mute = isMuted;
                bgmSource.volume = isMuted ? 0f : Mathf.Clamp01(masterVolume * bgmVolume);
            }
            if (sfxSource != null)
            {
                sfxSource.mute = isMuted;
                sfxSource.volume = isMuted ? 0f : Mathf.Clamp01(masterVolume * sfxVolume);
            }
        }

        private void LoadSettings()
        {
            masterVolume = PlayerPrefs.GetFloat(PrefMasterVol, 0.85f);
            bgmVolume = PlayerPrefs.GetFloat(PrefBgmVol, 0.55f);
            sfxVolume = PlayerPrefs.GetFloat(PrefSfxVol, 0.80f);
            isMuted = PlayerPrefs.GetInt(PrefMuted, 0) == 1;
        }

        private void SaveSettings()
        {
            PlayerPrefs.SetFloat(PrefMasterVol, masterVolume);
            PlayerPrefs.SetFloat(PrefBgmVol, bgmVolume);
            PlayerPrefs.SetFloat(PrefSfxVol, sfxVolume);
            PlayerPrefs.SetInt(PrefMuted, isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        private AudioClip GetClipForSfx(SfxType sfx)
        {
            switch (sfx)
            {
                case SfxType.UiClick: return sfxClickClip;
                case SfxType.MatchPerfect: return sfxPerfectClip;
                case SfxType.MatchSuccess: return sfxSuccessClip;
                case SfxType.MatchFailure: return sfxFailureClip;
                case SfxType.LawsuitPenalty: return sfxLawsuitClip;
                case SfxType.RentPaid: return sfxRentClip;
                case SfxType.Purchase: return sfxPurchaseClip;
                case SfxType.NewsAlert: return sfxNewsClip;
                default: return sfxClickClip;
            }
        }

        private static AudioClip CreateLoFiAmbientLoop()
        {
            const int sampleRate = 22050;
            const float duration = 8.0f;
            int sampleCount = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[sampleCount];

            // Warm futuristic lo-fi 4-chord progression (Fmaj7 - Em7 - Dm7 - Cmaj7)
            float[][] chords =
            {
                new[] { 174.61f, 220.00f, 261.63f, 329.63f },
                new[] { 164.81f, 196.00f, 246.94f, 293.66f },
                new[] { 146.83f, 174.61f, 220.00f, 261.63f },
                new[] { 130.81f, 164.81f, 196.00f, 246.94f }
            };

            float chordDur = duration / chords.Length;
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                int chordIdx = Mathf.Min(chords.Length - 1, (int)(t / chordDur));
                float localT = t - chordIdx * chordDur;

                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(localT / chordDur));
                env = Mathf.Pow(env, 0.45f);

                float sum = 0f;
                float[] freqs = chords[chordIdx];
                for (int n = 0; n < freqs.Length; n++)
                {
                    float vibrato = 1f + 0.002f * Mathf.Sin(2f * Mathf.PI * 1.5f * t + n);
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[n] * vibrato * t) * (0.22f - n * 0.03f);
                }

                // Subtle lo-fi tape warmth
                data[i] = Mathf.Clamp(sum * env * 0.35f, -0.8f, 0.8f);
            }

            AudioClip clip = AudioClip.Create("LoFi_Nera_Ambient", sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateToneClip(string name, float startFreq, float endFreq, float duration, float amplitude)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.Max(64, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[sampleCount];

            float phase = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float progress = (float)i / sampleCount;
                float freq = Mathf.Lerp(startFreq, endFreq, progress);
                phase += 2f * Mathf.PI * freq / sampleRate;
                float env = 1f - progress;
                data[i] = Mathf.Sin(phase) * env * amplitude;
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChordArpClip(string name, float[] notes, float duration, float amplitude)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.Max(64, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[sampleCount];
            float stepDur = duration / Mathf.Max(1, notes.Length);

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                int noteIdx = Mathf.Min(notes.Length - 1, (int)(t / stepDur));
                float localProgress = Mathf.Clamp01((t - noteIdx * stepDur) / stepDur);
                float env = 1f - localProgress * 0.7f;
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[noteIdx] * t) * env * amplitude;
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
