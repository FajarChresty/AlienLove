using UnityEngine;

namespace AlienLove.Matchmaking
{
    /// <summary>
    /// Menyimpan niat transisi antar-scene (mis. New Game vs Continue/Load dari Title Screen).
    /// </summary>
    public static class GameLaunchContext
    {
        public static bool ShouldLoadSavedGame { get; set; }
        public static bool HasEnteredFromTitleScreen { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            ShouldLoadSavedGame = false;
            HasEnteredFromTitleScreen = false;
        }
    }
}
