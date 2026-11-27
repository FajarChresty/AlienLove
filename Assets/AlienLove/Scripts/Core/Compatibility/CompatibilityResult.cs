namespace AlienLove.Matchmaking
{
    public class CompatibilityResult
    {
        public string characterAId;
        public string characterBId;

        public bool isValid;
        public string error;

        public double traitScore;
        public double flagScore;
        public double flagScoreAToB;
        public double flagScoreBToA;
        public double finalScore;

        public MatchCategory category;
        public double multiplier;

        public bool dealBreakerViolated;
        public bool aDealBreakerViolated;
        public bool bDealBreakerViolated;
        public string dealBreakerReason;
    }
}
