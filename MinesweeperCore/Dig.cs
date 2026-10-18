using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MinesweeperCore
{
    internal class Dig
    {
        CellStatus[,] Board;
        Cell[,] Undercover;
        /// <summary>
        /// Cella kiásó rendszer
        /// </summary>
        /// <param name="board">Játéktábla cellák státusza (cover, uncovered, stb...)</param>
        /// <param name="undercover">Játéktábla számok és aknák</param>
        public Dig(CellStatus[,] board, Cell[,] undercover)
        {
            Board = board;
            Undercover = undercover;
        }

        /// <summary>
        /// Adott mező kiásása és a körnező terület automatikus felfedése, ha van
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void DigCell(int row, int column)
        {
            if (!IsValidCoordinate(row, column)) return; // biztonsági ellenőrzés, hogy ne próbáljon kiásni nem létező cellát

            CellStatus ClickedCellStatus = Board[row, column];
            Cell ClickedCell = Undercover[row, column];

            if (ClickedCellStatus == CellStatus.Uncovered) return; // felfedett cellát nenm lehet ásni
            if (ClickedCellStatus == CellStatus.Flagged) return; // zászlózott cellát sem

            Board[row, column] = CellStatus.Uncovered;

            if (ClickedCell == Cell.Empty)
            {
                DigCell(row - 1, column - 1); //bal-fel
                DigCell(row - 1, column); //fel
                DigCell(row - 1, column + 1); //jobb-fel
                DigCell(row, column - 1); //bal
                DigCell(row, column + 1); //jobb
                DigCell(row + 1, column - 1); //bal-le
                DigCell(row + 1, column); //le
                DigCell(row + 1, column + 1); //jobb-le
            }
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
