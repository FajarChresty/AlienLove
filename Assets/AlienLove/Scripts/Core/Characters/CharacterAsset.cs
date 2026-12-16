using System.Collections.Generic;
using UnityEngine;

namespace AlienLove.Matchmaking
{
    [CreateAssetMenu(fileName = "Character", menuName = "AlienLove/Character")]
    public class CharacterAsset : ScriptableObject
    {
        public CharacterRole role = CharacterRole.Candidate;
        public int unlockDay = 0;
        public CharacterRecord record = new CharacterRecord();
        public List<InterviewEntry> interviews = new List<InterviewEntry>();
    }
}
