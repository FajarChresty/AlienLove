using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public class InterviewManager
    {
        private readonly InterviewContent content;
        private readonly Dictionary<string, HashSet<string>> asked = new Dictionary<string, HashSet<string>>();
        private readonly Dictionary<string, int> sessionQuestionCount = new Dictionary<string, int>();
        private int maxQuestionsPerSession = -1;

        public int MaxQuestionsPerSession => maxQuestionsPerSession;

        public InterviewManager(InterviewContent interviewContent, int maxQuestionsQuota = -1)
        {
            if (interviewContent == null) throw new ArgumentNullException("interviewContent");
            content = interviewContent;
            maxQuestionsPerSession = maxQuestionsQuota;
        }

        public void SetMaxQuestionsPerSession(int maxQuestionsQuota)
        {
            maxQuestionsPerSession = maxQuestionsQuota;
        }

        public int GetQuestionsAskedInSession(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return 0;
            int count;
            return sessionQuestionCount.TryGetValue(sessionId, out count) ? count : 0;
        }

        public int GetRemainingQuestionsInSession(string sessionId)
        {
            if (maxQuestionsPerSession < 0) return int.MaxValue;
            return Math.Max(0, maxQuestionsPerSession - GetQuestionsAskedInSession(sessionId));
        }

        public bool HasRemainingQuestions(string sessionId)
        {
            if (maxQuestionsPerSession < 0) return true;
            return GetQuestionsAskedInSession(sessionId) < maxQuestionsPerSession;
        }

        private static string Key(string sessionId, string characterId) { return sessionId + "|" + characterId; }

        public List<InterviewTopicInfo> GetAvailableTopics(string sessionId, string characterId)
        {
            var topics = new List<InterviewTopicInfo>();
            var entries = content.GetEntries(characterId);
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                if (!PrerequisiteMet(sessionId, characterId, e)) continue;
                topics.Add(new InterviewTopicInfo
                {
                    topicId = e.topicId,
                    question = e.question,
                    alreadyAsked = HasAsked(sessionId, characterId, e.topicId)
                });
            }
            return topics;
        }

        public bool Ask(string sessionId, string characterId, string topicId, out InterviewResponse response, out string error)
        {
            response = null;
            if (!HasRemainingQuestions(sessionId))
            {
                error = "Kuota pertanyaan wawancara sesi ini telah habis karena batas stamina Anda! Makanlah dengan baik untuk memulihkan fokus.";
                return false;
            }

            InterviewEntry entry = null;
            var entries = content.GetEntries(characterId);
            for (int i = 0; i < entries.Count; i++)
                if (entries[i].topicId == topicId) { entry = entries[i]; break; }

            if (entry == null) { error = "Topik tidak ditemukan."; return false; }
            if (!PrerequisiteMet(sessionId, characterId, entry)) { error = "Topik belum tersedia."; return false; }

            int currentCount = GetQuestionsAskedInSession(sessionId);
            sessionQuestionCount[sessionId] = currentCount + 1;

            bool repeat = HasAsked(sessionId, characterId, topicId);
            string text;
            if (repeat)
            {
                text = !string.IsNullOrEmpty(entry.repeatAnswer) ? entry.repeatAnswer : Compose(entry);
            }
            else
            {
                text = Compose(entry);
                HashSet<string> set;
                if (!asked.TryGetValue(Key(sessionId, characterId), out set))
                {
                    set = new HashSet<string>();
                    asked.Add(Key(sessionId, characterId), set);
                }
                set.Add(topicId);
            }

            response = new InterviewResponse { characterId = characterId, topicId = topicId, text = text, wasRepeat = repeat };
            error = null;
            return true;
        }

        private bool HasAsked(string sessionId, string characterId, string topicId)
        {
            HashSet<string> set;
            return asked.TryGetValue(Key(sessionId, characterId), out set) && set.Contains(topicId);
        }

        private bool PrerequisiteMet(string sessionId, string characterId, InterviewEntry e)
        {
            return string.IsNullOrEmpty(e.prerequisiteTopicId) || HasAsked(sessionId, characterId, e.prerequisiteTopicId);
        }

        private static string Compose(InterviewEntry e)
        {
            return string.IsNullOrEmpty(e.clue) ? e.answer : e.answer + " " + e.clue;
        }
    }
}
