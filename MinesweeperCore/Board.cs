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
    public class Board
    {
        // magasság x szélesség
        private readonly int _height;
        private readonly int _width;
        
        /// <summary>
        /// Aknák száma a táblán
        /// </summary>
        public int MineCount { get; private set; }
        
        /// <summary>
        /// Első kattintás helye a táblára, hogy ott ne lehessen akna
        /// </summary>
        public Point FirstClick { get; private set; }
        
        /// <summary>
        /// A randomgenerátor seedje
        /// </summary>
        public int? Seed { get; private set; }

        /// <summary>
        /// A cellák megjelenítési álapota, hogy lehet-e látni, hogy mi van alatta és ha nem akkor milyen fedés van ott. Felső réteg.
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
        /// Tábla létrehozás
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        /// <param name="firstClick">Első kattintás pozíciója</param>
        /// <param name="seed">Randomgenerátor kiindulási értéke</param>
        public Board(int height, int width, int mines, Point firstClick, int? seed = null)
        {
            _height = height;
            _width = width;
            MineCount = mines;
            FirstClick = firstClick;
            Seed = seed;

            InitializeBoard();
            PlaceMines();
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
