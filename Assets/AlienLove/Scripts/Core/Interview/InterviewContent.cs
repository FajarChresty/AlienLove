using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class InterviewEntry
    {
        public string topicId;
        public string question;
        public string answer;
        public string clue;
        public string repeatAnswer;
        public string prerequisiteTopicId;
        public bool internalStatementMatchesFact = true;
    }

    public class InterviewTopicInfo
    {
        public string topicId;
        public string question;
        public bool alreadyAsked;
    }

    public class InterviewResponse
    {
        public string characterId;
        public string topicId;
        public string text;
        public bool wasRepeat;
    }

    public class InterviewContent
    {
        private readonly Dictionary<string, List<InterviewEntry>> byCharacter = new Dictionary<string, List<InterviewEntry>>();

        public void AddEntry(string characterId, InterviewEntry entry)
        {
            List<InterviewEntry> list;
            if (!byCharacter.TryGetValue(characterId, out list))
            {
                list = new List<InterviewEntry>();
                byCharacter.Add(characterId, list);
            }
            list.Add(entry);
        }

        internal IReadOnlyList<InterviewEntry> GetEntries(string characterId)
        {
            List<InterviewEntry> list;
            return byCharacter.TryGetValue(characterId, out list) ? list : new List<InterviewEntry>();
        }
    }
}
