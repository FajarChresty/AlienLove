namespace AlienLove.Matchmaking
{
    public interface ISevereFailureRule
    {
        bool IsSevere(CompatibilityResult result);
    }

    public class NoSevereFailureRule : ISevereFailureRule
    {
        public bool IsSevere(CompatibilityResult result) { return false; }
    }
}
