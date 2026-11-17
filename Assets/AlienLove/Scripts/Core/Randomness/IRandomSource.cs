using System;

namespace AlienLove.Matchmaking
{
    public interface IRandomSource
    {
        double NextDouble();
    }

    public class SeededRandomSource : IRandomSource
    {
        private readonly Random rng;
        public SeededRandomSource(int seed) { rng = new Random(seed); }
        public double NextDouble() { return rng.NextDouble(); }
    }
}
