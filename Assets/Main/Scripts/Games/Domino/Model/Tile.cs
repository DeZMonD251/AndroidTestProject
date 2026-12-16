using System;

namespace Main.Games.Domino
{
    public readonly struct Tile : IEquatable<Tile>
    {
        public const int MAX_VALUE = 6;

        public readonly byte High;
        public readonly byte Low;

        public Tile(int a, int b)
        {
            High = (byte)Math.Max(a, b);
            Low = (byte)Math.Min(a, b);
        }

        public bool IsDouble => High == Low;
        public int Pips => High + Low;
        public int Rank => IsDouble ? 1000 + High : Pips * 10 + High;

        public int Code => High * (MAX_VALUE + 1) + Low;

        public static Tile FromCode(int code) => new(code / (MAX_VALUE + 1), code % (MAX_VALUE + 1));

        public bool Has(int value) => High == value || Low == value;

        public int Other(int value) => High == value ? Low : High;

        public bool Equals(Tile other) => High == other.High && Low == other.Low;

        public override bool Equals(object obj) => obj is Tile other && Equals(other);

        public override int GetHashCode() => High * 7 + Low;

        public override string ToString() => $"{High}|{Low}";

        public static bool operator ==(Tile a, Tile b) => a.Equals(b);

        public static bool operator !=(Tile a, Tile b) => !a.Equals(b);
    }
}
