using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace MinesweeperCore
{
    internal class MineGenerator
    {
        private Cell[,] Board;
        private List<Point> FreeCells = new List<Point>();
        private List<Point> BlacklistedCells = new List<Point>();

        /// <summary>
        /// Aknák ék körülötte lévő számok biztonságos generálása
        /// </summary>
        /// <param name="board">Játéktábla</param>
        /// <param name="count">Aknák száma</param>
        /// <param name="FirstClick">Első kattintás helye</param>
        public MineGenerator(Cell[,] board, int count, Point FirstClick)
        {
            Board = board;
            PlaceMines(count, FirstClick);
        }

        /// <summary>
        /// Aknák lerakása
        /// </summary>
        /// <param name="count">Aknák száma</param>
        /// <param name="FirstClick">Első kattintás pozíciója</param>
        private void PlaceMines(int count, Point FirstClick)
        {
            Random r = new Random(9165);
            int PlacedMines = 0;

            BlacklistCells(FirstClick); // kezdő cellák kitiltása a cellák közül ahol lehet akna
            GetFreeCells();

            while (PlacedMines < count && FreeCells.Count > 0)
            {
                int RandomPos = r.Next(FreeCells.Count);
                Point MinePos = FreeCells[RandomPos];

                FreeCells.RemoveAt(RandomPos);

                Board[MinePos.X, MinePos.Y] = Cell.Mine;

                IncreaseNeighbours(MinePos.X, MinePos.Y);

                PlacedMines++;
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

        /// <summary>
        /// Cellák megjelölése ahol nem lehet akna, hogy az első kattintás biztonságos legyen.
        /// </summary>
        /// <param name="FirstClick">Kezdeti kattintás poziciója</param>
        private void BlacklistCells(Point FirstClick)
        {
            int row = FirstClick.X;
            int column = FirstClick.Y;

            BlacklistedCells.Add(FirstClick);
            if (IsValidCoordinate(row - 1, column - 1)) BlacklistedCells.Add(new Point(row - 1, column - 1));
            if (IsValidCoordinate(row - 1, column)) BlacklistedCells.Add(new Point(row - 1, column));
            if (IsValidCoordinate(row - 1, column + 1)) BlacklistedCells.Add(new Point(row -1 , column +1));
            if (IsValidCoordinate(row , column - 1)) BlacklistedCells.Add(new Point(row, column - 1));
            if (IsValidCoordinate(row, column + 1)) BlacklistedCells.Add(new Point(row, column + 1));
            if (IsValidCoordinate(row + 1, column - 1)) BlacklistedCells.Add(new Point(row + 1, column - 1));
            if (IsValidCoordinate(row + 1, column)) BlacklistedCells.Add(new Point(row + 1, column));
            if (IsValidCoordinate(row + 1, column + 1)) BlacklistedCells.Add(new Point(row + 1, column + 1));
        }

        /// <summary>
        /// Szabad cellek kiszámítása és a Blacklisted cellák kivételével
        /// </summary>
        private void GetFreeCells()
        {
            for (int row = 0; row < Board.GetLength(0); row++)
            {
                for (int column = 0; column < Board.GetLength(1); column++)
                {
                    if (!BlacklistedCells.Contains(new Point(row, column))) FreeCells.Add(new Point(row, column));
                }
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
