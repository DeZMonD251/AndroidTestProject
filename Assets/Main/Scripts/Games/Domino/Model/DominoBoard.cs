using System.Collections.Generic;

namespace Main.Games.Domino
{
    public sealed class DominoBoard
    {
        public const int ORIGIN = -1;
        public const int END_COUNT = 4;

        private readonly BoardEnd[] _ends = new BoardEnd[END_COUNT];
        private readonly List<Tile> _tiles = new();
        private bool _spinnerAtOrigin;
        private int _gateEnd = ORIGIN;
        private int _gateCount;

        public bool IsEmpty => _tiles.Count == 0;
        public bool HasSpinner { get; private set; }
        public IReadOnlyList<Tile> Tiles => _tiles;

        public void Reset()
        {
            _tiles.Clear();
            HasSpinner = false;
            _spinnerAtOrigin = false;
            _gateEnd = ORIGIN;
            _gateCount = 0;
            for (int i = 0; i < END_COUNT; i++)
                _ends[i] = default;
        }

        public DominoBoard Clone()
        {
            DominoBoard copy = new();
            copy._tiles.AddRange(_tiles);
            _ends.CopyTo(copy._ends, 0);
            copy.HasSpinner = HasSpinner;
            copy._spinnerAtOrigin = _spinnerAtOrigin;
            copy._gateEnd = _gateEnd;
            copy._gateCount = _gateCount;
            return copy;
        }

        public bool IsOpen(int end) => _ends[end].Open;

        public int ValueAt(int end) => _ends[end].Value;

        public bool Fits(Tile tile, int end)
        {
            if (IsEmpty)
                return end == ORIGIN;
            return end != ORIGIN && _ends[end].Open && tile.Has(_ends[end].Value);
        }

        public bool FitsAnywhere(Tile tile)
        {
            if (IsEmpty)
                return true;
            for (int i = 0; i < END_COUNT; i++)
                if (Fits(tile, i))
                    return true;
            return false;
        }

        public PlaceResult Place(Tile tile, int end, bool spinners)
        {
            _tiles.Add(tile);
            return end == ORIGIN ? PlaceOrigin(tile, spinners) : PlaceOnEnd(tile, end, spinners);
        }

        public int EndsSum()
        {
            if (IsEmpty)
                return 0;
            if (_spinnerAtOrigin && _ends[0].Count == 0 && _ends[1].Count == 0)
                return _ends[0].Value * 2;
            int sum = 0;
            for (int i = 0; i < END_COUNT; i++)
            {
                BoardEnd e = _ends[i];
                if (!e.Open || (i >= 2 && e.Count == 0))
                    continue;
                sum += e.LastIsDouble ? e.Value * 2 : e.Value;
            }
            return sum;
        }

        private PlaceResult PlaceOrigin(Tile tile, bool spinners)
        {
            _ends[0] = new BoardEnd(tile.High, tile.IsDouble, true);
            _ends[1] = new BoardEnd(tile.Low, tile.IsDouble, true);
            if (spinners && tile.IsDouble)
            {
                HasSpinner = true;
                _spinnerAtOrigin = true;
                OpenSpinnerArms(tile.High, false);
            }
            return new PlaceResult(tile, ORIGIN, tile.High, HasSpinner);
        }

        private PlaceResult PlaceOnEnd(Tile tile, int end, bool spinners)
        {
            BoardEnd e = _ends[end];
            int connect = e.Value;
            _ends[end] = new BoardEnd(tile.Other(connect), tile.IsDouble, true, e.Count + 1);
            bool spinner = spinners && !HasSpinner && tile.IsDouble;
            if (spinner)
            {
                HasSpinner = true;
                _gateEnd = end;
                _gateCount = e.Count + 1;
                OpenSpinnerArms(tile.High, false);
            }
            UpdateGate();
            return new PlaceResult(tile, end, connect, spinner);
        }

        private void OpenSpinnerArms(int value, bool open)
        {
            _ends[2] = new BoardEnd(value, true, open);
            _ends[3] = new BoardEnd(value, true, open);
        }

        private void UpdateGate()
        {
            if (!HasSpinner || _ends[2].Open)
                return;
            bool open = _spinnerAtOrigin
                ? _ends[0].Count > 0 && _ends[1].Count > 0
                : _ends[_gateEnd].Count > _gateCount;
            if (open)
                OpenSpinnerArms(_ends[2].Value, true);
        }

        private readonly struct BoardEnd
        {
            public readonly int Value;
            public readonly bool LastIsDouble;
            public readonly bool Open;
            public readonly int Count;

            public BoardEnd(int value, bool lastIsDouble, bool open, int count = 0)
            {
                Value = value;
                LastIsDouble = lastIsDouble;
                Open = open;
                Count = count;
            }
        }
    }
}
