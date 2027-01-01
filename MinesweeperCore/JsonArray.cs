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
    /// Tömbök JSON kompatibilitása
    /// </summary>
    internal static class JsonArray
    {
        /// <summary>
        /// Látható réteg átlakítása JSON-hoz
        /// </summary>
        public static int[][] From(CellStatus[,] board)
        {
            int[][] result = new int[board.GetLength(0)][];
            for (int row = 0; row < board.GetLength(0); row++)
            {
                result[row] = new int[board.GetLength(1)];
                for (int column = 0; column < board.GetLength(1); column++)
                {
                    result[row][column] = (int)board[row, column];
                }
            }
            return result;
        }

        /// <summary>
        /// Letakart réteg átalakítása JSON-hoz
        /// </summary>
        public static int[][] From(Cell[,] board)
        {
            int[][] result = new int[board.GetLength(0)][];
            for (int row = 0; row < board.GetLength(0); row++)
            {
                result[row] = new int[board.GetLength(1)];
                for (int column = 0; column < board.GetLength(1); column++)
                {
                    result[row][column] = (int)board[row, column];
                }
            }
            return result;
        }

        /// <summary>
        /// Látható réteg JSON adat átalakítása és betöltése
        /// </summary>
        public static CellStatus[,] ToStatus(int[][] data)
        {
            CellStatus[,] result = new CellStatus[data.Length, data[0].Length];
            for (int row = 0; row < data.Length; row++)
            {
                for (int column = 0; column < data[row].Length; column++)
                {
                    result[row, column] = (CellStatus)data[row][column];
                }
            }
            return result;
        }

        /// <summary>
        /// Letakart réteg JSON adat átalakítása és betöltése
        /// </summary>
        public static Cell[,] ToCells(int[][] data)
        {
            Cell[,] result = new Cell[data.Length, data[0].Length];
            for (int row = 0; row < data.Length; row++)
            {
                for (int column = 0; column < data[row].Length; column++)
                {
                    result[row, column] = (Cell)data[row][column];
                }
            }
            return result;
        }
    }
}
