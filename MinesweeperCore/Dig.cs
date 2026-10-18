using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MinesweeperCore
{
    internal class Dig
    {
        CellStatus[,] Board;
        Cell[,] Undercover;
        GameOver gameOver;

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
            if (!IsValidCoordinate(row, column)) return; // biztonsági ellenőrzés, hogy ne próbáljon kiásni nem létező cellát

            CellStatus ClickedCellStatus = Board[row, column];
            Cell ClickedCell = Undercover[row, column];

            if (ClickedCellStatus == CellStatus.Uncovered) return; // felfedett cellát nenm lehet ásni
            if (ClickedCellStatus == CellStatus.Flagged) return; // zászlózott cellát sem

            Board[row, column] = CellStatus.Uncovered;

            if (ClickedCell == Cell.Empty)
            {
                DigRecursive(row - 1, column - 1); //bal-fel
                DigRecursive(row - 1, column); //fel
                DigRecursive(row - 1, column + 1); //jobb-fel
                DigRecursive(row, column - 1); //bal
                DigRecursive(row, column + 1); //jobb
                DigRecursive(row + 1, column - 1); //bal-le
                DigRecursive(row + 1, column); //le
                DigRecursive(row + 1, column + 1); //jobb-le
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
            int FlagCount = 0;
            if (IsValidCoordinate(row - 1, column - 1)) if (Board[row - 1, column - 1] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row - 1, column)) if (Board[row - 1, column] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row - 1, column + 1)) if (Board[row - 1, column + 1] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row, column - 1)) if (Board[row, column - 1] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row, column + 1)) if (Board[row, column + 1] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row + 1, column - 1)) if (Board[row + 1, column - 1] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row + 1, column)) if (Board[row + 1, column] == CellStatus.Flagged) FlagCount++;
            if (IsValidCoordinate(row + 1, column + 1)) if (Board[row + 1, column + 1] == CellStatus.Flagged) FlagCount++;

            return FlagCount;
        }

        /// <summary>
        /// Környező nem zászlózott területek kiásása
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        private void DigNeighbours(int row, int column)
        {
            if (IsValidCoordinate(row - 1, column - 1)) if (Board[row - 1, column - 1] != CellStatus.Flagged) DigRecursive(row - 1, column - 1);
            if (IsValidCoordinate(row - 1, column)) if (Board[row - 1, column] != CellStatus.Flagged) DigRecursive(row - 1, column);
            if (IsValidCoordinate(row - 1, column + 1)) if (Board[row - 1, column + 1] != CellStatus.Flagged) DigRecursive(row - 1, column + 1);
            if (IsValidCoordinate(row, column - 1)) if (Board[row, column - 1] != CellStatus.Flagged) DigRecursive(row, column - 1);
            if (IsValidCoordinate(row, column + 1)) if (Board[row, column + 1] != CellStatus.Flagged) DigRecursive(row, column + 1);
            if (IsValidCoordinate(row + 1, column - 1)) if (Board[row + 1, column - 1] != CellStatus.Flagged) DigRecursive(row + 1, column - 1);
            if (IsValidCoordinate(row + 1, column)) if (Board[row + 1, column] != CellStatus.Flagged) DigRecursive(row + 1, column);
            if (IsValidCoordinate(row + 1, column + 1)) if (Board[row + 1, column + 1] != CellStatus.Flagged) DigRecursive(row + 1, column + 1);
        }

        /// <summary>
        /// Koordináta ellenőrzése, hogy létezik-e
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszolp</param>
        /// <returns>Létezik-e az adott cella</returns>
        private bool IsValidCoordinate(int row, int column)
        {
            return row >= 0 && row < Board.GetLength(0) && column >= 0 && column < Board.GetLength(1);
        }
    }
}
