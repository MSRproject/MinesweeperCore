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
    /// Csak ez az osztály látszik kívülről. Ez a Játék magja.
    /// </summary>
    public class Game
    {
        private readonly Board _board;
        private readonly GameOver _gameOver;
        private readonly Dig _dig;
        private readonly StatusCycle _statusCycle;
        private readonly Timer _timer = new();
        private readonly int? _seed;
        private bool _minesGenerated;
        private bool _statsRecorded;

        /// <summary>
        /// Játéktábla magassága
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Játéktábla szélessége
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Jelenlegi nehézség azonosítója a statisztika számára
        /// </summary>
        public string StatisticsId => $"{Height}_{Width}_{MineCount}";

        /// <summary>
        /// A játék vége lehetőségei, ide tartozik még az is, hogy nincs vége
        /// </summary>
        public enum GameStatus
        {
            /// <summary>
            /// A játék még folyamatban van, nem ért véget
            /// </summary>
            None = -1,

            /// <summary>
            /// A játék nyerési állapotban van, vége van
            /// </summary>
            Win = 0,

            /// <summary>
            /// A játékos aknára lépett, vesztett, vége van
            /// </summary>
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
            double maxMines = height * width * CoreSettings.MaxMinesPercent/100;
            if (height < CoreSettings.MinHeight) throw new ArgumentOutOfRangeException(nameof(height), $"A magasság nem lehet kisebb mint {CoreSettings.MinHeight}!");
            if (width < CoreSettings.MinWidth) throw new ArgumentOutOfRangeException(nameof(width), $"A szélesség nem lehet kisebb mint {CoreSettings.MinWidth}!");
            if (height > CoreSettings.MaxHeight) throw new ArgumentOutOfRangeException(nameof(height), $"A magasság nem lehet nagyobb mint {CoreSettings.MaxHeight}!");
            if (width > CoreSettings.MaxWidth) throw new ArgumentOutOfRangeException(nameof(width), $"A szélesség nem lehet nagyobb mint {CoreSettings.MaxWidth}!");
            if (mines < CoreSettings.MinMines || mines > maxMines) throw new ArgumentOutOfRangeException(nameof(mines), "Nincs, vagy túl sok akna van megadva.");

            Height = height;
            Width = width;
            _seed = seed;

            _board = new Board(height, width, mines);
            _gameOver = new GameOver(_board.Status, _board.Undercover);
            _dig = new Dig(_board.Status, _board.Undercover, _gameOver);
            _statusCycle = new StatusCycle(_board.Status, _gameOver);
        }

        /// <summary>
        /// Mezők láthatósági állapota
        /// </summary>
        public CellStatus[,] Status => _board.Status;

        /// <summary>
        /// Aknák száma
        /// </summary>
        public int MineCount => _board.MineCount;

        /// <summary>
        /// Zészlózások száma
        /// </summary>
        public int FlagCount => _board.FlagCount;

        /// <summary>
        /// Be nem zászlózott aknák, zászló helyesség ellenőrzés nélkül
        /// </summary>
        public int RemainingFlags => _board.RemainingFlags;

        /// <summary>
        /// Ellenőrzés, hogy az összes cella fedve van-e a táblán
        /// </summary>
        public bool IsAllCellsAreHidden => BoardChecker.AllCellsAreHidden(Status);

        /// <summary>
        /// A játéktábla randomgenerátorának kiindulási értéke, az első kattintás helye nem befolyásolja
        /// </summary>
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
        /// A játék kezdete óta eltelt idő másodpercben
        /// </summary>
        public double ElapsedSeconds => _timer.ElapsedSeconds;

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
            if (!IsGameOver) _timer.Start();
            else _timer.Stop();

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
            if (!IsGameOver) _timer.Start();
            else _timer.Stop();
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

            _timer.Stop();
            StatsData stats = Statistics.Get(StatisticsId);
            stats.PlayedGames++;
            if (Result == GameStatus.Win)
            {
                stats.WinnedGames++;
                stats.BestWinTimes.Add(new BestWinTime
                {
                    TimeSeconds = ElapsedSeconds,
                    Date = DateTime.Now
                });
                stats.BestWinTimes = stats.BestWinTimes
                    .OrderBy(time => time.TimeSeconds)
                    .Take(5)
                    .ToList();
            }
            stats.WinPercentage = stats.WinnedGames * 100 / stats.PlayedGames;
        }

        /// <summary>
        /// Statisztikák kirása fileba
        /// </summary>
        /// <param name="path">Mentés elérési útja</param>
        public void SaveStatistics(string path)
        {
            Statistics.Save(path);
        }

        /// <summary>
        /// Statisztikák betöltése fileból
        /// </summary>
        /// <param name="path">Mentés elérési útja</param>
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
                TimerSeconds = ElapsedSeconds,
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
            _timer.Reset(data.TimerSeconds);
            if (!IsGameOver && data.TimerSeconds > 0) _timer.Start();
        }
    }
}
