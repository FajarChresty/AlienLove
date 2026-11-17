using System;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class WeeklySummaryReport
    {
        public int weekNumber = 1;
        public int startingCredits = 40;
        public int matchmakingEarnings = 0;
        public int foodExpenses = 0;
        public int otherExpenses = 0;
        public int rentFee = 50;
        public int finalCreditsBeforeRent = 0;
        public int netBalanceAfterRent = 0;
        public bool canAffordRent = false;
        public int clientsServed = 0;
        public int successfulMatches = 0;
        public int daysStarved = 0;
    }
}
