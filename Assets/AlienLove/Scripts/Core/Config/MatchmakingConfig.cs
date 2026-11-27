using System;
using System.Collections.Generic;

namespace AlienLove.Matchmaking
{
    [Serializable]
    public class MatchmakingConfig
    {
        public double traitWeight = 0.60;
        public double flagWeight = 0.40;

        public double[] traitMatchTable = new double[] { 100, 75, 50, 25 };

        public double greenFlagBonusFactor = 0.5;

        public double noFlagScore = 100;

        public double perfectMin = 90;
        public double normalSuccessMin = 50;
        public double normalFailureMin = 20;

        public double perfectMultiplier = 3;
        public double normalSuccessMultiplier = 1;
        public double normalFailureMultiplier = 0;
        public double veryBadFailureMultiplier = -2;

        public double regularReturnChance = 0.5;

        public double dealBreakerPenaltyScore = 0.0;

        public int scoreDecimals = 2;

        public static MatchmakingConfig CreateDefault() { return new MatchmakingConfig(); }

        public List<string> Validate()
        {
            var errors = new List<string>();
            if (traitMatchTable == null || traitMatchTable.Length != 4)
                errors.Add("traitMatchTable harus berisi 4 angka (selisih 0..3).");
            if (Math.Abs(traitWeight + flagWeight - 1.0) > 1e-9)
                errors.Add("traitWeight + flagWeight harus = 1.");
            if (!(perfectMin > normalSuccessMin && normalSuccessMin > normalFailureMin && normalFailureMin >= 0))
                errors.Add("Batas kategori harus berurutan: perfectMin > normalSuccessMin > normalFailureMin >= 0.");
            if (regularReturnChance < 0 || regularReturnChance > 1)
                errors.Add("regularReturnChance harus antara 0 dan 1.");
            return errors;
        }
    }
}
