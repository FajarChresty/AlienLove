using System;

namespace AlienLove.Matchmaking
{
    public class SevereFailureRule : ISevereFailureRule
    {
        public const double DefaultThresholdPercent = 10.0;
        public const int DefaultLawsuitPenalty = 15;

        private readonly double thresholdPercent;
        private readonly int lawsuitPenalty;

        public double ThresholdPercent => thresholdPercent;
        public int LawsuitPenalty => lawsuitPenalty;

        public SevereFailureRule(double thresholdPercent = DefaultThresholdPercent, int lawsuitPenalty = DefaultLawsuitPenalty)
        {
            this.thresholdPercent = thresholdPercent;
            this.lawsuitPenalty = lawsuitPenalty;
        }

        public bool IsSevere(CompatibilityResult result)
        {
            if (result == null || !result.isValid) return false;

            return result.finalScore < thresholdPercent;
        }
    }
}
