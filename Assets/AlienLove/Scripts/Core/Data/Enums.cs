namespace AlienLove.Matchmaking
{
    public enum CandidateSource
    {
        RegularCandidate,
        OptInClient
    }

    public enum AvailabilityStatus
    {
        Available,
        PendingResult,
        Unavailable,
        Removed
    }

    public enum MatchCategory
    {
        PerfectSuccess,
        NormalSuccess,
        NormalFailure,
        VeryBadFailure
    }

    public enum SessionState
    {
        NotStarted,
        ClientReview,
        CandidateSelection,
        Interviewing,
        ReadyToRecommend,
        Evaluating,
        ResolvingOutcome,
        Completed
    }

    public enum CandidateReturnDecision
    {
        NotApplicable,
        Returned,
        NotReturned,
        Removed
    }
}
