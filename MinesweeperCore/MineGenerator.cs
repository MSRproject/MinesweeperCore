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
using System.Drawing;

namespace MinesweeperCore
{
    /// <summary>
    /// Aknák generálása
    /// </summary>
    internal class MineGenerator
    {
        private readonly Cell[,] _board;
        private readonly List<Point> _freeCells = new List<Point>();
        private readonly List<Point> _blacklistedCells = new List<Point>();

        /// <summary>
        /// Aknák ék körülötte lévő számok biztonságos generálása
        /// </summary>
        /// <param name="board">Játéktábla</param>
        /// <param name="count">Aknák száma</param>
        /// <param name="firstClick">Első kattintás helye</param>
        /// <param name="seed">Randomgenerátor kiindulási értéke</param>
        public MineGenerator(Cell[,] board, int count, Point firstClick, int seed)
        {
            _board = board;
            PlaceMines(count, firstClick, seed);
        }

        /// <summary>
        /// Aknák lerakása
        /// </summary>
        /// <param name="count">Aknák száma</param>
        /// <param name="firstClick">Első kattintás pozíciója</param>
        /// <param name="seed">Randomgenerátor kiindulási értéke</param>
        private void PlaceMines(int count, Point firstClick, int seed)
        {
            Random random = new Random(seed);
            int placedMines = 0;

            if (CoreSettings.SafeStart) BlacklistCells(firstClick); // kezdő cellák kitiltása a cellák közül ahol lehet akna
            GetFreeCells();

            while (placedMines < count && _freeCells.Count > 0)
            {
                int randomPos = random.Next(_freeCells.Count);
                Point minePos = _freeCells[randomPos];

                _freeCells.RemoveAt(randomPos);

                _board[minePos.X, minePos.Y] = Cell.Mine;

                IncreaseNeighbours(minePos.X, minePos.Y);

                placedMines++;
            }

        }
        /// <summary>
        /// Akna melletti mezők számának növelése
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        private void IncreaseNeighbours(int row, int column)
        {
            for (int i = 0; i < GridHelper.NeighbourCount; i++)
            {
                int neighbourRow = row + GridHelper.RowOffsets[i];
                int neighbourColumn = column + GridHelper.ColumnOffsets[i];
                SafeIncrease(neighbourRow, neighbourColumn);
            }
        }
        /// <summary>
        /// Biztonságos növelés, hogy táblán kívüli index ne legyen növelve
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        private void SafeIncrease(int row, int column)
        {
            if (!IsValid(row, column)) return;
            if (_board[row, column] == Cell.Mine) return;

            _board[row, column] += 1;
        }

        /// <summary>
        /// Cellák megjelölése ahol nem lehet akna, hogy az első kattintás biztonságos legyen.
        /// </summary>
        /// <param name="firstClick">Kezdeti kattintás pozíciója</param>
        private void BlacklistCells(Point firstClick)
        {
            int row = firstClick.X;
            int column = firstClick.Y;

            _blacklistedCells.Add(firstClick);
            for (int i = 0; i < GridHelper.NeighbourCount; i++)
            {
                int neighbourRow = row + GridHelper.RowOffsets[i];
                int neighbourColumn = column + GridHelper.ColumnOffsets[i];
                _blacklistedCells.Add(new Point(neighbourRow, neighbourColumn));
            }
        }

        /// <summary>
        /// Szabad cellek kiszámítása és a Blacklisted cellák kivételével
        /// </summary>
        private void GetFreeCells()
        {
            for (int row = 0; row < _board.GetLength(0); row++)
            {
                for (int column = 0; column < _board.GetLength(1); column++)
                {
                    if (!_blacklistedCells.Contains(new Point(row, column))) _freeCells.Add(new Point(row, column));
                }
            }
        }

        /// <summary>
        /// Koordináta ellenőrzése, hogy létezik-e a táblán
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        /// <returns>Létezik-e az adott cella</returns>
        private bool IsValid(int row, int column)
        {
            return GridHelper.IsValid(_board.GetLength(0), _board.GetLength(1), row, column);
        }
    }
}
