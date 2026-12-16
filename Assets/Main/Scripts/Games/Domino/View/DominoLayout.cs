using System.Collections.Generic;
using UnityEngine;

namespace Main.Games.Domino
{
    public readonly struct LayoutSlot
    {
        public readonly Vector2 Center;
        public readonly float Angle;
        public readonly RectInt Rect;

        public LayoutSlot(Vector2 center, float angle, RectInt rect)
        {
            Center = center;
            Angle = angle;
            Rect = rect;
        }
    }

    public sealed class DominoLayout
    {
        private const int SHORT = 2;
        private const int LONG = 4;
        private const int FREE = 1000;
        private const int MAX_SKIP = 16;
        private const int TURN_TILES = 3;

        private readonly Arm[] _arms = new Arm[DominoBoard.END_COUNT];
        private readonly List<RectInt> _occupied = new();
        private readonly Vector2Int[] _candidates = new Vector2Int[3];
        private readonly int _bound;
        private bool _spinners;

        public DominoLayout(int bound) => _bound = bound;

        public RectInt Bounds { get; private set; }

        public void Clear(bool spinners)
        {
            _spinners = spinners;
            _occupied.Clear();
            Bounds = default;
            for (int i = 0; i < _arms.Length; i++)
                _arms[i] = default;
        }

        public LayoutSlot Preview(int end, bool isDouble)
        {
            if (end == DominoBoard.ORIGIN)
                return Origin(isDouble);
            Arm arm = _arms[end];
            return Step(ref arm, isDouble);
        }

        public LayoutSlot Place(int end, bool isDouble, bool spinner)
        {
            LayoutSlot slot;
            if (end == DominoBoard.ORIGIN)
            {
                slot = Origin(isDouble);
                CreateOriginArms(isDouble, spinner);
            }
            else
            {
                slot = Step(ref _arms[end], isDouble);
                if (spinner)
                    CreateSpinnerArms(slot, _arms[end].Dir);
            }
            Occupy(slot.Rect);
            return slot;
        }

        private static LayoutSlot Origin(bool isDouble)
        {
            RectInt rect = isDouble ? new RectInt(-1, -2, SHORT, LONG) : new RectInt(-2, -1, LONG, SHORT);
            return new LayoutSlot(Vector2.zero, isDouble ? 0f : 90f, rect);
        }

        private void CreateOriginArms(bool isDouble, bool spinner)
        {
            int half = isDouble ? 1 : 2;
            int width = isDouble ? 2 : 1;
            if (!_spinners)
            {
                RectInt wide = Region(-_bound, -FREE, _bound, FREE);
                _arms[0] = new Arm(new Vector2Int(-half, 0), Vector2Int.left, Vector2Int.up, width, wide);
                _arms[1] = new Arm(new Vector2Int(half, 0), Vector2Int.right, Vector2Int.down, width, wide);
                return;
            }
            _arms[0] = new Arm(new Vector2Int(-half, 0), Vector2Int.left, Vector2Int.down, width, Region(-_bound, -FREE, -half, 2));
            _arms[1] = new Arm(new Vector2Int(half, 0), Vector2Int.right, Vector2Int.up, width, Region(half, -2, _bound, FREE));
            if (!spinner)
                return;
            _arms[2] = new Arm(new Vector2Int(0, 2), Vector2Int.up, Vector2Int.left, 1, Region(-FREE, 2, 1, _bound));
            _arms[3] = new Arm(new Vector2Int(0, -2), Vector2Int.down, Vector2Int.right, 1, Region(-1, -_bound, FREE, -2));
        }

        private void CreateSpinnerArms(LayoutSlot slot, Vector2Int dir)
        {
            Vector2Int center = Vector2Int.RoundToInt(slot.Center);
            Vector2Int perpendicular = new(-dir.y, dir.x);
            RectInt field = Region(-_bound, -_bound, _bound, _bound);
            _arms[2] = new Arm(center + perpendicular * 2, perpendicular, dir, 1, field);
            _arms[3] = new Arm(center - perpendicular * 2, -perpendicular, -dir, 1, field);
        }

        private static RectInt Region(int xMin, int yMin, int xMax, int yMax)
            => new(xMin, yMin, xMax - xMin, yMax - yMin);

