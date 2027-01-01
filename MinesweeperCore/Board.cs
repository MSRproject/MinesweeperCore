/*

- Copyright (C) 2026-2027 vgeri108
- 
- This file is part of MinesweeperCore.
- 
- MinesweeperCore is free software: you can redistribute it and/or modify
- it under the terms of the GNU General Public License as published by
- the Free Software Foundation, version 3 only.
- 
- MinesweeperCore is distributed in the hope that it will be useful,
- but WITHOUT ANY WARRANTY; without even the implied warranty of
- MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
- See the GNU General Public License for more details.
- 
- You should have received a copy of the GNU General Public License
- along with MinesweeperCore. If not, see [https://www.gnu.org/licenses/](https://www.gnu.org/licenses/).
*/
using System.Drawing;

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
        private readonly int _height;
        private readonly int _width;
        
        /// <summary>
        /// Aknák száma a táblán
        /// </summary>
        public int MineCount { get; private set; }
        
        /// <summary>
        /// A randomgenerátor seedje
        /// </summary>
        public int? Seed { get; private set; }

        /// <summary>
        /// A cellák megjelenítési állapota, hogy lehet-e látni, hogy mi van alatta és ha nem akkor milyen fedés van ott. Felső réteg.
        /// </summary>
        public CellStatus[,] Status { get; private set; }
        
        /// <summary>
        /// A letakart cellák amiket a játékos fog látni ha felfed egy cellát. Ezek vannak a fedések alatt. Alsó réteg.
        /// </summary>
        public Cell[,] Undercover { get; private set; }

        /// <summary>
        /// Zászlók száma a pályán
        /// </summary>
        public int FlagCount
        {
            get
            {
                int count = 0;
                for (int row = 0; row < _height; row++)
                {
                    for (int column = 0; column < _width; column++)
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

        /// <summary>
        /// Aknák száma - lerakott zászlók
        /// </summary>
        public int RemainingFlags => MineCount - FlagCount;

        /// <summary>
        /// Tábla létrehozás, külsőleg elérhető
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        public Board(int height, int width, int mines)
        {
            _height = height;
            _width = width;
            MineCount = mines;

            InitializeBoard();
        }

        /// <summary>
        /// Tábla betöltése JSON-ból
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        /// <param name="seed">A randomgenerátor seedje</param>
        /// <param name="status">A látható réteg a mentésből</param>
        /// <param name="undercover">A letakart réteg a mentésből</param>
        internal Board(int height, int width, int mines, int? seed, CellStatus[,] status, Cell[,] undercover)
        {
            _height = height;
            _width = width;
            MineCount = mines;
            Seed = seed;
            Status = status;
            Undercover = undercover;
        }

        /// <summary>
        /// A tábla feltöltése letakart üres cellákkal
        /// </summary>
        private void InitializeBoard()
        {
            Status = new CellStatus[_height, _width];
            Undercover = new Cell[_height, _width];

            for (int row = 0; row < _height; row++)
            {
                for (int column = 0; column < _width; column++)
                {
                    Status[row, column] = CellStatus.Covered;
                    Undercover[row, column] = Cell.Empty;
                }
            }
        }

        /// <summary>
        /// aknák és a számok generáltatása
        /// </summary>
        public void PlaceMines(Point firstClick, int? seed)
        {
            new MineGenerator(Undercover, MineCount, firstClick, GetValidSeed(seed));
        }

        /// <summary>
        /// Ha nincs seed megadva akkor random legyen.
        /// </summary>
        /// <param name="seed">előre megadott seed vagy null</param>
        /// <returns>érvényes seed ami nem null</returns>
        private int GetValidSeed(int? seed)
        {
            int validSeed = seed == null ? Random.Shared.Next() : (int)seed;
            Seed = validSeed;
            return validSeed;
        }
    }
}
