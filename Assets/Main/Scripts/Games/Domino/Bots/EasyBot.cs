using System.Collections.Generic;

namespace Main.Games.Domino
{
    public sealed class EasyBot : IDominoBot
    {
        public DominoMove Choose(DominoMatch match, int player, List<DominoMove> moves) => moves[0];
    }
}
