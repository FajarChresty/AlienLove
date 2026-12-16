using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public enum CharacterRole
    {
        Client = 0,
        Candidate = 1
    }

    [Serializable]
    public class CharacterJsonEntry
    {
        public string characterId;
        public string displayName;
        public string originId;
        public int age = 28;
        public int unlockDay = 0;

        public int[] actualTraits = new int[TraitCatalog.TraitCount];
        public int[] partnerPreferences = new int[TraitCatalog.TraitCount];
        public List<string> tags = new List<string>();
        public List<string> greenFlags = new List<string>();
        public List<string> redFlags = new List<string>();
        public string dealBreakerId;

        public int[] traitImportance;
        public int[] traitFlexibility;

        public bool hasDeceptiveCv;
        public CvData displayedCv;

        public List<InterviewEntry> interviews = new List<InterviewEntry>();
        public ModularAppearanceData appearance;

        public CharacterRecord ToCharacterRecord()
        {
            return new CharacterRecord
            {
                characterId = characterId,
                displayName = displayName,
                originId = originId,
                actualTraits = actualTraits != null
                    ? (int[])actualTraits.Clone()
                    : new int[TraitCatalog.TraitCount],
                partnerPreferences = partnerPreferences != null
                    ? (int[])partnerPreferences.Clone()
                    : new int[TraitCatalog.TraitCount],
                tags = tags != null ? new List<string>(tags) : new List<string>(),
                greenFlags = greenFlags != null ? new List<string>(greenFlags) : new List<string>(),
                redFlags = redFlags != null ? new List<string>(redFlags) : new List<string>(),
                dealBreakerId = dealBreakerId,
                traitImportance = traitImportance != null && traitImportance.Length > 0 ? (int[])traitImportance.Clone() : null,
                traitFlexibility = traitFlexibility != null && traitFlexibility.Length > 0 ? (int[])traitFlexibility.Clone() : null,
                hasDeceptiveCv = hasDeceptiveCv,
                displayedCv = displayedCv != null ? displayedCv.Clone() : null,
                appearance = appearance
            };
        }

        public static CharacterJsonEntry FromCharacterRecord(CharacterRecord r, IReadOnlyList<InterviewEntry> entries = null, int unlockDay = 0)
        {
            if (r == null) return null;
            var e = new CharacterJsonEntry
            {
                characterId = r.characterId,
                displayName = r.displayName,
                originId = r.originId,
                unlockDay = unlockDay,
                actualTraits = r.actualTraits != null ? (int[])r.actualTraits.Clone() : new int[TraitCatalog.TraitCount],
                partnerPreferences = r.partnerPreferences != null ? (int[])r.partnerPreferences.Clone() : new int[TraitCatalog.TraitCount],
                tags = r.tags != null ? new List<string>(r.tags) : new List<string>(),
                greenFlags = r.greenFlags != null ? new List<string>(r.greenFlags) : new List<string>(),
                redFlags = r.redFlags != null ? new List<string>(r.redFlags) : new List<string>(),
                dealBreakerId = r.dealBreakerId,
                traitImportance = r.traitImportance != null ? (int[])r.traitImportance.Clone() : null,
                traitFlexibility = r.traitFlexibility != null ? (int[])r.traitFlexibility.Clone() : null,
                hasDeceptiveCv = r.hasDeceptiveCv,
                displayedCv = r.displayedCv != null ? r.displayedCv.Clone() : null,
                appearance = r.appearance
            };
            if (entries != null) e.interviews.AddRange(entries);
            return e;
        }
    }

    [Serializable]
    public class CharacterDatasetJson
    {
        public string datasetVersion = "1.0";
        public List<CharacterJsonEntry> clients = new List<CharacterJsonEntry>();
        public List<CharacterJsonEntry> candidates = new List<CharacterJsonEntry>();
        public List<PersonalCharacterDefinition> personalCharacters = new List<PersonalCharacterDefinition>();
    }

    public class CharacterLoadReport
    {
        public int clientsLoaded;
        public int candidatesLoaded;
        public int personalCharactersLoaded;
        public int interviewsLoaded;
        public string sourceName;
        public readonly List<string> errors = new List<string>();
        public readonly List<string> clientIds = new List<string>();
        public readonly List<string> candidateIds = new List<string>();

        public bool HasErrors { get { return errors.Count > 0; } }
    }
}
