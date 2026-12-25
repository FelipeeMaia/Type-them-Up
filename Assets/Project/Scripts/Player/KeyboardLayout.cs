using UnityEngine;

namespace TypemUp
{
    // QWERTY positions measured in keys, with the origin at the center of the middle row.
    public static class KeyboardLayout
    {
        public static readonly string[] Rows = { "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" };
        public const int Columns = 10;

        // Reaches the keys beside, above and below, but not two keys away.
        private const float NeighborDistance = 1.25f;

        public static bool TryGetPosition(char letter, out Vector2 position)
        {
            for (int row = 0; row < Rows.Length; row++)
            {
                int column = Rows[row].IndexOf(letter);
                if (column < 0)
                    continue;

                position = new Vector2(column - (Rows[row].Length - 1) * 0.5f, 1 - row);
                return true;
            }

            position = default;
            return false;
        }

        public static bool AreNeighbors(char a, char b)
        {
            return a != b && TryGetPosition(a, out var first) && TryGetPosition(b, out var second)
                && Vector2.Distance(first, second) <= NeighborDistance;
        }
    }
}
