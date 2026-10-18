using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    internal class MineGenerator
    {
        private Cell[,] Board;
        /// <summary>
        /// Aknák ék körülötte lévő számok generálása
        /// </summary>
        /// <param name="board">Játéktábla</param>
        /// <param name="count">Aknák száma</param>
        public MineGenerator(Cell[,] board, int count)
        {
            Board = board;
            PlaceMines(count);
        }
        /// <summary>
        /// Aknák lerakása
        /// </summary>
        /// <param name="count">Aknák száma</param>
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
                    IncreaseNeighbours(row, column); //környező számok növelése
                }
            }
        }
        /// <summary>
        /// Akna melletti mezők számának növelése
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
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
        /// <summary>
        /// Biztonságos növelés, hogy táblán kívüli index ne legyen növelve
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        private void SafeIncrease(int row, int column)
        {
            if (row >= 0 && row < Board.GetLength(0) && column >= 0 && column < Board.GetLength(1) && Board[row, column] != Cell.Mine)
            {
                Board[row, column] += 1;
            }
        }
    }
}
