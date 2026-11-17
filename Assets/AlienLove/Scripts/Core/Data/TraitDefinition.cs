using System;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class TraitDefinition
    {
        public int id;
        public string group;
        public string displayName;
        public string[] positionLabels = new string[4];
        public string description;

        public string GetLabel(int value)
        {
            if (value < 0 || value >= positionLabels.Length) return "?";
            return positionLabels[value];
        }
    }
}
