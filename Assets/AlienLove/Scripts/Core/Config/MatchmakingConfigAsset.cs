using UnityEngine;

namespace AlienLove.Matchmaking
{
    [CreateAssetMenu(fileName = "MatchmakingConfig", menuName = "AlienLove/Matchmaking Config")]
    public class MatchmakingConfigAsset : ScriptableObject
    {
        public MatchmakingConfig config = new MatchmakingConfig();
    }
}
