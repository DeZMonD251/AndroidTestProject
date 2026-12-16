using System;
using System.Collections.Generic;

namespace Main.Games.Domino
{
    public sealed class DominoMatch
    {
        private const int FULL_HAND = 7;
        private const int SMALL_HAND = 5;
        private const int SCORE_STEP = 5;

        private readonly Random _random = new();
        private readonly List<Tile> _stock = new();
        private readonly List<Tile> _bazaar = new();
        private readonly List<bool> _taken = new();
        private readonly List<PlaceResult> _history = new();
        private readonly List<DominoPlayer> _players = new();
        private int _passes;
        private int _nextStarter;

        public event Action RoundStarted;
        public event Action<int, Tile[]> Revealed;
        public event Action<int, PlaceResult> Played;
        public event Action<int, int> Drew;
        public event Action<int> Passed;
        public event Action<int, int> Scored;
        public event Action<int> FishTaken;
        public event Action TurnChanged;
        public event Action<RoundResult> RoundEnded;
        public event Action Restored;

        public DominoMode Mode { get; private set; }
        public int Target { get; private set; }
        public DominoBoard Board { get; } = new();
        public IReadOnlyList<DominoPlayer> Players => _players;
        public int Current { get; private set; }
        public int Round { get; private set; }
        public bool RoundOver { get; private set; }
        public bool IsOver { get; private set; }
        public Tile? ForcedTile { get; private set; }
        public int BazaarCount { get; private set; }
        public int BazaarSize => UsesBazaar ? _bazaar.Count : 0;
        public IReadOnlyList<PlaceResult> History => _history;
        public bool UsesBazaar => Mode != DominoMode.Block;
        public bool Spinners => Mode == DominoMode.Fives;

        public void Setup(DominoMode mode, int target, int bots)
        {
            Mode = mode;
            Target = target;
            Round = 0;
            IsOver = false;
            RoundOver = true;
            _players.Clear();
            _players.Add(new DominoPlayer(0, true));
            for (int i = 1; i <= bots; i++)
                _players.Add(new DominoPlayer(i, false));
        }

        public void StartRound()
        {
            Round++;
            RoundOver = false;
            _passes = 0;
            Board.Reset();
            _history.Clear();
            FillStock();
            int handSize = UsesBazaar && _players.Count > 2 ? SMALL_HAND : FULL_HAND;
            foreach (DominoPlayer player in _players)
            {
                player.ResetRound();
                for (int i = 0; i < handSize; i++)
                    player.Hand.Add(TakeFromStock());
            }
            FillBazaar();

            Tile[] highest = null;
            if (Round == 1)
            {
                highest = new Tile[_players.Count];
                int starter = 0;
                for (int i = 0; i < _players.Count; i++)
                {
                    highest[i] = Highest(_players[i].Hand);
                    if (highest[i].Rank > highest[starter].Rank)
                        starter = i;
                }
                Current = starter;
                ForcedTile = highest[starter];
            }
            else
            {
                Current = _nextStarter;
                ForcedTile = null;
            }

            RoundStarted?.Invoke();
            if (highest != null)
                Revealed?.Invoke(Current, highest);
            TurnChanged?.Invoke();
        }

        public List<DominoMove> Moves(int player)
        {
            List<DominoMove> moves = new();
            foreach (Tile tile in _players[player].Hand)
            {
                if (Board.IsEmpty)
                {
                    if (ForcedTile == null || ForcedTile.Value == tile)
                        moves.Add(new DominoMove(tile, DominoBoard.ORIGIN));
                    continue;
                }
                for (int end = 0; end < DominoBoard.END_COUNT; end++)
                    if (Board.Fits(tile, end))
                        moves.Add(new DominoMove(tile, end));
            }
            return moves;
        }

        public bool HasMove(int player)
        {
            foreach (Tile tile in _players[player].Hand)
                if (CanPlace(tile))
                    return true;
            return false;
        }

        public bool CanPlay(int player, Tile tile, int end)
            => !RoundOver && player == Current && _players[player].Hand.Contains(tile) && CanPlaceAt(tile, end);

        public bool CanDraw(int player)
            => !RoundOver && player == Current && UsesBazaar && BazaarCount > 0 && !HasMove(player);

        public bool IsTaken(int slot) => _taken[slot];

