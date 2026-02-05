using System.Numerics;
using System.Runtime.CompilerServices;

namespace Vertex
{
    public class Grid<T>((Vector2, Vector2) minMaxBounds)
    {
        public (Vector2, Vector2) MinMaxBounds { get; set; } = minMaxBounds; //MIN IS INCLUSIVE, MAX IS EXCLUSIVE
        public Dictionary<Vector2, T> GridDictionary { get; set; } = [];

        public T this[Vector2 key]
        {
            get
            {
                if (IsGreaterThanOrEqualTo(key, MinMaxBounds.Item1) && IsLessThan(key, MinMaxBounds.Item2))
                { 
                    if (!GridDictionary.TryGetValue(key, out T? value)) { return value!; }
                    else { throw new($"Value from key {key} does not exist."); } 
                }
                else
                { throw new("Key exceeds inclusive lower bound or exclusive upper bound. Can't be bothered to tell you though so figure it out yourself. You're welcome :)"); }
            }
            set
            {
                if (IsGreaterThanOrEqualTo(key, MinMaxBounds.Item1) && IsLessThan(key, MinMaxBounds.Item2))
                { GridDictionary[key] = value; }
                else
                { throw new("Key exceeds inclusive lower bound or exclusive upper bound. Can't be bothered to tell you though so figure it out yourself. You're welcome :)"); }
            }
        }

        public static implicit operator Dictionary<(int, int), T>(Grid<T> grid) => grid.GridDictionary;

        private static Vector2 Add(Vector2 v1, Vector2 v2) => new(v1.X + v2.X, v1.Y + v2.Y);
        private static Vector2 AddInt(Vector2 v1, int num) => new(v1.X + num, v1.Y + num);
        private static Vector2 Subtract(Vector2 v1, Vector2 v2) => new(v1.X - v2.X, v1.Y - v2.Y);
        private static Vector2 SubtractInt(Vector2 v1, int num) => new(v1.X - num, v1.Y - num);
        private static Vector2 Multiply(Vector2 v1, Vector2 v2) => new(v1.X * v2.X, v1.Y * v2.Y);
        private static Vector2 MultiplyInt(Vector2 v1, int num) => new(v1.X * num, v1.Y * num);
        private static Vector2 Divide(Vector2 v1, Vector2 v2) => new(v1.X / v2.X, v1.Y / v2.Y);
        private static Vector2 DivideInt(Vector2 v1, int num) => new(v1.X / num, v1.Y / num);
        private static bool IsGreaterThan(Vector2 v1, Vector2 v2) => v1.X > v2.X && v1.Y > v2.Y;
        private static bool IsGreaterThanOrEqualTo(Vector2 v1, Vector2 v2) => v1.X >= v2.X && v1.Y >= v2.Y;
        private static bool IsEqualTo(Vector2 v1, Vector2 v2) => v1.X == v2.X && v1.Y == v2.Y;
        private static bool IsLessThanOrEqualTo(Vector2 v1, Vector2 v2) => v1.X <= v2.X && v1.Y <= v2.Y;
        private static bool IsLessThan(Vector2 v1, Vector2 v2) => v1.X < v2.X && v1.Y < v2.Y;
    }
}