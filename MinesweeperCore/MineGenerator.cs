using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    internal class MineGenerator
    {
        public MineGenerator(Cell[,] board, int count)
        {
            PlaceMines(board, count);
        }

        private void PlaceMines(Cell[,] board, int count)
        {
            Random r = new Random();

            int PlacedMines = 0;

            while (PlacedMines < count)
            {
                int row = r.Next(0, board.GetLength(0));
                int column = r.Next(0, board.GetLength(1));

                if (board[row, column] != Cell.Mine)
                {
                    board[row, column] = Cell.Mine;
                    PlacedMines++;
                }
            }
        }
    }
}
