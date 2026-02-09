using VectorInt;
using MemoryPack;

namespace Vertex
{
    [MemoryPackable]
    public partial class Grid<T>((VectorInt2, VectorInt2)? minMaxBounds)
    {
        public (VectorInt2, VectorInt2)? MinMaxBounds { get; set; } = minMaxBounds; //MIN IS INCLUSIVE, MAX IS EXCLUSIVE
        public Dictionary<VectorInt2, T> GridDictionary { get; set; } = [];

        public T this[VectorInt2 key]
        {
            get
            {
                if (MinMaxBounds != null)
                {
                    if (IsGreaterThanOrEqualTo(key, MinMaxBounds.Value.Item1) && IsLessThan(key, MinMaxBounds.Value.Item2))
                    { 
                        if (!GridDictionary.TryGetValue(key, out T? value)) { return value!; }
                        else { throw new($"Value from key {key} does not exist."); } 
                    }
                    else
                    { throw new("Key exceeds inclusive lower bound or exclusive upper bound. Can't be bothered to tell you though so figure it out yourself. You're welcome :)"); }
                }
                else
                {
                    if (!GridDictionary.TryGetValue(key, out T? value)) { return value!; }
                    else { throw new($"Value from key {key} does not exist."); } 
                }
            }
            set
            {
                if (MinMaxBounds != null)
                {
                    if (IsGreaterThanOrEqualTo(key, MinMaxBounds.Value.Item1) && IsLessThan(key, MinMaxBounds.Value.Item2))
                    { GridDictionary[key] = value; }
                    else
                    { throw new("Key exceeds inclusive lower bound or exclusive upper bound. Can't be bothered to tell you though so figure it out yourself. You're welcome :)"); }
                }
                else
                { GridDictionary[key] = value; }
            }
        }

        public void Remove(VectorInt2 vectorInt2) => GridDictionary.Remove(vectorInt2);

        public static implicit operator Dictionary<VectorInt2, T>(Grid<T> grid) => grid.GridDictionary;

        public static bool FirstVectorInt2IsCloserToOriginThanSecondVectorInt2(VectorInt2 v1, VectorInt2 v2) => int.Max(int.Abs(v1.X), int.Abs(v1.Y)) < int.Max(int.Abs(v2.X), int.Abs(v2.Y));
        public static bool FirstVectorInt2EquallyCloseToOriginThanSecondVectorInt2(VectorInt2 v1, VectorInt2 v2) => int.Max(int.Abs(v1.X), int.Abs(v1.Y)) == int.Max(int.Abs(v2.X), int.Abs(v2.Y));

        private static VectorInt2 AddInt(VectorInt2 v1, int num) => new(v1.X + num, v1.Y + num);
        private static VectorInt2 SubtractInt(VectorInt2 v1, int num) => new(v1.X - num, v1.Y - num);
        private static VectorInt2 MultiplyInt(VectorInt2 v1, int num) => new(v1.X * num, v1.Y * num);
        private static VectorInt2 DivideInt(VectorInt2 v1, int num) => new(v1.X / num, v1.Y / num);
        private static bool IsGreaterThan(VectorInt2 v1, VectorInt2 v2) => v1.X > v2.X && v1.Y > v2.Y;
        private static bool IsGreaterThanOrEqualTo(VectorInt2 v1, VectorInt2 v2) => v1.X >= v2.X && v1.Y >= v2.Y;
        private static bool IsEqualTo(VectorInt2 v1, VectorInt2 v2) => v1.X == v2.X && v1.Y == v2.Y;
        private static bool IsLessThanOrEqualTo(VectorInt2 v1, VectorInt2 v2) => v1.X <= v2.X && v1.Y <= v2.Y;
        private static bool IsLessThan(VectorInt2 v1, VectorInt2 v2) => v1.X < v2.X && v1.Y < v2.Y;
    }
}