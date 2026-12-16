using System.Collections.Generic;

namespace Main.Games.Domino
{
    public sealed class MediumBot : IDominoBot
    {
        private const float DOUBLE_BONUS = 4f;
        private const float VARIETY_WEIGHT = 2f;
        private const float POINTS_WEIGHT = 10f;

        public DominoMove Choose(DominoMatch match, int player, List<DominoMove> moves)
        {
            List<Tile> hand = match.Players[player].Hand;
            DominoMove best = moves[0];
            float bestScore = float.MinValue;
            foreach (DominoMove move in moves)
            {
                float score = move.Tile.Pips;
                if (match.Mode == DominoMode.Fives)
                {
                    score += BotMath.Points(BotMath.After(match, move)) * POINTS_WEIGHT;
                }
                else
                {
                    if (move.Tile.IsDouble)
                        score += DOUBLE_BONUS;
                    score += BotMath.DistinctValues(hand, move.Tile) * VARIETY_WEIGHT;
                }
                if (score > bestScore)
                {
                    bestScore = score;
                    best = move;
                }
            }
            return best;
        }
    }
}