        public bool IsFish()
        {
            if (!UsesBazaar || Board.IsEmpty)
                return false;
            for (int slot = 0; slot < _bazaar.Count; slot++)
                if (!_taken[slot] && Board.FitsAnywhere(_bazaar[slot]))
                    return false;
            foreach (DominoPlayer player in _players)
                foreach (Tile tile in player.Hand)
                    if (Board.FitsAnywhere(tile))
                        return false;
            return true;
        }

        public void Play(int player, Tile tile, int end)
        {
            if (!CanPlay(player, tile, end))
                throw new InvalidOperationException($"Illegal move {tile} on {end} by {player}");

            DominoPlayer p = _players[player];
            p.Hand.Remove(tile);
            p.MarkHolding(tile);
            ForcedTile = null;
            _passes = 0;
            PlaceResult result = Board.Place(tile, end, Spinners);
            _history.Add(result);
            Played?.Invoke(player, result);

            if (Mode == DominoMode.Fives)
            {
                int sum = Board.EndsSum();
                if (sum > 0 && sum % SCORE_STEP == 0)
                {
                    p.Score += sum;
                    Scored?.Invoke(player, sum);
                }
            }

            if (p.Hand.Count == 0)
                EndRound(player, -1);
            else
                Advance();
        }

        public void Draw(int player)
        {
            int free = _random.Next(BazaarCount);
            for (int slot = 0; slot < _bazaar.Count; slot++)
            {
                if (_taken[slot])
                    continue;
                if (free-- == 0)
                {
                    Draw(player, slot);
                    return;
                }
            }
        }

        public void Draw(int player, int slot)
        {
            if (!CanDraw(player) || slot < 0 || slot >= _bazaar.Count || _taken[slot])
                throw new InvalidOperationException($"Player {player} can not draw slot {slot}");
            MarkOpenEndsMissing(_players[player]);
            _taken[slot] = true;
            BazaarCount--;
            _players[player].Hand.Add(_bazaar[slot]);
            Drew?.Invoke(player, slot);
        }

        public void Pass(int player)
        {
            if (RoundOver || player != Current)
                return;
            MarkOpenEndsMissing(_players[player]);
            _passes++;
            Passed?.Invoke(player);
            if (!UsesBazaar && _passes >= _players.Count)
                EndRound(-1, -1);
            else
                Advance();
        }

        public void TakeFish(int player)
        {
            if (RoundOver)
                return;
            for (int slot = 0; slot < _bazaar.Count; slot++)
            {
                if (_taken[slot])
                    continue;
                _taken[slot] = true;
                _players[player].Hand.Add(_bazaar[slot]);
            }
            BazaarCount = 0;
            FishTaken?.Invoke(player);
            EndRound(-1, player);
        }

        public DominoSnapshot Capture()
        {
            DominoSnapshot snapshot = new()
            {
                Mode = (int)Mode,
                Target = Target,
                Round = Round,
                Current = Current,
                Passes = _passes,
                NextStarter = _nextStarter,
                RoundOver = RoundOver,
                ForcedTile = ForcedTile?.Code ?? -1,
            };
            foreach (DominoPlayer player in _players)
            {
                DominoPlayerSnapshot data = new() { Score = player.Score };
                foreach (Tile tile in player.Hand)
                    data.Hand.Add(tile.Code);
                for (int value = 0; value <= Tile.MAX_VALUE; value++)
                    data.Missing.Add(player.IsMissing(value));
                snapshot.Players.Add(data);
            }
            foreach (PlaceResult result in _history)
            {
                snapshot.BoardTiles.Add(result.Tile.Code);
                snapshot.BoardEnds.Add(result.End);
            }
            foreach (Tile tile in _bazaar)
                snapshot.Bazaar.Add(tile.Code);
            snapshot.Taken.AddRange(_taken);
            return snapshot;
        }

