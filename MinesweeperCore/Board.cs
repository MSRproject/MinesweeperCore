using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MinesweeperCore
{
    public enum CellStatus
    {
        Questioned = -2,
        Flagged = -1,
        Covered = 0,
        Uncovered = 1
        

    }
    public enum Cell
    {
        Mine = -1,
        Empty = 0,
        One = 1,
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8
    }

    internal class Board
    {
        // magasság x szélesség
        private int Height;
        private int Width;

        CellStatus[,] Status;
        Cell[,] Undercover;

        public Board(int height, int width)
        {
            Height = height;
            Width = width;

            Status = new CellStatus[Height, Width];
            Undercover = new Cell[Height,Width];

            InitializeBoard();
        }
        void InitializeBoard()
        {
            for (int row = 0; row < Height; row++)
            {
                for (int column = 0; column < Width; column++)
                {
                    Status[row, column] = CellStatus.Covered;
                    Undercover[row, column] = Cell.Empty;
                }
            }
        }
    }
}
