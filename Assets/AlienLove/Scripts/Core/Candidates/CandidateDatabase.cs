using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    public class CandidateRegistration
    {
        public string characterId;
        public CandidateSource source;
    }

    public class CandidateDatabase
    {
        private readonly CharacterRepository repo;
        private readonly MatchmakingConfig cfg;
        private readonly Dictionary<string, CandidateRegistration> registrations = new Dictionary<string, CandidateRegistration>();
        private readonly List<string> order = new List<string>();

        public CandidateDatabase(CharacterRepository repository, MatchmakingConfig config)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (config == null) throw new ArgumentNullException("config");
            repo = repository;
            cfg = config;
        }

        public int RegistrationCount { get { return order.Count; } }
        public IReadOnlyList<string> RegisteredCharacterIds => order;

        public bool RegisterRegular(string characterId, out string error)
        {
            return Register(characterId, CandidateSource.RegularCandidate, out error);
        }

        public bool RegisterOptIn(string clientId, out string error)
        {
            return Register(clientId, CandidateSource.OptInClient, out error);
        }

        private bool Register(string characterId, CandidateSource source, out string error)
        {
            var c = repo.Get(characterId);
            if (c == null) { error = "Karakter tidak ditemukan: " + characterId; return false; }

            var v = CharacterValidator.Validate(c);
            if (!v.IsValid) { error = v.ErrorText; return false; }

            if (registrations.ContainsKey(characterId))
            {
                error = "Karakter sudah terdaftar sebagai kandidat: " + characterId;
                return false;
            }

            registrations.Add(characterId, new CandidateRegistration { characterId = characterId, source = source });
            order.Add(characterId);
            c.availability = AvailabilityStatus.Available;
            c.history.Add("Registered as " + source);
            error = null;
            return true;
        }

        public bool IsRegistered(string characterId)
        {
            return characterId != null && registrations.ContainsKey(characterId);
        }

        public CandidateRegistration GetRegistration(string characterId)
        {
            CandidateRegistration r;
            return (characterId != null && registrations.TryGetValue(characterId, out r)) ? r : null;
        }

        public bool IsEligible(string characterId)
        {
            if (!IsRegistered(characterId)) return false;
            var c = repo.Get(characterId);
            return c != null && c.availability == AvailabilityStatus.Available;
        }

        public List<CharacterRecord> GetAvailableCandidates(string excludeId = null)
        {
            var list = new List<CharacterRecord>();
            for (int i = 0; i < order.Count; i++)
            {
                string id = order[i];
                if (id == excludeId) continue;
                if (IsEligible(id)) list.Add(repo.Get(id));
            }
            return list;
        }

        public void MarkUnavailable(string characterId)
        {
            var c = repo.Get(characterId);
            if (c == null) return;
            c.availability = AvailabilityStatus.Unavailable;
            c.history.Add("Unavailable after successful match");
        }

        public CandidateReturnDecision ApplySevereFailure(string characterId)
        {
            var c = repo.Get(characterId);
            if (c != null)
            {
                c.availability = AvailabilityStatus.Removed;
                c.history.Add("Removed after severe failure");
            }
            return CandidateReturnDecision.Removed;
        }

        public CandidateReturnDecision ApplyOrdinaryFailure(string characterId, IRandomSource rng)
        {
            var c = repo.Get(characterId);
            var reg = GetRegistration(characterId);
            if (c == null || reg == null) return CandidateReturnDecision.NotApplicable;

            if (reg.source == CandidateSource.RegularCandidate)
            {
                bool returns = rng.NextDouble() < cfg.regularReturnChance;
                if (returns)
                {
                    c.availability = AvailabilityStatus.Available;
                    c.history.Add("Returned to database after ordinary failure");
                    return CandidateReturnDecision.Returned;
                }
                c.availability = AvailabilityStatus.Removed;
                c.history.Add("Did not return after ordinary failure");
                return CandidateReturnDecision.NotReturned;
            }

            c.availability = AvailabilityStatus.Removed;
            c.history.Add("Opt-in client does not return after ordinary failure");
            return CandidateReturnDecision.NotReturned;
        }

        public void RestoreCandidateState(string characterId, AvailabilityStatus status, CandidateSource source, List<string> history = null)
        {
            var c = repo.Get(characterId);
            if (c == null) return;

            if (!registrations.ContainsKey(characterId))
            {
                registrations[characterId] = new CandidateRegistration { characterId = characterId, source = source };
                order.Add(characterId);
            }

            c.availability = status;
            if (history != null)
            {
                c.history.Clear();
                c.history.AddRange(history);
            }
        }
    }
}
