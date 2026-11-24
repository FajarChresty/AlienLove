using UnityEngine;
using UnityEngine.UI;

namespace AlienLove.UI
{
    /// <summary>
    /// Memasang PortraitAnimator SECARA OTOMATIS ke semua Image yang menampilkan potret alien/MC
    /// (kartu kandidat, profil, wawancara, menu). UI dibangun lewat kode, jadi installer memindai berkala.
    /// Tidak perlu mengubah scene. Matikan dengan <see cref="AutoInstall"/> = false.
    /// </summary>
    public class PortraitAnimationInstaller : MonoBehaviour
    {
        public static bool AutoInstall = true;

        public float scanInterval = 0.4f;
        private float nextScan;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!AutoInstall) return;
            if (FindFirstObjectByType<PortraitAnimationInstaller>() != null) return;
            var go = new GameObject("[PortraitAnimationInstaller]");
            DontDestroyOnLoad(go);
            go.AddComponent<PortraitAnimationInstaller>();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + scanInterval;

            foreach (var img in FindObjectsByType<Image>(FindObjectsSortMode.None))
            {
                if (img.sprite == null || img.GetComponent<PortraitAnimator>() != null) continue;
                if (PortraitAnimationLibrary.IsPortrait(img.sprite)) img.gameObject.AddComponent<PortraitAnimator>();
            }
        }
    }
}
