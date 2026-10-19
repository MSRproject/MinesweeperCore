using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MinesweeperCore
{
    public class Dig
    {
        private readonly CellStatus[,] Board;
        private readonly Cell[,] Undercover;
        private readonly GameOver gameOver;

        /// <summary>
        /// Cella kiásó rendszer
        /// </summary>
        /// <param name="board">Játéktábla cellák státusza (cover, uncovered, stb...)</param>
        /// <param name="undercover">Játéktábla számok és aknák</param>
        public Dig(CellStatus[,] board, Cell[,] undercover, GameOver _gameOver)
        {
            Board = board;
            Undercover = undercover;
            gameOver = _gameOver;
        }

        /// <summary>
        /// Adott mező kiásása és a körnező terület automatikus felfedése, ha van
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void DigCell(int row, int column)
        {
            if (gameOver.IsGameOver()) return; // vesztés esetén nem lehet tovább ásni
            DigRecursive(row, column);
            gameOver.CheckGameOver();
        }

        /// <summary>
        /// Rekurzív mezők felfedése ahol a nyerés ellenőrzése nem fut le feleslegesen sokszor
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlp</param>
        private void DigRecursive(int row, int column)
        {
            if (!IsValid(row, column)) return; // biztonsági ellenőrzés, hogy ne próbáljon kiásni nem létező cellát

            CellStatus ClickedCellStatus = Board[row, column];
            Cell ClickedCell = Undercover[row, column];

            if (ClickedCellStatus == CellStatus.Uncovered) return; // felfedett cellát nenm lehet ásni
            if (ClickedCellStatus == CellStatus.Flagged) return; // zászlózott cellát sem

            Board[row, column] = CellStatus.Uncovered;

            if (ClickedCell == Cell.Empty)
            {
                DigNeighbours(row, column);
            }
        }

        public void EasyMine(int row, int column)
        {
            if (gameOver.IsGameOver()) return;
            if (Undercover[row, column] == Cell.Empty) return;

            int FlagCount = CalculateNeighbourFlags(row, column);
            if (FlagCount != (int)Undercover[row, column]) return;

            DigNeighbours(row, column);

            gameOver.CheckGameOver();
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

                if (Board[neighbourRow, neighbourColumn] == CellStatus.Flagged)
                {
                    flagCount++;
                }
            }

            return flagCount;
        }

        /// <summary>
        /// Környező nem zászlózott területek kiásása
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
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
            return GridHelper.IsValid(Board.GetLength(0), Board.GetLength(1), row, column);
        }
    }
}
