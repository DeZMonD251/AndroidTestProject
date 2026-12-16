using System.Collections.Generic;

namespace Main.Games.Domino
{
    public sealed class DominoPlayer
    {
        private readonly bool[] _missing = new bool[Tile.MAX_VALUE + 1];

        public DominoPlayer(int index, bool isHuman)
        {
            Index = index;
            IsHuman = isHuman;
        }

        public int Index { get; }
        public bool IsHuman { get; }
        public List<Tile> Hand { get; } = new();
        public int Score { get; set; }

        public int HandPips
        {
            get
            {
                int sum = 0;
                foreach (Tile tile in Hand)
                    sum += tile.Pips;
                return sum;
            }
        }

        public bool IsMissing(int value) => _missing[value];

        public void MarkMissing(int value) => _missing[value] = true;

        public void MarkHolding(Tile tile)
        {
            _missing[tile.High] = false;
            _missing[tile.Low] = false;
        }

        public void ResetRound()
        {
            Hand.Clear();
            for (int i = 0; i < _missing.Length; i++)
                _missing[i] = false;
        }
    }
}
