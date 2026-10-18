using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    internal class MineGenerator
    {
        private Cell[,] Board;
        public MineGenerator(Cell[,] board, int count)
        {
            Board = board;
            PlaceMines(count);
        }

        private void PlaceMines(int count)
        {
            Random r = new Random();

            int PlacedMines = 0;

            while (PlacedMines < count)
            {
                int row = r.Next(0, Board.GetLength(0));
                int column = r.Next(0, Board.GetLength(1));

                if (Board[row, column] != Cell.Mine)
                {
                    Board[row, column] = Cell.Mine;
                    PlacedMines++;
                    IncreaseNeighbours(row, column);
                }
            }
        }
        private void IncreaseNeighbours(int row, int column)
        {
            SafeIncrease(row - 1, column - 1); // bal felül
            SafeIncrease(row - 1, column); // felül
            SafeIncrease(row - 1, column + 1); // jobb felül
            SafeIncrease(row, column - 1); // bal
            SafeIncrease(row, column + 1); // jobb
            SafeIncrease(row + 1, column - 1); // bal alul
            SafeIncrease(row + 1, column); // alul
            SafeIncrease(row + 1, column + 1); // jobb alul
        }

        private void SafeIncrease(int row, int column)
        {
            if (row >= 0 && row < Board.GetLength(0) && column >= 0 && column < Board.GetLength(1) && Board[row, column] != Cell.Mine)
            {
                Board[row, column] += 1;
            }
        }
    }
}
