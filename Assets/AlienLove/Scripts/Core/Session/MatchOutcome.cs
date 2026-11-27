namespace AlienLove.Matchmaking
{
    public class MatchOutcome
    {
        public string outcomeId;
        public string sessionId;
        public string clientId;
        public string candidateId;

        public bool wasNoRecommendation;
        public bool clientAcceptedOptIn;

        public MatchCategory category;
        public double paymentMultiplier;
        public bool isSevere;
        public bool dealBreakerViolated;
        public string dealBreakerReason;

        public bool hasCompatibilityScore;
        public double traitScore;
        public double flagScore;
        public double finalScore;

        public CandidateReturnDecision candidateReturnDecision;
        public int resolvedOrder;
    }
}
