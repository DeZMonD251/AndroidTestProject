using System.Collections.Generic;

namespace Main.Games.Domino
{
    public interface IDominoBot
    {
        DominoMove Choose(DominoMatch match, int player, List<DominoMove> moves);
    }
}