        public void Restore(DominoSnapshot snapshot)
        {
            Setup((DominoMode)snapshot.Mode, snapshot.Target, snapshot.Players.Count - 1);
            Round = snapshot.Round;
            Current = snapshot.Current;
            _passes = snapshot.Passes;
            _nextStarter = snapshot.NextStarter;
            RoundOver = snapshot.RoundOver;
            ForcedTile = snapshot.ForcedTile >= 0 ? Tile.FromCode(snapshot.ForcedTile) : null;

            for (int i = 0; i < _players.Count; i++)
            {
                DominoPlayer player = _players[i];
                DominoPlayerSnapshot data = snapshot.Players[i];
                player.ResetRound();
                player.Score = data.Score;
                foreach (int code in data.Hand)
                    player.Hand.Add(Tile.FromCode(code));
                for (int value = 0; value < data.Missing.Count; value++)
                    if (data.Missing[value])
                        player.MarkMissing(value);
            }

            Board.Reset();
            _history.Clear();
            for (int i = 0; i < snapshot.BoardTiles.Count; i++)
                _history.Add(Board.Place(Tile.FromCode(snapshot.BoardTiles[i]), snapshot.BoardEnds[i], Spinners));

            _bazaar.Clear();
            _taken.Clear();
            BazaarCount = 0;
            for (int slot = 0; slot < snapshot.Bazaar.Count; slot++)
            {
                _bazaar.Add(Tile.FromCode(snapshot.Bazaar[slot]));
                bool taken = slot < snapshot.Taken.Count && snapshot.Taken[slot];
                _taken.Add(taken);
                if (!taken)
                    BazaarCount++;
            }

            foreach (DominoPlayer player in _players)
                if (player.Score >= Target)
                    IsOver = true;

            Restored?.Invoke();
            TurnChanged?.Invoke();
        }

        private bool CanPlace(Tile tile)
        {
            if (Board.IsEmpty)
                return ForcedTile == null || ForcedTile.Value == tile;
            return Board.FitsAnywhere(tile);
        }

        private bool CanPlaceAt(Tile tile, int end)
        {
            if (Board.IsEmpty)
                return end == DominoBoard.ORIGIN && (ForcedTile == null || ForcedTile.Value == tile);
            return Board.Fits(tile, end);
        }

        private void Advance()
        {
            Current = (Current + 1) % _players.Count;
            TurnChanged?.Invoke();
        }

        private void MarkOpenEndsMissing(DominoPlayer player)
        {
            if (Board.IsEmpty)
                return;
            for (int end = 0; end < DominoBoard.END_COUNT; end++)
                if (Board.IsOpen(end))
                    player.MarkMissing(Board.ValueAt(end));
        }

        private void EndRound(int winner, int fishTaker)
        {
            bool fish = winner < 0;
            int[] deltas = new int[_players.Count];
            int leader = fish ? LowestHand() : winner;

            if (Mode == DominoMode.Fives)
            {
                for (int i = 0; i < _players.Count; i++)
                {
                    if (i == winner)
                        continue;
                    DominoPlayer p = _players[i];
                    int loss = Math.Min(p.Score, p.HandPips / SCORE_STEP * SCORE_STEP);
                    p.Score -= loss;
                    deltas[i] = -loss;
                }
            }
            else if (leader >= 0)
            {
                int gain = 0;
                for (int i = 0; i < _players.Count; i++)
                    if (i != leader)
                        gain += _players[i].HandPips;
                _players[leader].Score += gain;
                deltas[leader] = gain;
            }

            if (leader >= 0)
                _nextStarter = leader;
            RoundOver = true;

            foreach (DominoPlayer p in _players)
                if (p.Score >= Target)
                    IsOver = true;

            RoundEnded?.Invoke(new RoundResult(Round, leader, fishTaker, fish, deltas));
        }

        private int LowestHand()
        {
            int best = -1;
            int bestPips = int.MaxValue;
            bool tie = false;
            for (int i = 0; i < _players.Count; i++)
            {
                int pips = _players[i].HandPips;
                if (pips < bestPips)
                {
                    best = i;
                    bestPips = pips;
                    tie = false;
                }
                else if (pips == bestPips)
                {
                    tie = true;
                }
            }
            return tie ? -1 : best;
        }

        private void FillStock()
        {
            _stock.Clear();
            for (int a = 0; a <= Tile.MAX_VALUE; a++)
                for (int b = a; b <= Tile.MAX_VALUE; b++)
                    _stock.Add(new Tile(a, b));
            for (int i = _stock.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (_stock[i], _stock[j]) = (_stock[j], _stock[i]);
            }
        }

        private void FillBazaar()
        {
            _bazaar.Clear();
            _taken.Clear();
            if (UsesBazaar)
                _bazaar.AddRange(_stock);
            _stock.Clear();
            for (int i = 0; i < _bazaar.Count; i++)
                _taken.Add(false);
            BazaarCount = _bazaar.Count;
        }

        private Tile TakeFromStock()
        {
            int last = _stock.Count - 1;
            Tile tile = _stock[last];
            _stock.RemoveAt(last);
            return tile;
        }

        private static Tile Highest(List<Tile> hand)
        {
            Tile best = hand[0];
            foreach (Tile tile in hand)
                if (tile.Rank > best.Rank)
                    best = tile;
            return best;
        }
    }
}
