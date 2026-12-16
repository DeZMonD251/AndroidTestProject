using System.Collections.Generic;

namespace Main.Games.Domino
{
    public static class BotMath
    {
        private const int SCORE_STEP = 5;

        public static int Points(DominoBoard board)
        {
            int sum = board.EndsSum();
            return sum > 0 && sum % SCORE_STEP == 0 ? sum : 0;
        }

        public static DominoBoard After(DominoMatch match, DominoMove move)
        {
            DominoBoard board = match.Board.Clone();
            board.Place(move.Tile, move.End, match.Spinners);
            return board;
        }

        public static List<Tile> Unknown(DominoMatch match, int player)
        {
            List<Tile> known = new(match.Board.Tiles);
            known.AddRange(match.Players[player].Hand);
            List<Tile> unknown = new();
            for (int a = 0; a <= Tile.MAX_VALUE; a++)
            {
                for (int b = a; b <= Tile.MAX_VALUE; b++)
                {
                    Tile tile = new(a, b);
                    if (!known.Contains(tile))
                        unknown.Add(tile);
                }
            }
            return unknown;
        }

        public static int DistinctValues(List<Tile> hand, Tile without)
        {
            int mask = 0;
            foreach (Tile tile in hand)
            {
                if (tile == without)
                    continue;
                mask |= 1 << tile.High;
                mask |= 1 << tile.Low;
            }
            int count = 0;
            for (; mask != 0; mask &= mask - 1)
                count++;
            return count;
        }

        public static int BestReply(DominoBoard board, List<Tile> tiles, bool spinners)
        {
            int best = 0;
            foreach (Tile tile in tiles)
            {
                for (int end = 0; end < DominoBoard.END_COUNT; end++)
                {
                    if (!board.Fits(tile, end))
                        continue;
                    DominoBoard next = board.Clone();
                    next.Place(tile, end, spinners);
                    int points = Points(next);
                    if (points > best)
                        best = points;
                }
            }
            return best;
        }
    }
}
