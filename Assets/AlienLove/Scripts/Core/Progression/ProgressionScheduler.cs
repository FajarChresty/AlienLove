using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class DayProgressionSchedule
    {
        public int day;
        public List<string> newClientIds = new List<string>();
        public List<string> newCandidateIds = new List<string>();
    }

    public class ProgressionScheduler
    {
        public const int TotalScheduleDays = 7;
        public const int DefaultClientTarget = 12;
        public const int DefaultCandidateTarget = 30;

        private readonly Dictionary<int, DayProgressionSchedule> daySchedules = new Dictionary<int, DayProgressionSchedule>();
        private readonly HashSet<string> unlockedClients = new HashSet<string>();
        private readonly HashSet<string> unlockedCandidates = new HashSet<string>();
        private int currentUnlockedDay = 0;

        public event Action<int, List<string>, List<string>> OnDayUnlocked;

        public int CurrentUnlockedDay => currentUnlockedDay;
        public IReadOnlyCollection<string> UnlockedClients => unlockedClients;
        public IReadOnlyCollection<string> UnlockedCandidates => unlockedCandidates;

        public ProgressionScheduler()
        {
            for (int d = 1; d <= TotalScheduleDays; d++)
            {
                daySchedules[d] = new DayProgressionSchedule { day = d };
            }
        }

        public void SetupDefaultSchedule(IReadOnlyList<string> clientPool, IReadOnlyList<string> candidatePool)
        {
            ClearSchedule();

            int[] clientQuotas = new int[] { 2, 2, 2, 2, 1, 2, 1 };

            int[] candidateQuotas = new int[] { 8, 4, 4, 4, 4, 3, 3 };

            int clientIdx = 0;
            int candIdx = 0;

            for (int day = 1; day <= TotalScheduleDays; day++)
            {
                int cQuota = day <= clientQuotas.Length ? clientQuotas[day - 1] : 1;
                for (int i = 0; i < cQuota && clientIdx < clientPool.Count; i++)
                {
                    daySchedules[day].newClientIds.Add(clientPool[clientIdx++]);
                }

                int kQuota = day <= candidateQuotas.Length ? candidateQuotas[day - 1] : 3;
                for (int i = 0; i < kQuota && candIdx < candidatePool.Count; i++)
                {
                    daySchedules[day].newCandidateIds.Add(candidatePool[candIdx++]);
                }
            }

            while (clientIdx < clientPool.Count)
            {
                daySchedules[TotalScheduleDays].newClientIds.Add(clientPool[clientIdx++]);
            }

            while (candIdx < candidatePool.Count)
            {
                daySchedules[TotalScheduleDays].newCandidateIds.Add(candidatePool[candIdx++]);
            }
        }

        public void ScheduleClient(int day, string clientId)
        {
            if (day < 1 || day > TotalScheduleDays) return;
            if (!daySchedules[day].newClientIds.Contains(clientId))
            {
                daySchedules[day].newClientIds.Add(clientId);
            }
        }

        public void ScheduleCandidate(int day, string candidateId)
        {
            if (day < 1 || day > TotalScheduleDays) return;
            if (!daySchedules[day].newCandidateIds.Contains(candidateId))
            {
                daySchedules[day].newCandidateIds.Add(candidateId);
            }
        }

        public void UnlockDay(int day, CandidateDatabase db = null)
        {
            if (day < 1 || day > TotalScheduleDays) return;

            for (int d = 1; d <= day; d++)
            {
                if (d <= currentUnlockedDay) continue;

                var schedule = daySchedules[d];
                var newClients = new List<string>(schedule.newClientIds);
                var newCandidates = new List<string>(schedule.newCandidateIds);

                foreach (var cId in newClients)
                {
                    unlockedClients.Add(cId);
                }

                foreach (var kId in newCandidates)
                {
                    unlockedCandidates.Add(kId);
                    if (db != null && !db.IsRegistered(kId))
                    {
                        string err;
                        db.RegisterRegular(kId, out err);
                    }
                }

                currentUnlockedDay = d;
                OnDayUnlocked?.Invoke(d, newClients, newCandidates);
            }
        }

        public IReadOnlyList<string> GetClientsScheduledForDay(int day)
        {
            if (daySchedules.ContainsKey(day))
                return daySchedules[day].newClientIds;
            return new List<string>();
        }

        public IReadOnlyList<string> GetCandidatesScheduledForDay(int day)
        {
            if (daySchedules.ContainsKey(day))
                return daySchedules[day].newCandidateIds;
            return new List<string>();
        }

        public bool IsClientUnlocked(string clientId)
        {
            return unlockedClients.Contains(clientId);
        }

        public bool IsCandidateUnlocked(string candidateId)
        {
            return unlockedCandidates.Contains(candidateId);
        }

        public void ClearSchedule()
        {
            foreach (var kvp in daySchedules)
            {
                kvp.Value.newClientIds.Clear();
                kvp.Value.newCandidateIds.Clear();
            }
            unlockedClients.Clear();
            unlockedCandidates.Clear();
            currentUnlockedDay = 0;
        }

        public void RestoreProgressionState(int unlockedDay, IEnumerable<string> clients, IEnumerable<string> candidates)
        {
            currentUnlockedDay = unlockedDay;
            unlockedClients.Clear();
            if (clients != null)
            {
                foreach (var c in clients) unlockedClients.Add(c);
            }

            unlockedCandidates.Clear();
            if (candidates != null)
            {
                foreach (var k in candidates) unlockedCandidates.Add(k);
            }
        }
    }
}
