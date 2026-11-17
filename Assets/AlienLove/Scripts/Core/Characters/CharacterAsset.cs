using UnityEngine;

namespace AlienLove.Matchmaking
{
    [CreateAssetMenu(fileName = "Character", menuName = "AlienLove/Character")]
    public class CharacterAsset : ScriptableObject
    {
        public CharacterRecord record = new CharacterRecord();
    }
}
