/*

- Copyright (C) 2026-2027 vgeri108
- 
- This file is part of MinesweeperCore.
- 
- MinesweeperCore is free software: you can redistribute it and/or modify
- it under the terms of the GNU General Public License as published by
- the Free Software Foundation, version 3 only.
- 
- MinesweeperCore is distributed in the hope that it will be useful,
- but WITHOUT ANY WARRANTY; without even the implied warranty of
- MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
- See the GNU General Public License for more details.
- 
- You should have received a copy of the GNU General Public License
- along with MinesweeperCore. If not, see [https://www.gnu.org/licenses/](https://www.gnu.org/licenses/).
*/
namespace MinesweeperCore
{
    /// <summary>
    /// Ez az osztály segít, hogy rövidebb, szebb és könnyebb kóddal lehessen dolgozni a szomszédos cellákkal
    /// </summary>
    internal class GridHelper
    {
        internal const int NeighbourCount = 8; // egy cellának 8 szomszédja van mindig

        // sorok és oszlopok index eltolása a 8 szomszéd eléréséhez
        internal static readonly int[] RowOffsets = { -1, -1, -1, 0, 0, 1, 1, 1 };
        internal static readonly int[] ColumnOffsets = { -1, 0, 1, -1, 1, -1, 0, 1 };

        /// <summary>
        /// Létezik-e az adott sor/oszlop a táblán belül
        /// </summary>
        /// <param name="height">tábla magasság</param>
        /// <param name="width">tábla szélesség</param>
        /// <param name="row">sor</param>
        /// <param name="column">oszlop</param>
        /// <returns>True ha a cella létezik és nem esik kívül a tartományon</returns>
        internal static bool IsValid(int height, int width, int row, int column)
        {
            return row >= 0 && row < height && column >= 0 && column < width;
        }
    }
}
