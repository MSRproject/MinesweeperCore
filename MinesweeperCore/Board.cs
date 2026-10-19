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
    public class Board
    {
        // magasság x szélesség
        private readonly int Height;
        private readonly int Width;
        public int MineCount { get; private set; }
        public Point FirstClick { get; private set; }
        public int? Seed { get; private set; }

        public CellStatus[,] Status { get; private set; }
        public Cell[,] Undercover { get; private set; }

        public int FlagCount
        {
            get
            {
                int count = 0;
                for (int row = 0; row < Height; row++)
                {
                    for (int column = 0; column < Width; column++)
                    {
                        if (Status[row, column] == CellStatus.Flagged)
                        {
                            count++;
                        }
                    }
                }
                return count;
            }
        }
        public int RemainingFlags => MineCount - FlagCount;

        /// <summary>
        /// Tábla létrehozás
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        /// <param name="firstClick">Első kattintás pozíciója</param>
        public Board(int height, int width, int mines, Point firstClick, int? seed = null)
        {
            Height = height;
            Width = width;
            MineCount = mines;
            FirstClick = firstClick;
            Seed = seed;

            InitializeBoard();
            PlaceMines();
        }

        /// <summary>
        /// A tábla feltöltéése letakart üres cellákkal
        /// </summary>
        private void InitializeBoard()
        {
            Status = new CellStatus[Height, Width];
            Undercover = new Cell[Height, Width];

            for (int row = 0; row < Height; row++)
            {
                for (int column = 0; column < Width; column++)
                {
                    Status[row, column] = CellStatus.Covered;
                    Undercover[row, column] = Cell.Empty;
                }
            }
        }
        /// <summary>
        /// // aknák és a számok generáltatása
        /// </summary>
        private void PlaceMines()
        {
            new MineGenerator(Undercover, MineCount, FirstClick, GetValidSeed(Seed));
        }
        /// <summary>
        /// Ha nincs seed megadva akkor random legyen.
        /// </summary>
        /// <param name="seed">előre megadott seed vagy null</param>
        /// <returns>érvényes seed ami nem null</returns>
        private int GetValidSeed(int? seed)
        {
            int validSeed = Seed == null ? DateTime.Now.Millisecond : (int)seed;
            Seed = validSeed;
            return validSeed;
        }
    }
}
