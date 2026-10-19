using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;

namespace MinesweeperCore
{
    /// <summary>
    /// adatok amikkel tárolva van, hogy melyik mezőt látja és hogyan a játékos
    /// </summary>
    public enum CellStatus
    {
        Questioned = -2,
        Flagged = -1,
        Covered = 0,
        Uncovered = 1
        

    }
    /// <summary>
    /// ezekből az elemekből van a tábla felépítve ami a kezdéskor le van fedve
    /// </summary>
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

    /// <summary>
    /// Játéktábla
    /// </summary>
    internal class Board
    {
        // magasság x szélesség
        private int Height;
        private int Width;

        private int MineCount;

        public CellStatus[,] Status;
        public Cell[,] Undercover;

        public int? Seed;

        /// <summary>
        /// Tábla létrehozás
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        /// <param name="FirstClick">Első kattintás pozíciója</param>
        public Board(int height, int width, int mines, Point FirstClick, int? seed = null)
        {
            Height = height;
            Width = width;
            MineCount = mines;

            Status = new CellStatus[Height, Width];
            Undercover = new Cell[Height,Width];

            Seed = seed;

            InitializeBoard();
            MineGenerator mineGenerator = new MineGenerator(Undercover, MineCount, FirstClick, GetValidSeed(Seed)); // aknák és a számok generálása
        }
        /// <summary>
        /// A tábla feltöltéése letakart üres cellákkal
        /// </summary>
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
        int GetValidSeed(int? seed)
        {
            int validSeed = Seed == null ? DateTime.Now.Millisecond : (int)seed;
            Seed = validSeed;
            return validSeed;
        }
    }
}
