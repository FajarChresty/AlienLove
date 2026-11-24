using System;
using UnityEngine;

namespace AlienLove.UI
{
    /// <summary>
    /// Frame animasi potret per ras alien (opsional). Tanpa aset ini potret tetap beranimasi prosedural.
    ///
    /// Buat lewat: Create > AlienLove > Animasi > Portrait Animation Library, simpan sebagai
    /// Assets/AlienLove/Art/Portraits/Resources/AlienPortraitAnimations.asset agar dimuat otomatis.
    /// Isi idleFrames (mis. kedip, napas) dan talkFrames (mulut bergerak) dari sprite sheet yang sudah dipotong.
    /// </summary>
    [CreateAssetMenu(menuName = "AlienLove/Animasi/Portrait Animation Library", fileName = "AlienPortraitAnimations")]
    public class PortraitAnimationLibrary : ScriptableObject
    {
        public const string ResourcePath = "AlienPortraitAnimations";

        [Serializable]
        public class Set
        {
            [Tooltip("Berulang terus saat diam. Kosong = sprite potret biasa.")]
            public Sprite[] idleFrames;
            public float idleFps = 6f;
            [Tooltip("Dipakai saat reaksi Talk (menjawab pertanyaan). Kosong = idleFrames.")]
            public Sprite[] talkFrames;
            public float talkFps = 10f;

            public bool HasFrames => (idleFrames != null && idleFrames.Length > 0) || (talkFrames != null && talkFrames.Length > 0);
        }

        public Set blue = new Set();
        public Set red = new Set();
        public Set green = new Set();
        [Tooltip("Potret pemain (MC) di menu.")]
        public Set mainCharacter = new Set();

        private static PortraitAnimationLibrary cached;
        private static bool searched;

        public static PortraitAnimationLibrary Load()
        {
            if (!searched)
            {
                searched = true;
                cached = Resources.Load<PortraitAnimationLibrary>(ResourcePath);
            }
            return cached;
        }

        /// <summary>Set frame untuk sprite potret dasar dari AlienAvatarService, atau null.</summary>
        public static Set FindFor(Sprite portrait)
        {
            var lib = Load();
            if (lib == null || portrait == null) return null;

            var avatars = AlienAvatarService.Instance;
            Set set = null;
            if (portrait == avatars.GetPortrait(AlienRaceType.Blue)) set = lib.blue;
            else if (portrait == avatars.GetPortrait(AlienRaceType.Red)) set = lib.red;
            else if (portrait == avatars.GetPortrait(AlienRaceType.Green)) set = lib.green;
            else if (portrait == avatars.GetMcPortrait()) set = lib.mainCharacter;
            return set != null && set.HasFrames ? set : null;
        }

        /// <summary>True bila sprite adalah salah satu potret dari AlienAvatarService.</summary>
        public static bool IsPortrait(Sprite sprite)
        {
            if (sprite == null) return false;
            var avatars = AlienAvatarService.Instance;
            return sprite == avatars.GetPortrait(AlienRaceType.Blue)
                   || sprite == avatars.GetPortrait(AlienRaceType.Red)
                   || sprite == avatars.GetPortrait(AlienRaceType.Green)
                   || sprite == avatars.GetMcPortrait();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}
