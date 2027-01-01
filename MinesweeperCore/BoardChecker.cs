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
    /// tábla körbejárása és közben adott ellenőrzés
    /// </summary>
    internal class BoardChecker
    {
        /// <summary>
        /// Megnézi minden cella fedve van-e.
        /// </summary>
        /// <param name="board">Játéktábla cella státuszai</param>
        /// <returns>Minden cella fedett-e</returns>
        public static bool AllCellsAreHidden(CellStatus[,] board)
        {
            foreach (CellStatus item in board)
            {
                if (item != CellStatus.Covered) return false;
            }
            return true;
        }
    }
}
