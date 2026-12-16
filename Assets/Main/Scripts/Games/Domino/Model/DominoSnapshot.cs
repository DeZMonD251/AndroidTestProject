using System;
using System.Collections.Generic;

namespace Main.Games.Domino
{
    [Serializable]
    public sealed class DominoSnapshot
    {
        public int Mode;
        public int Target;
        public int Round;
        public int Current;
        public int Passes;
        public int NextStarter;
        public bool RoundOver;
        public int ForcedTile = -1;
        public List<DominoPlayerSnapshot> Players = new();
        public List<int> BoardTiles = new();
        public List<int> BoardEnds = new();
        public List<int> Bazaar = new();
        public List<bool> Taken = new();
    }

    [Serializable]
    public sealed class DominoPlayerSnapshot
    {
        public int Score;
        public List<int> Hand = new();
        public List<bool> Missing = new();
    }
}
