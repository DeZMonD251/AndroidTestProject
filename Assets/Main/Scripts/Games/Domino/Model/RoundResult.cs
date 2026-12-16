namespace Main.Games.Domino
{
    public sealed class RoundResult
    {
        public RoundResult(int round, int winner, int fishTaker, bool fish, int[] deltas)
        {
            Round = round;
            Winner = winner;
            FishTaker = fishTaker;
            Fish = fish;
            Deltas = deltas;
        }

        public int Round { get; }
        public int Winner { get; }
        public int FishTaker { get; }
        public bool Fish { get; }
        public int[] Deltas { get; }
    }
}
