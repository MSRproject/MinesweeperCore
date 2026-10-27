using System.Drawing;

namespace MinesweeperCore
{
    /// <summary>
    /// Csak ez az osztály látszik kívülről. Ez a Játék magja.
    /// </summary>
    public class Game
    {
        private readonly Board _board;
        private readonly GameOver _gameOver;
        private readonly Dig _dig;
        private readonly StatusCycle _statusCycle;
        private readonly int? _seed;
        private bool _minesGenerated;
        private bool _statsRecorded;

        public int Height { get; }
        public int Width { get; }
        public string StatisticsId => $"{Height}_{Width}_{MineCount}";

        /// <summary>
        /// A játék vége lehetőségei, ide tartozik még az is, hogy nincs vége
        /// </summary>
        public enum GameStatus
        {
            None = -1,
            Win = 0,
            Lose = 1
        }

        /// <summary>
        /// Játék indítása, tábla generálása. Az aknák az első ásáskor lesznek generálva.
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        /// <param name="seed">Előre megadott seed vagy null</param>
        public Game(int height, int width, int mines, int? seed = null)
        {
            double maxMines = height * width * 0.80;
            if (height < 9) throw new ArgumentOutOfRangeException(nameof(height), "A magasság nem lehet kisebb mint 9!");
            if (width < 9) throw new ArgumentOutOfRangeException(nameof(width), "A szélesség nem lehet kisebb mint 9!");
            if (height > 24) throw new ArgumentOutOfRangeException(nameof(height), "A magasság nem lehet nagyobb mint 24!");
            if (width > 30) throw new ArgumentOutOfRangeException(nameof(width), "A szélesség nem lehet nagyobb mint 30!");
            if (mines < 0 || mines > maxMines) throw new ArgumentOutOfRangeException(nameof(mines), "Nincs, vagy túl sok akna van megadva.");

            Height = height;
            Width = width;
            _seed = seed;

            _board = new Board(height, width, mines);
            _gameOver = new GameOver(_board.Status, _board.Undercover);
            _dig = new Dig(_board.Status, _board.Undercover, _gameOver);
            _statusCycle = new StatusCycle(_board.Status, _gameOver);
        }

        // játéktábla adatok
        public CellStatus[,] Status => _board.Status;
        public int MineCount => _board.MineCount;
        public int FlagCount => _board.FlagCount;
        public int RemainingFlags => _board.RemainingFlags;
        public bool IsAllCellsAreHidden => BoardChecker.AllCellsAreHidden(Status);
        public int? Seed => _board.Seed;

        /// <summary>
        /// A játék állapota, ez lehet megnyert, elvesztett vagy semelyik sem
        /// </summary>
        public GameStatus Result => _gameOver.CheckGameOver();

        /// <summary>
        /// Játék vége lekérdezés
        /// </summary>
        public bool IsGameOver => _gameOver.IsGameOver();

        /// <summary>
        /// Mező kiásása, ha első ásás aknák generálása biztonságosan
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void Dig(int row, int column)
        {
            if (!_minesGenerated)
            {
                _board.PlaceMines(new Point(row, column), _seed);
                _minesGenerated = true;
            }

            _dig.DigCell(row, column);
            if (IsGameOver && !_statsRecorded)
            {
                RecordStatistics();
                _statsRecorded = true;
            }
        }

        /// <summary>
        /// Mező jelölés váltogatása: fedett, zászlós, kérdőjeles
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void Cycle(int row, int column)
        {
            _statusCycle.Cycle(row, column);
        }

        /// <summary>
        /// Ha az adott mező számával megegyező zászló van a cella körül, akkor a szomszédjait kiássa ami nem zászló
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void EasyMine(int row, int column)
        {
            _dig.EasyMine(row, column);
            if (IsGameOver && !_statsRecorded)
            {
                RecordStatistics();
                _statsRecorded = true;
            }
        }

        private void RecordStatistics()
        {
            if (Result == GameStatus.None) return;

            StatsData stats = Statistics.Get(StatisticsId);
            stats.PlayedGames++;
            if (Result == GameStatus.Win) stats.WinnedGames++;
            stats.WinPercentage = stats.WinnedGames * 100 / stats.PlayedGames;
        }

        public void SaveStatistics(string path)
        {
            Statistics.Save(path);
        }

        public static void LoadStatistics(string path)
        {
            Statistics.Load(path);
        }

        /// <summary>
        /// Egy mező állapotának lekérdezése, hogy mi van a takarás alatt
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        /// <returns>Letakart rész tartalma</returns>
        public Cell GetCell(int row, int column)
        {
            return _board.Undercover[row, column];
        }

        /// <summary>
        /// A játékállapot mentése fileba
        /// </summary>
        /// <param name="path">A betöltendő file helye</param>
        public void Save(string path)
        {
            SaveGameData data = new()
            {
                Height = Height,
                Width = Width,
                Mines = MineCount,
                Seed = _board.Seed,
                MinesGenerated = _minesGenerated,
                Status = JsonArray.From(_board.Status),
                Undercover = JsonArray.From(_board.Undercover)
            };

            new SaveManager(path).Save(data);
        }

        /// <summary>
        /// A játékállapot betöltése fileból
        /// </summary>
        /// <param name="path">A betöltendő file helye</param>
        /// <returns>Az elmentett játék visszatöltött adatai</returns>
        public static Game Load(string path)
        {
            SaveGameData data = new SaveManager(path).Load();
            return new Game(data);
        }

        /// <summary>
        /// Játék visszaállítása a mentésből
        /// </summary>
        /// <param name="data">A mentett adatok</param>
        private Game(SaveGameData data)
        {
            Height = data.Height;
            Width = data.Width;
            _seed = data.Seed;
            _minesGenerated = data.MinesGenerated;

            _board = new Board(data.Height, data.Width, data.Mines, data.Seed, JsonArray.ToStatus(data.Status), JsonArray.ToCells(data.Undercover));
            _gameOver = new GameOver(_board.Status, _board.Undercover);
            _dig = new Dig(_board.Status, _board.Undercover, _gameOver);
            _statusCycle = new StatusCycle(_board.Status, _gameOver);
        }
    }
}
