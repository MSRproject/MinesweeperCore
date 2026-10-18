using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    internal class StatusCycle
    {
        private CellStatus[,] Board;
        
        public StatusCycle(CellStatus[,] board)
        {
            Board = board;
        }

        /// <summary>
        /// Adott mező jelölésének váltogatása sorban
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void Cycle(int row, int column)
        {
            switch (Board[row, column])
            {
                case CellStatus.Uncovered:
                    break;
                case CellStatus.Covered:
                    Board[row, column] = CellStatus.Flagged;
                    break;
                case CellStatus.Flagged:
                    Board[row, column] = CellStatus.Questioned;
                    break;
                case CellStatus.Questioned:
                    Board[row, column] = CellStatus.Covered;
                    break;
            }
        }
    }
}
