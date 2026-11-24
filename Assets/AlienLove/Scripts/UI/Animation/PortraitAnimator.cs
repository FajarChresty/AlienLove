using UnityEngine;
using UnityEngine.UI;

namespace AlienLove.UI
{
    public enum PortraitReaction
    {
        None,
        Talk,    // menjawab pertanyaan: memantul kecil berirama
        Happy,   // senang / cocok: melompat & membesar
        Sad,     // kecewa / gagal: mengecil & menunduk
        Annoyed, // pertanyaan diulang: menggeleng
        Shock    // terkejut: tersentak lalu bergetar
    }

    /// <summary>
    /// Animasi potret alien di UI (komponen Image).
    ///
    /// 1. Animasi prosedural (selalu aktif, tanpa aset): bernapas, bergoyang pelan, dan reaksi
    ///    (Talk, Happy, Sad, Annoyed, Shock) lewat <see cref="React(Image, PortraitReaction)"/>.
    /// 2. Animasi frame-by-frame (opsional): jika PortraitAnimationLibrary punya frame untuk ras ini,
    ///    sprite diganti per frame (idle berulang; talk saat reaksi Talk).
    ///
    /// Hanya mengubah skala & rotasi RectTransform, jadi tidak bentrok dengan Layout Group.
    /// Bila kode game mengganti Image.sprite (mis. klien baru), animator otomatis menyesuaikan ras.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    public class PortraitAnimator : MonoBehaviour
    {
        [Header("Napas & goyang (diam)")]
        public float breatheRate = 0.35f;
        public float breatheAmount = 0.025f;
        public float swayAngle = 1.5f;
        public float swayRate = 0.2f;

        [Header("Reaksi")]
        public float talkDuration = 1.4f;
        public float reactionDuration = 0.9f;

        private Image image;
        private RectTransform rect;
        private Vector3 baseScale;
        private Quaternion baseRotation;
        private float timeOffset;

        private PortraitReaction reaction;
        private float reactionTime;
        private float reactionLength;

        // Frame-by-frame
        private Sprite baseSprite;
        private Sprite lastAssigned;
        private PortraitAnimationLibrary.Set frames;
        private float frameClock;

        /// <summary>Memicu reaksi pada potret (komponen ditambahkan otomatis bila belum ada).</summary>
        public static void React(Image portrait, PortraitReaction r)
        {
            if (portrait == null) return;
            var anim = portrait.GetComponent<PortraitAnimator>();
            if (anim == null) anim = portrait.gameObject.AddComponent<PortraitAnimator>();
            anim.Play(r);
        }

        public void Play(PortraitReaction r)
        {
            reaction = r;
            reactionTime = 0f;
            reactionLength = r == PortraitReaction.Talk ? talkDuration : reactionDuration;
            frameClock = 0f;
        }

        private void Awake()
        {
            image = GetComponent<Image>();
            rect = (RectTransform)transform;
            baseScale = rect.localScale;
            baseRotation = rect.localRotation;
            timeOffset = Random.value * 10f;
        }

        private void OnDisable()
        {
            if (rect == null) return;
            rect.localScale = baseScale;
            rect.localRotation = baseRotation;
            if (image != null && baseSprite != null && image.sprite == lastAssigned) image.sprite = baseSprite;
        }

        private void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime; // UI tetap hidup walau game di-pause (timeScale 0)
            float t = Time.unscaledTime + timeOffset;

            UpdateFrames(dt);

            // --- Dasar: napas & goyang ---
            float breathe = Mathf.Sin(t * breatheRate * Mathf.PI * 2f) * breatheAmount;
            float sx = 1f - breathe * 0.4f, sy = 1f + breathe;
            float angle = Mathf.Sin(t * swayRate * Mathf.PI * 2f) * swayAngle;

            // --- Reaksi ---
            if (reaction != PortraitReaction.None)
            {
                reactionTime += dt;
                float p = Mathf.Clamp01(reactionTime / Mathf.Max(0.01f, reactionLength));
                float fade = 1f - p;           // berangsur kembali normal
                float env = Mathf.Sin(p * Mathf.PI);

                switch (reaction)
                {
                    case PortraitReaction.Talk:
                        float talk = Mathf.Abs(Mathf.Sin(reactionTime * 9f)) * 0.04f * fade;
                        sy += talk; sx -= talk * 0.4f;
                        break;
                    case PortraitReaction.Happy:
                        float hop = Mathf.Abs(Mathf.Sin(p * Mathf.PI * 2f)) * fade;
                        sx += hop * 0.08f; sy += hop * 0.12f;
                        angle += Mathf.Sin(p * Mathf.PI * 4f) * 4f * fade;
                        break;
                    case PortraitReaction.Sad:
                        sy -= env * 0.07f; sx += env * 0.02f;
                        angle -= env * 6f;
                        break;
                    case PortraitReaction.Annoyed:
                        angle += Mathf.Sin(reactionTime * 22f) * 7f * fade;
                        break;
                    case PortraitReaction.Shock:
                        float jolt = p < 0.15f ? Mathf.Sin(p / 0.15f * Mathf.PI) * 0.15f : 0f;
                        sx += jolt * 0.6f; sy += jolt;
                        angle += Mathf.Sin(reactionTime * 40f) * 3f * fade;
                        break;
                }

                if (p >= 1f) reaction = PortraitReaction.None;
            }

            rect.localScale = new Vector3(baseScale.x * sx, baseScale.y * sy, baseScale.z);
            rect.localRotation = baseRotation * Quaternion.Euler(0f, 0f, angle);
        }

        private void UpdateFrames(float dt)
        {
            if (image == null) return;

            // Sprite diganti kode game -> catat sebagai potret dasar baru & cari frame untuk ras itu.
            if (image.sprite != lastAssigned)
            {
                baseSprite = image.sprite;
                lastAssigned = image.sprite;
                frames = PortraitAnimationLibrary.FindFor(baseSprite);
                frameClock = 0f;
            }
            if (frames == null) return;

            bool talking = reaction == PortraitReaction.Talk && frames.talkFrames != null && frames.talkFrames.Length > 0;
            Sprite[] seq = talking ? frames.talkFrames : frames.idleFrames;
            if (seq == null || seq.Length == 0) return;

            frameClock += dt;
            float fps = Mathf.Max(1f, talking ? frames.talkFps : frames.idleFps);
            int index = Mathf.FloorToInt(frameClock * fps) % seq.Length;
            var next = seq[index];
            if (next != null && image.sprite != next)
            {
                image.sprite = next;
                lastAssigned = next;
            }
        }
    }
}
