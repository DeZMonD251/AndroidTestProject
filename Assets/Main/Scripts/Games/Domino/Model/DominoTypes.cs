namespace Main.Games.Domino
{
    public enum DominoMode
    {
        Block,
        Bazaar,
        Fives,
    }

    public enum BotLevel
    {
        Easy,
        Medium,
        Hard,
        Random,
    }

    public readonly struct DominoMove
    {
        public readonly Tile Tile;
        public readonly int End;

        public DominoMove(Tile tile, int end)
        {
            Tile = tile;
            End = end;
        }
    }

    public readonly struct PlaceResult
    {
        public readonly Tile Tile;
        public readonly int End;
        public readonly int Connect;
        public readonly bool Spinner;

        public PlaceResult(Tile tile, int end, int connect, bool spinner)
        {
            Tile = tile;
            End = end;
            Connect = connect;
            Spinner = spinner;
        }
    }
}
