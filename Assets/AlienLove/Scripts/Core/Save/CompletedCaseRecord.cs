using System;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class CompletedCaseRecord
    {
        public string outcomeId;
        public int dayResolved;
        public string clientId;
        public string clientName;
        public string clientOrigin;
        public string candidateId;
        public string candidateName;
        public bool wasNoRecommendation;
        public bool clientAcceptedOptIn;
        public MatchCategory category;
        public bool isSevere;
        public bool hasCompatibilityScore;
        public double finalScore;
        public int paymentDelta;
        public string dealBreakerReason;
    }
}
