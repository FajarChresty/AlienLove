using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class CandidateSaveRecord
    {
        public string characterId;
        public AvailabilityStatus availability;
        public CandidateSource source;
        public List<string> history = new List<string>();
    }

    [Serializable]
    public class GameSaveData
    {
        public int saveVersion = 1;
        public string saveTimestamp = "";

        public int currentDay = 1;
        public int currentWeek = 1;
        public DayCycleState currentDayState = DayCycleState.MorningAtHome;
        public LocationType currentLocation = LocationType.Home;
        public bool isDemoCompleted = false;

        public int credits = 40;
        public FoodId todayFoodEaten = FoodId.None;
        public FoodId activeNutritionFood = FoodId.Standard;
        public int consecutiveDaysStarved = 0;
        public bool snackBonusUsedToday = false;
        public int remainingActionSlots = 2;
        public int weekStartingCredits = 40;
        public int weekGrossEarnings = 0;
        public int weekFoodExpenses = 0;
        public int weekLawsuitPenalties = 0;
        public int clientsServedThisWeek = 0;
        public int successfulMatchesThisWeek = 0;
        public int daysStarved = 0;

        public int totalLifetimeEarnings = 0;
        public int totalClientsMatched = 0;
        public int totalDaysSurvived = 1;

        public List<CandidateSaveRecord> candidateStates = new List<CandidateSaveRecord>();

        public int currentUnlockedDay = 1;
        public List<string> unlockedClientIds = new List<string>();
        public List<string> unlockedCandidateIds = new List<string>();
        public List<string> completedClientIds = new List<string>();
        public List<CompletedCaseRecord> completedCases = new List<CompletedCaseRecord>();

        public List<PersonalRelationshipState> socialRelationships = new List<PersonalRelationshipState>();
        public int lastReadNewsDay = 0;
        public List<int> readNewsDays = new List<int>();
    }
}
