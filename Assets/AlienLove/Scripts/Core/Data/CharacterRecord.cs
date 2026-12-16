using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class CvData
    {
        public List<string> tags = new List<string>();
        public int[] statedTraits;
        public int[] statedPartnerPreferences;

        public CvData Clone()
        {
            return new CvData
            {
                tags = new List<string>(tags),
                statedTraits = statedTraits != null ? (int[])statedTraits.Clone() : null,
                statedPartnerPreferences = statedPartnerPreferences != null ? (int[])statedPartnerPreferences.Clone() : null
            };
        }
    }

    [Serializable]
    public class CharacterRecord
    {
        public string characterId;
        public string displayName;
        public string originId;

        public int[] actualTraits = new int[TraitCatalog.TraitCount];
        public int[] partnerPreferences = new int[TraitCatalog.TraitCount];
        public List<string> tags = new List<string>();
        public List<string> greenFlags = new List<string>();
        public List<string> redFlags = new List<string>();

        public string dealBreakerId;
        public int[] traitImportance;
        public int[] traitFlexibility;

        public string interviewContentId;

        public AvailabilityStatus availability = AvailabilityStatus.Available;

        public bool hasDeceptiveCv;
        public CvData displayedCv;

        public List<string> history = new List<string>();
        public ModularAppearanceData appearance;

        public bool IsDeceptive { get { return hasDeceptiveCv && displayedCv != null; } }

        public CvData GetDisplayedCv()
        {
            if (IsDeceptive) return displayedCv;
            return new CvData
            {
                tags = new List<string>(tags),
                statedTraits = (int[])actualTraits.Clone(),
                statedPartnerPreferences = (int[])partnerPreferences.Clone()
            };
        }
    }
}
