using System;
using CardStock.Players;
namespace CardStock.Evaluation
{
    public record Experiment
    {
        public required string Game;
        public required int PlayerCount;
        public required int NumGames;
        public required List<PlayerType> Players;

        public bool Logging = false;
        public int numSamples = 10; // determinizations
        public int numTests = 1000; // roll outs per move
        public long Seed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        public ImperfectLevel imperfectLevel = ImperfectLevel.PRIVATE;

        public string PlayerAbv()
        {
            var ps = Players.Select(s => s.ToString()[0]);
            return string.Join("", ps) + new String('R', Math.Max(0, PlayerCount - Players.Count));
        }

    }
}
