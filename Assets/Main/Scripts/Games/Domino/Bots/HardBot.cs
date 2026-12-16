using System.Collections.Generic;

namespace Main.Games.Domino
{
    public sealed class HardBot : IDominoBot
    {
        private const int HUMAN = 0;
        private const int VALUE_COPIES = 7;
        private const int LOW_HAND = 10;
        private const float PIPS_WEIGHT = 0.4f;
        private const float DOUBLE_BONUS = 2f;
        private const float MISSING_BONUS = 4f;
        private const float RARITY_WEIGHT = 0.7f;
        private const float SELF_WEIGHT = 1f;
        private const float FISH_BONUS = 8f;
        private const float POINTS_WEIGHT = 2f;
        private const float REPLY_WEIGHT = 0.8f;

        private readonly List<Tile> _remaining = new();

        public DominoMove Choose(DominoMatch match, int player, List<DominoMove> moves)
        {
            List<Tile> unknown = BotMath.Unknown(match, player);
            DominoPlayer human = match.Players[HUMAN];
            DominoMove best = moves[0];
            float bestScore = float.MinValue;
            foreach (DominoMove move in moves)
            {
                _remaining.Clear();
                _remaining.AddRange(match.Players[player].Hand);
                _remaining.Remove(move.Tile);
                DominoBoard after = BotMath.After(match, move);

                float score = Choke(after, unknown, human) + move.Tile.Pips * PIPS_WEIGHT;
                if (match.Mode == DominoMode.Fives)
                {
                    score += BotMath.Points(after) * POINTS_WEIGHT;
                    score -= BotMath.BestReply(after, unknown, match.Spinners) * REPLY_WEIGHT;
                }
                else
                {
                    if (move.Tile.IsDouble)
                        score += DOUBLE_BONUS;
                    if (IsDead(after, unknown))
                        score += Pips(_remaining) <= LOW_HAND ? FISH_BONUS : -FISH_BONUS;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    best = move;
                }
            }
            return best;
        }

        private float Choke(DominoBoard after, List<Tile> unknown, DominoPlayer human)
        {
            float score = 0f;
            for (int end = 0; end < DominoBoard.END_COUNT; end++)
            {
                if (!after.IsOpen(end))
                    continue;
                int value = after.ValueAt(end);
                if (human.IsMissing(value))
                    score += MISSING_BONUS;
                score += (VALUE_COPIES / 2 - Count(unknown, value)) * RARITY_WEIGHT;
                score += System.Math.Min(Count(_remaining, value), 2) * SELF_WEIGHT;
            }
            return score;
        }

        private bool IsDead(DominoBoard after, List<Tile> unknown)
        {
            foreach (Tile tile in unknown)
                if (after.FitsAnywhere(tile))
                    return false;
            foreach (Tile tile in _remaining)
                if (after.FitsAnywhere(tile))
                    return false;
            return true;
        }

        private static int Count(List<Tile> tiles, int value)
        {
            int count = 0;
            foreach (Tile tile in tiles)
                if (tile.Has(value))
                    count++;
            return count;
        }

        private static int Pips(List<Tile> tiles)
        {
            int sum = 0;
            foreach (Tile tile in tiles)
                sum += tile.Pips;
            return sum;
        }
    }
}
