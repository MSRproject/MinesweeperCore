using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    /// <summary>
    /// Ez az osztály segít, hoyg rövidebb, szebb és könnyebb kóddal lehessen dolgozni a szomszédos cellákkal
    /// </summary>
    internal class GridHelper
    {
        public const int NeighbourCount = 8;

        public static readonly int[] RowOffsets = { -1, -1, -1, 0, 0, 1, 1, 1 };
        public static readonly int[] ColumnOffsets = { -1, 0, 1, -1, 1, -1, 0, 1 };

        /// <summary>
        /// Létezik-e az adott sor/oszlop a táblán belül
        /// </summary>
        public static bool IsValid(int height, int width, int row, int column)
        {
            return row >= 0 && row < height && column >= 0 && column < width;
        }
    }
}
