using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace MinesweeperCore
{
    internal class MineGenerator
    {
        private readonly Cell[,] Board;
        private readonly List<Point> FreeCells = new List<Point>();
        private readonly List<Point> BlacklistedCells = new List<Point>();

        /// <summary>
        /// Aknák ék körülötte lévő számok biztonságos generálása
        /// </summary>
        /// <param name="board">Játéktábla</param>
        /// <param name="count">Aknák száma</param>
        /// <param name="FirstClick">Első kattintás helye</param>
        public MineGenerator(Cell[,] board, int count, Point FirstClick, int seed)
        {
            Board = board;
            PlaceMines(count, FirstClick, seed);
        }

        /// <summary>
        /// Aknák lerakása
        /// </summary>
        /// <param name="count">Aknák száma</param>
        /// <param name="FirstClick">Első kattintás pozíciója</param>
        private void PlaceMines(int count, Point FirstClick, int seed)
        {
            Random r = new Random(seed);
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
            for (int i = 0; i < GridHelper.NeighbourCount; i++)
            {
                int neighbourRow = row + GridHelper.RowOffsets[i];
                int neighbourColumn = column + GridHelper.ColumnOffsets[i];
                SafeIncrease(neighbourRow, neighbourColumn);
            }
        }
        /// <summary>
        /// Biztonságos növelés, hogy táblán kívüli index ne legyen növelve
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        private void SafeIncrease(int row, int column)
        {
            if (!IsValid(row, column)) return;
            if (Board[row, column] == Cell.Mine) return;

            Board[row, column] += 1;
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
            for (int i = 0; i < GridHelper.NeighbourCount; i++)
            {
                int neighbourRow = row + GridHelper.RowOffsets[i];
                int neighbourColumn = column + GridHelper.ColumnOffsets[i];
                BlacklistedCells.Add(new Point(neighbourRow, neighbourColumn));
            }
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