        private LayoutSlot Step(ref Arm arm, bool isDouble)
        {
            int length = isDouble ? SHORT : LONG;
            int width = isDouble ? LONG : SHORT;
            bool keepTurning = arm.TurnBack && arm.TurnCount < TURN_TILES;
            _candidates[0] = !arm.TurnBack ? arm.Dir : keepTurning ? arm.Dir : -arm.Main;
            _candidates[1] = !arm.TurnBack ? arm.Side : keepTurning ? -arm.Main : arm.Dir;
            _candidates[2] = !arm.TurnBack ? -arm.Side : arm.Main;

            int chosen = Pick(arm, length, width, true);
            if (chosen < 0)
                chosen = Pick(arm, length, width, false);

            Vector2Int dir = _candidates[Mathf.Max(chosen, 0)];
            Vector2Int start = StartOf(arm, dir);
            if (chosen < 0)
                start = Skip(start, dir, length, width);
            RectInt rect = Build(start, dir, length, width);
            Vector2 center = start + (Vector2)dir * (length / 2f);

            if (Vector2.Dot(dir, arm.Main) == 0f)
            {
                arm.TurnBack = true;
                arm.TurnCount++;
            }
            else
            {
                arm.Main = dir;
                arm.TurnBack = false;
                arm.TurnCount = 0;
            }
            arm.Cursor = start + dir * length;
            arm.Dir = dir;
            arm.HalfWidth = width / 2;
            return new LayoutSlot(center, Angle(dir, isDouble), rect);
        }

        private int Pick(Arm arm, int length, int width, bool bounded)
        {
            for (int i = 0; i < _candidates.Length; i++)
            {
                Vector2Int dir = _candidates[i];
                if (dir == -arm.Dir)
                    continue;
                RectInt rect = Build(StartOf(arm, dir), dir, length, width);
                if (Overlaps(rect))
                    continue;
                if (bounded && !Contains(arm.Region, rect))
                    continue;
                return i;
            }
            return -1;
        }

        private Vector2Int Skip(Vector2Int start, Vector2Int dir, int length, int width)
        {
            for (int step = 1; step <= MAX_SKIP; step++)
            {
                Vector2Int shifted = start + dir * (step * SHORT);
                if (!Overlaps(Build(shifted, dir, length, width)))
                    return shifted;
            }
            return start;
        }

        private static Vector2Int StartOf(Arm arm, Vector2Int dir)
            => dir == arm.Dir ? arm.Cursor : arm.Cursor - arm.Dir + dir * arm.HalfWidth;

        private static bool Contains(RectInt region, RectInt rect)
            => rect.xMin >= region.xMin && rect.xMax <= region.xMax
                && rect.yMin >= region.yMin && rect.yMax <= region.yMax;

        private bool Overlaps(RectInt rect)
        {
            foreach (RectInt other in _occupied)
                if (rect.Overlaps(other))
                    return true;
            return false;
        }

        private void Occupy(RectInt rect)
        {
            _occupied.Add(rect);
            if (_occupied.Count == 1)
            {
                Bounds = rect;
                return;
            }
            RectInt b = Bounds;
            int xMin = Mathf.Min(b.xMin, rect.xMin);
            int yMin = Mathf.Min(b.yMin, rect.yMin);
            int xMax = Mathf.Max(b.xMax, rect.xMax);
            int yMax = Mathf.Max(b.yMax, rect.yMax);
            Bounds = new RectInt(xMin, yMin, xMax - xMin, yMax - yMin);
        }

        private static RectInt Build(Vector2Int start, Vector2Int dir, int length, int width)
        {
            int half = width / 2;
            if (dir.x != 0)
                return new RectInt(dir.x > 0 ? start.x : start.x - length, start.y - half, length, width);
            return new RectInt(start.x - half, dir.y > 0 ? start.y : start.y - length, width, length);
        }

        private static float Angle(Vector2Int dir, bool isDouble)
        {
            if (isDouble)
                return dir.x != 0 ? 0f : 90f;
            if (dir.x > 0) return 90f;
            if (dir.x < 0) return -90f;
            return dir.y > 0 ? 180f : 0f;
        }

        private struct Arm
        {
            public Vector2Int Cursor;
            public Vector2Int Dir;
            public Vector2Int Main;
            public Vector2Int Side;
            public int HalfWidth;
            public bool TurnBack;
            public int TurnCount;
            public RectInt Region;

            public Arm(Vector2Int cursor, Vector2Int dir, Vector2Int side, int halfWidth, RectInt region)
            {
                Cursor = cursor;
                Dir = dir;
                Main = dir;
                Side = side;
                HalfWidth = halfWidth;
                TurnBack = false;
                TurnCount = 0;
                Region = region;
            }
        }
    }
}
