using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    public class StatusCycle
    {
        private readonly CellStatus[,] Board;
        private readonly GameOver gameOver;
        
        public StatusCycle(CellStatus[,] board, GameOver _gameOver)
        {
            Board = board;
            gameOver = _gameOver;
        }

        /// <summary>
        /// Adott mező jelölésének váltogatása sorban
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void Cycle(int row, int column)
        {
            if (gameOver.IsGameOver()) return;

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
