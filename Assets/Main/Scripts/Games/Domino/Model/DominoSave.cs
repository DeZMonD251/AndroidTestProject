using System;

namespace Main.Games.Domino
{
    [Serializable]
    public sealed class DominoSave
    {
        public DominoSnapshot Match;
        public int[] Bots;
    }
}
