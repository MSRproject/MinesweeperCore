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
    /// Mezők felfedését, kiásását kezelő osztály
    /// </summary>
    internal class Dig
    {
        private readonly CellStatus[,] _board;
        private readonly Cell[,] _undercover;
        private readonly GameOver _gameOver;

        /// <summary>
        /// Cella kiásó rendszer
        /// </summary>
        /// <param name="board">Játéktábla cellák státusza (cover, uncovered, stb...)</param>
        /// <param name="undercover">Játéktábla számok és aknák</param>
        /// <param name="gameOver">Játék végét ellenőrző osztály</param>
        public Dig(CellStatus[,] board, Cell[,] undercover, GameOver gameOver)
        {
            _board = board;
            _undercover = undercover;
            _gameOver = gameOver;
        }

        /// <summary>
        /// Adott mező kiásása és a környező terület automatikus felfedése, ha van
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void DigCell(int row, int column)
        {
            if (_gameOver.IsGameOver()) return; // vesztés esetén nem lehet tovább ásni
            DigRecursive(row, column);
            _gameOver.CheckGameOver();
        }

        /// <summary>
        /// Rekurzív mezők felfedése ahol a nyerés ellenőrzése nem fut le feleslegesen sokszor
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        private void DigRecursive(int row, int column)
        {
            if (!IsValid(row, column)) return; // biztonsági ellenőrzés, hogy ne próbáljon kiásni nem létező cellát

            CellStatus clickedCellStatus = _board[row, column];
            Cell clickedCell = _undercover[row, column];

            if (clickedCellStatus == CellStatus.Uncovered) return; // felfedett cellát nem lehet ásni
            if (clickedCellStatus == CellStatus.Flagged) return; // zászlózott cellát sem

            _board[row, column] = CellStatus.Uncovered;

            if (clickedCell == Cell.Empty)
            {
                DigNeighbours(row, column);
            }
        }

        /// <summary>
        /// Az EasyMine felel azért ha a játékos (UI-tól fog függeni) duplán klikkel egy cellára,
        /// akkor ha megvan körülötte a megfelelő számú zászló a környező területeket kiássa
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void EasyMine(int row, int column)
        {
            if (_gameOver.IsGameOver()) return;
            if (_board[row, column] != CellStatus.Uncovered) return;
            if (_undercover[row, column] == Cell.Empty) return;

            int flagCount = CalculateNeighbourFlags(row, column);
            if (flagCount != (int)_undercover[row, column]) return;

            DigNeighbours(row, column);

            _gameOver.CheckGameOver();
        }

        /// <summary>
        /// Környező zászlók megszámolása
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        /// <returns>Hány zászló van a megadott mező körül.</returns>
        private int CalculateNeighbourFlags(int row, int column)
        {
            int flagCount = 0;

            for (int i = 0; i < GridHelper.NeighbourCount; i++)
            {
                int neighbourRow = row + GridHelper.RowOffsets[i];
                int neighbourColumn = column + GridHelper.ColumnOffsets[i];

                if (!IsValid(neighbourRow, neighbourColumn)) continue;

                if (_board[neighbourRow, neighbourColumn] == CellStatus.Flagged)
                {
                    flagCount++;
                }
            }

            return flagCount;
        }

        /// <summary>
        /// Környező nem zászlózott területek kiásása
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        private void DigNeighbours(int row, int column)
        {
            for (int i = 0; i < GridHelper.NeighbourCount; i++)
            {
                int neighbourRow = row + GridHelper.RowOffsets[i];
                int neighbourColumn = column + GridHelper.ColumnOffsets[i];
                DigRecursive(neighbourRow, neighbourColumn);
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
