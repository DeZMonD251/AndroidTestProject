namespace Main.Games
{
    public readonly struct GameResult
    {
        public readonly GameOutcome Outcome;
        public readonly string Summary;

        public GameResult(GameOutcome outcome, string summary)
        {
            Outcome = outcome;
            Summary = summary;
        }
    }
}
